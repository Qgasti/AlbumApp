using AlbumApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Security.Claims;
using System.Threading.Tasks;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using System.Drawing;

namespace AlbumApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private AlbumDbContext _context;
        private string _path;

        public AdminController(AlbumDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _path = Path.Combine(hostEnvironment.WebRootPath, "Albums");
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            TMembers member = new TMembers().GetMember(username, password);

            if (member != null)
            {
                IList<Claim> claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, member.UserName),
                    new Claim(ClaimTypes.Role, member.Role)
                };

                var claimsIdentity = new ClaimsIdentity(claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14)
                };
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);
                TempData["SuccessMessage"] = "登入成功";
                if (member.Role == "Admin")
                {
                    return RedirectToAction("Manage");
                }
                return RedirectToAction("Gallery", "Home");
            }

            ViewBag.ErrorMessage = "Invalid username or password.";
            TempData["ErrorMessage"] = "登入失敗";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["SuccessMessage"] = "登出成功";
            return RedirectToAction("Gallery", "Home");
        }

        public async Task<IActionResult> Manage()
        {
            return View(_context.Albums);
        }

        public IActionResult CreateAlbum()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAlbum(TAlbums album, List<IFormFile> formFiles)
        {
            if (ModelState.IsValid)
            {
                album.DateCreated = DateTime.Now;

                // 處理檔案與照片資料

                await _context.Albums.AddAsync(album);
                await _context.SaveChangesAsync();
                await UploadPhotosAsync(formFiles, album);
                TempData["SuccessMessage"] = "建立相簿成功";
            }
            else
            {
                TempData["ErrorMessage"] = "相簿建立失敗，請檢查輸入資料是否正確";
                return RedirectToAction("Gallery", "Home");
            }
            return RedirectToAction("Gallery", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> UploadPhoto(int albumId, List<IFormFile> formFiles)
        {
            var album = await _context.Albums.FindAsync(albumId);
            if (album == null)
            {
                return NotFound();
            }
            else
            {
                TempData["ErrorMessage"] = "上傳失敗，相簿已被刪除或不存在";
            }
            await UploadPhotosAsync(formFiles, album);
            TempData["SuccessMessage"] = "上傳照片成功";
            return RedirectToAction("Album", "Home", new { id = albumId });
        }

        [HttpPost]
        public async Task<IActionResult> DeletePhoto(int photoId, int albumId)
        {
            // 刪除邏輯

            var photo = await _context.Photos.FindAsync(photoId);
            if (photo != null)
            {
                _context.Photos.Remove(photo);
                string photoPath = Path.Combine(_path, albumId.ToString(), photo.FileName);
                if (System.IO.File.Exists(photoPath))
                {
                    System.IO.File.Delete(photoPath);
                }
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "刪除照片成功";
            }
            else
            {
                TempData["ErrorMessage"] = "照片不存在或已被刪除";
            }
            return RedirectToAction("Album", "Home", new { id = albumId });
        }

        private async Task UploadPhotosAsync(List<IFormFile> formFiles, TAlbums album)
        {
            if (formFiles != null && formFiles.Count > 0)
            {
                string fileDirectory = Path.Combine(_path, album.Title);
                if (!System.IO.Directory.Exists(fileDirectory))
                    System.IO.Directory.CreateDirectory(fileDirectory);

                foreach (var formFile in formFiles)
                {
                    string fileName = $"{Guid.NewGuid()}{Path.GetExtension(formFile.FileName)}";
                    var filePath = Path.Combine(fileDirectory, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await formFile.CopyToAsync(stream);
                    }
                    // 讀取 EXIF 資訊
                    string camera = "", lens = "", focalLength = "", apature = "", exposureTime = "", iso = "";
                    DateTime? dateShot = null;
                    try
                    {
                        // 重新開啟檔案以讀取 EXIF
                        using (var imageStream = System.IO.File.OpenRead(filePath))
                        {
                            var directories = ImageMetadataReader.ReadMetadata(imageStream);
                            var subIfd = directories.OfType<ExifSubIfdDirectory>().FirstOrDefault();
                            var ifd0 = directories.OfType<ExifIfd0Directory>().FirstOrDefault();
                            lens = subIfd?.GetDescription(ExifDirectoryBase.TagLensModel) ?? "";
                            camera = ifd0?.GetDescription(ExifDirectoryBase.TagModel) ?? "";
                            focalLength = subIfd?.GetDescription(ExifDirectoryBase.TagFocalLength) ?? "";
                            apature = subIfd?.GetDescription(ExifDirectoryBase.TagFNumber) ?? "";
                            exposureTime = subIfd?.GetDescription(ExifDirectoryBase.TagExposureTime) ?? "";
                            iso = subIfd?.GetDescription(ExifDirectoryBase.TagIsoEquivalent) ?? "";
                            dateShot = subIfd?.GetDateTime(ExifDirectoryBase.TagDateTimeOriginal) ?? null;
                        }
                    }
                    catch
                    {
                        // 若讀取失敗可選擇忽略或記錄
                    }

                    var photo = new TPhotos
                    {
                        FileName = fileName,
                        AlbumId = album.Id,
                        Album = album,
                        DateUploaded = DateTime.Now,
                        DateShot = dateShot,
                        Camera = camera,
                        Lens = lens,
                        FocalLength = focalLength,
                        Apature = apature,
                        ExposureTime = exposureTime,
                        Iso = iso
                    };
                    //album.AddPhoto(photo);
                    await _context.Photos.AddAsync(photo);
                }
                await _context.SaveChangesAsync();
            }
        }

        [HttpPost]
        public IActionResult DeleteAlbum(int id)
        {
            var album = _context.Albums.Find(id);
            if (album != null)
            {
                _context.Albums.Remove(album);
                // 刪除相簿資料夾及其內容
                string albumPath = Path.Combine(_path, album.Title);
                if (System.IO.Directory.Exists(albumPath))
                {
                    System.IO.Directory.Delete(albumPath, true);
                }
                // 刪除相簿中的所有照片
                var photos = _context.Photos.Where(p => p.AlbumId == id).ToList();
                foreach (var photo in photos)
                {
                    string photoPath = Path.Combine(_path, album.Title, photo.FileName);
                    if (System.IO.File.Exists(photoPath))
                    {
                        System.IO.File.Delete(photoPath);
                    }
                    _context.Photos.Remove(photo);
                }
                _context.SaveChanges();
                TempData["SuccessMessage"] = "刪除相簿成功";
            }
            else
            {
                TempData["ErrorMessage"] = "相簿不存在或已被刪除";
            }
            return RedirectToAction("Gallery", "Home");
        }

        public IActionResult EditAlbum(int id)
        {
            var album = _context.Albums.Find(id);
            if (album == null)
            {
                return NotFound();
            }
            return View(album);
        }

        [HttpPost]
        public IActionResult EditAlbum(TAlbums album)
        {
            if (ModelState.IsValid)
            {
                _context.Albums.Update(album);
                _context.SaveChanges();
                return RedirectToAction("Gallery", "Home");
            }
            return RedirectToAction("Gallery", "Home");
        }
    }
}