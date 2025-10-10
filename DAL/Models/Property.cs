using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Property
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(600)]
        public string Description { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(200)]
        public string Location { get; set; }

        [Required]
        [Range(0, 20)]
        public int Bedrooms { get; set; }

        [Required]
        [Range(0, 20)]
        public int Bathrooms { get; set; }

        [Required]
        [Range(0, 50000)]
        public int AreaSqFt { get; set; }

        [Required]
        [StringLength(20)]
        public string Type { get; set; } // Apartment, House, Condo

        [Required]
        [StringLength(20)]
        public string Status { get; set; } // Available, Sold, Rented


        [ForeignKey("Agent")]
        public int AgentId { get; set; } // Foreign key to Agent

        public virtual Agent Agent { get; set; } // Navigation property to Agent


        public virtual ICollection<Inquiry> Inquiries { get; set; } // Navigation property to Inquiries

        public virtual ICollection<Favorite> Favorites { get; set; } // Navigation property to Favorites

        public Property()
        {
            Inquiries = new List<Inquiry>();
            Favorites = new List<Favorite>();
        }

    }
}
