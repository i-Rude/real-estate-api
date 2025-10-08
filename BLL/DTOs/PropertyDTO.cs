using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class PropertyDTO
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public int Bedrooms { get; set; }

        [Required]
        public int Bathrooms { get; set; }

        [Required]
        public int AreaSqFt { get; set; }

        [Required]
        public string Type { get; set; } // Apartment, House, Condo

        [Required]
        public string Status { get; set; } // Available, Sold, Rented

        [Required]
        public int AgentId { get; set; } // Foreign key to Agent

    }
}
