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
    public partial class ManageCategoriesForm : Form
    {
        private Warehouse warehouse;

        public ManageCategoriesForm(Warehouse warehouse)
        {
            InitializeComponent();
            this.warehouse = warehouse;
            LoadCategories();
        }

        private void LoadCategories()
        {
            listBoxCategories.DataSource = null;
            listBoxCategories.DataSource = warehouse.Categories;
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            var category = new Category
            {
                Id = warehouse.Categories.Count + 1,
                Name =txtCategoryName.Text
            };

            warehouse.Categories.Add(category);
            LoadCategories();
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            var selected = (Category)listBoxCategories.SelectedItem;
            warehouse.Categories.Remove(selected);
            LoadCategories();
        }

        private void txtCategoryName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

       
    }
}
