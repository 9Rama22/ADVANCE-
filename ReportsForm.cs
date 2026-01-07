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
    public partial class ReportsForm : Form
    {
        private Warehouse warehouse;

        public ReportsForm(Warehouse warehouse)
        {
            InitializeComponent();
            this.warehouse = warehouse;
        }

        private void btnShowProductCount_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Total Products: {warehouse.Products.Count}");
        }

        private void btnShowStockDetails_Click(object sender, EventArgs e)
        {
            var details = string.Join("\n", warehouse.Products.Select(p => $"{p.Name}: {p.Quantity} pcs"));
            MessageBox.Show(details, "Stock Details");
        }

        private void btnShowProductCount_Click_1(object sender, EventArgs e)
        {

            Show show = new Show(warehouse.Products);
            show.Show();
        }

       
    }
}
