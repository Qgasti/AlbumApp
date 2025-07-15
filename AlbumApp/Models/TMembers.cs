using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AlbumApp.Models
{
    public class TMembers
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "必填")]
        [StringLength(50, ErrorMessage = "使用者名稱不可超出50字元")]
        [Display(Name = "使用者名稱")]
        public string UserName { get; set; } = string.Empty;
        [Required(ErrorMessage = "必填")]
        [StringLength(50, ErrorMessage = "密碼不可超出50字元")]
        [Display(Name = "密碼")]
        public string Password { get; set; } = string.Empty;
        [Required(ErrorMessage = "必填")]
        [StringLength(50, ErrorMessage = "角色不可超出50字元")]
        [Display(Name = "身分組")]
        public string Role { get; set; } = "User";
        public DateTime DateJoined { get; set; } = DateTime.Now;
        
        public TMembers GetMember(string userName, string password)
        {
            IList<TMembers> members = new List<TMembers>
            {
                new TMembers { Id = 1, UserName = "Qgasti", Password = "Never", Role = "Admin" },
                new TMembers { Id = 2, UserName = "user", Password = "user123", Role = "User" }
            };
            TMembers member = members.FirstOrDefault(m => m.UserName == userName && m.Password == password);
            return member;
        }
    }
}
