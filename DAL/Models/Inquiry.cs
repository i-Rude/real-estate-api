using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Inquiry
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(1000)]
        public string Message { get; set; }

        public DateTime InquiryDate { get; set; } = DateTime.Now;

        [ForeignKey("Client")]
        public int ClientId { get; set; }

        [ForeignKey("Property")]
        public int PropertyId { get; set; }

        public virtual Client Client { get; set; }
        public virtual Property Property { get; set; }
    }
}
