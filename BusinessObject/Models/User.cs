using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObject.Models.Enum;
using System.Diagnostics.CodeAnalysis;

namespace BusinessObject.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long UserId { get; set; }
        [Column(TypeName = "varchar(50)")]
        public string Username { get; set; }
        [Column(TypeName = "nvarchar(50)")]
        public string Fullname { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string Email { get; set; }

        [Column(TypeName = "varchar(200)")]
        public string PasswordHash { get; set; }

        [Column(TypeName = "varchar(1000)")]
        public string? AvatarUrl { get; set; }

        [Column(TypeName = "nvarchar(500)")]
        public string Bio { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Role Role { get; set; }

        public bool IsLocked { get; set; }

        public bool IsActive { get; set; }

        public List<Favorite>? Favorites { get; set; }
    }
}
