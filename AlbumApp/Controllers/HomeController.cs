using System.Diagnostics;
using AlbumApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlbumApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AlbumDbContext _context;
        private readonly string _path;

        public HomeController(AlbumDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _path = Path.Combine(hostEnvironment.WebRootPath, "Albums");
        }

        public IActionResult Gallery()
        {
            var albums = _context.Albums
                .Include(a => a.Photos)
                .ToList()
                .OrderByDescending(a => a.DateCreated);
            return View(albums);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Album(int id)
        {
            var album = _context.Albums
                .Include(a => a.Photos)
                .FirstOrDefault(a => a.Id == id);
            if (album == null)
            {
                return NotFound();
            }
            ViewData["Title"] = album.Title;
            return View(album);
        }

        public IActionResult Photo(int albumId, int photoId)
        {
            // 1. 取得照片並包含 Album 導覽屬性
            var photo = _context.Photos
                .Include(p => p.Album)
                .FirstOrDefault(p => p.Id == photoId && p.AlbumId == albumId);
            if (photo == null)
                return NotFound();

            // 2. 取得同相簿的所有照片（依上傳日期排序）
            var albumPhotos = _context.Photos
                .Where(p => p.AlbumId == albumId)
                .OrderBy(p => p.Id)
                .ToList();

            // 3. 找出目前照片在相簿中的索引
            int index = albumPhotos.FindIndex(p => p.Id == photoId);

            // 4. 計算前一張與下一張的 Id
            int? prevId = (index > 0) ? albumPhotos[index - 1].Id : (int?)null;
            int? nextId = (index < albumPhotos.Count - 1) ? albumPhotos[index + 1].Id : (int?)null;

            // 5. 建立 ViewModel
            var viewModel = new PhotoViewModel
            {
                Photo = photo,
                Album = photo.Album,
                PrevPhotoId = prevId,
                NextPhotoId = nextId
            };

            return View(viewModel);
        }
    }
}
