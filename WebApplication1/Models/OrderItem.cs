using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class OrderItem
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ProductFK { get; set; }

        [ForeignKey("ProductFK")]
        public Product Product { get; set; }
        public int Quantity { get; set; }

        public Guid OrderFK { get; set; }

        [ForeignKey("OrderFK")]
        public Order Order { get; set; }
    }
}
