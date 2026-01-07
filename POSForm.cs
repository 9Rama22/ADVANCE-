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
    public partial class POSForm : Form
    {
        private Warehouse warehouse;
        private Sale sale = new Sale();

        public POSForm(Warehouse warehouse)
        {
            InitializeComponent();
            this.warehouse = warehouse;
            LoadProducts();
            UpdateCart();
        }

        private void LoadProducts()
        {
            comboBoxProducts.DataSource = null;
            comboBoxProducts.DataSource = warehouse.Products;
        }

        private void UpdateCart()
        {
            listBoxCart.DataSource = null;
            listBoxCart.DataSource = sale.Items;
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            var selectedProduct = (Product)comboBoxProducts.SelectedItem;
            int quantity = int.Parse(txtCartQuantity.Text);

            if (selectedProduct.Quantity >= quantity)
            {
                sale.Items.Add(new CartItem { Product = selectedProduct, Quantity = quantity });
                selectedProduct.Quantity -= quantity;
                LoadProducts();
                UpdateCart();
            }
            else
            {
                MessageBox.Show("Insufficient quantity in stock!");
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDiscountCode.Text))
            {
                if (txtDiscountCode.Text == "DISCOUNT10") sale.Discount = 10;
                else if (txtDiscountCode.Text == "DISCOUNT20") sale.Discount = 20;
            }

            var invoiceForm = new InvoiceForm(sale);
            invoiceForm.ShowDialog();
        }

      
    }
}
