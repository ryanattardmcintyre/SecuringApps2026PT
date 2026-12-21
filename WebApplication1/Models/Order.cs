using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Order
    {
        [Key]
        public Guid Id { get; set; }
        public string Username { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Signature { get; set; }
        public double TotalPrice { get; set; }



    }
}
