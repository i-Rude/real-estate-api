using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Favorite
    {
        [Key]
        public int Id { get; set; }

        public DateTime FavoritedDate { get; set; } = DateTime.Now;

        [ForeignKey("Client")]
        public int ClientId { get; set; }

        [ForeignKey("Property")]
        public int PropertyId { get; set; }

        public virtual Client Client { get; set; }

        public virtual Property Property { get; set; }
    }
}
