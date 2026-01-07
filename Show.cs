using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WarehouseManagementSystem
{
    public partial class Show : Form
    {
        List<Product> Products = new List<Product>();
        public Show(List<Product> products)
        {
            InitializeComponent();
            Products = products;
        }

        private void Show_Load(object sender, EventArgs e)
        {
            foreach (Product product in Products)
            {
                Table.Rows.Add(product.Category, product.Quantity, product.Name, product.Price);
            }
        }
    }
}
