using AlbumApp.Models;

namespace AlbumApp.Models
{
    public class PhotoViewModel
    {
        public TPhotos Photo { get; set; }
        public TAlbums Album { get; set; }
        public int? PrevPhotoId { get; set; }
        public int? NextPhotoId { get; set; }
    }
}
