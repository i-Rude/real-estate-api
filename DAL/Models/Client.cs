using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(50)]
        public string Password { get; set; }

        public virtual ICollection<Inquiry> Inquiries { get; set; } // Navigation property to Inquiries
        public virtual ICollection<Favorite> Favorites { get; set; } // Navigation property to Favorites

        public Client()
        {
            Inquiries = new List<Inquiry>();
            Favorites = new List<Favorite>();
        }
    }
}
