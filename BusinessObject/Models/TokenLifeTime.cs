using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class TokenLifeTime
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public string Token { get; set; }

        public DateTime CreatedTime { get; set; }

        public DateTime ExpiredTime { get; set; }

        public DateTime? UsedTime { get; set; }
    }
}
