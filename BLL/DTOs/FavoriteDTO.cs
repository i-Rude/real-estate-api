using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class FavoriteDTO
    {
        public int Id { get; set; }

        public DateTime FavoritedDate { get; set; } = DateTime.Now;

        [Required]
        public int ClientId { get; set; }

        [Required]
        public int PropertyId { get; set; }

    }
}
