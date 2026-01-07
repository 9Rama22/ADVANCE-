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
    public partial class InvoiceForm : Form
    {
        public InvoiceForm(Sale sale)
        {
            InitializeComponent();
            lblDate.Text = sale.Date.ToString();
            lblTotal.Text = sale.TotalAmount.ToString("0.00") + "دولار";

            foreach (var item in sale.Items)
            {
                listBoxInvoice.Items.Add($"{item.Product.Name} x {item.Quantity} = {item.TotalPrice} دولار");
            }
        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }
    }
}
