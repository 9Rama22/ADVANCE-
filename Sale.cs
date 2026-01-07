using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagementSystem
{
    public class Sale
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal Discount { get; set; } = 0; // نسبة الخصم % 

        public decimal TotalAmount
        {
            get
            {
                var total = Items.Sum(item => item.TotalPrice);
                return total - (total * (Discount / 100));
            }
        }
    }

}
