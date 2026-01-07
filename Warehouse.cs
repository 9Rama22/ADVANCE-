using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagementSystem
{
    public class Warehouse
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Category> Categories { get; set; } = new List<Category>();

        public void InitializeData()
        {
           

            
            var category1 = new Category { Id = 1, Name = "أدوات المطبخ" };
            var category2 = new Category { Id = 2, Name = "إلكترونيات" };
            var category3 = new Category { Id = 3, Name = "ألعاب" };
            var category4 = new Category { Id = 4, Name = "ملابس رياضية" };

            Categories.Add(category1);
            Categories.Add(category2);
            Categories.Add(category3);
            Categories.Add(category4);

            
            Products.Add(new Product { Id = 1, Name = "خلاط كهربائي", Category = category1, Quantity = 12, Price = 250 });
            Products.Add(new Product { Id = 2, Name = "طقم قدور", Category = category1, Quantity = 8, Price = 350 });
            Products.Add(new Product { Id = 3, Name = "شاحن هاتف", Category = category2, Quantity = 20, Price = 50 });
            Products.Add(new Product { Id = 4, Name = "كاميرا رقمية", Category = category2, Quantity = 5, Price = 1200 });
            Products.Add(new Product { Id = 5, Name = "دراجة أطفال", Category = category3, Quantity = 10, Price = 400 });
            Products.Add(new Product { Id = 6, Name = "لعبة بنائية", Category = category3, Quantity = 15, Price = 150 });
            Products.Add(new Product { Id = 7, Name = "حذاء رياضي", Category = category4, Quantity = 18, Price = 300 });
            Products.Add(new Product { Id = 8, Name = "تي شيرت رياضي", Category = category4, Quantity = 25, Price = 100 });
        }

    }

}
