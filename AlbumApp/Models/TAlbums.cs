using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AlbumApp.Models
{
    public class TAlbums
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "必填")]
        [StringLength(100, ErrorMessage = "相簿名稱不可超出100字元")]
        [Display(Name = "標題")]
        public string Title { get; set; } = string.Empty;
        [Display(Name = "描述")]
        public string? Description { get; set; } = string.Empty;
        [Display(Name = "建立日期")]
        public DateTime DateCreated { get; set; } = DateTime.Now;
        [Display(Name = "封面圖片網址")]
        public string CoverImageUrl { get; set; } = string.Empty;
        
        // Navigation property for related photos
        [Display(Name = "照片")]
        public virtual ICollection<TPhotos> Photos { get; set; } = new List<TPhotos>();
        
        // Method to add a photo to the album
        public void AddPhoto(TPhotos photo)
        {
            Photos.Add(photo);
        }
    }
}
