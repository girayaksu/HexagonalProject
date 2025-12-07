using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Domain.Entities
{
    public class Order : BaseEntity
    {
        public int AppUserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime OrderDate { get; set; }

        //Relational Properties
        public virtual AppUser AppUser { get; set; }
        public virtual Product Product { get; set; }
    }
}
