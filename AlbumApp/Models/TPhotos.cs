using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AlbumApp.Models
{
    public class TPhotos
    {
        public int Id { get; set; }

        [StringLength(100, ErrorMessage = "標題不可超出100字元")]
        [Display(Name = "標題")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "描述")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "檔案名稱")]
        public string FileName { get; set; } = string.Empty;

        [Display(Name = "上傳日期")]
        public DateTime DateUploaded { get; set; } = DateTime.Now;

        [Display(Name = "拍攝日期")]
        public DateTime? DateShot { get; set; }

        [Display(Name = "地點")]
        public string Location { get; set; } = string.Empty;

        [Display(Name = "攝影師")]
        public string Photographer { get; set; } = string.Empty;

        public int AlbumId { get; set; } // 外鍵

        [Display(Name = "相簿")]
        public virtual TAlbums Album { get; set; } // 導覽屬性

        [Display(Name = "相機")]
        public string Camera { get; set; } = string.Empty;

        [Display(Name = "鏡頭")]
        public string Lens { get; set; } = string.Empty;

        [Display(Name = "焦距")]
        public string FocalLength { get; set; } = string.Empty;

        [Display(Name = "光圈")]
        public string Apature { get; set; } = string.Empty;

        [Display(Name = "曝光時間")]
        public string ExposureTime { get; set; } = string.Empty;

        [Display(Name = "ISO")]
        public string Iso { get; set; } = string.Empty;
    }
}