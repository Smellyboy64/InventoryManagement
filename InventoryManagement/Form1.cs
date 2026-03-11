using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;

namespace InventoryManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeApp();
        }

        // =============================
        // Initialize database + UI
        // =============================
        private void InitializeApp()
        {
            Db.EnsureCreated();
            RefreshProducts();
        }

        // =============================
        // Refresh the DataGridView
        // =============================
        private void RefreshProducts()
        {
            try
            {
                DataTable table = Db.GetProducts();
                dataGridView1.DataSource = table;

                lblStatus.Text = $"{table.Rows.Count} products loaded from Inventory.db";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                lblStatus.Text = "Error loading products.";
            }
        }

        // =============================
        // Add Product
        // =============================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtCategory.Text))
                {
                    MessageBox.Show("All fields are required.");
                    return;
                }

                Db.AddProduct(
                    txtName.Text,
                    txtCategory.Text,
                    (int)numQuantity.Value,
                    (double)numPrice.Value
                );

                lblStatus.Text = "Product added.";
                ClearInputs();
                RefreshProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                lblStatus.Text = "Error adding product.";
            }
        }

        // =============================
        // Update Product
        // =============================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Select a product first.");
                    return;
                }

                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

                Db.UpdateProduct(
                    id,
                    txtName.Text,
                    txtCategory.Text,
                    (int)numQuantity.Value,
                    (double)numPrice.Value
                );

                lblStatus.Text = "Product updated.";
                ClearInputs();
                RefreshProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                lblStatus.Text = "Error updating product.";
            }
        }

        // =============================
        // Delete Product
        // =============================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Select a product first.");
                    return;
                }

                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

                Db.DeleteProduct(id);

                lblStatus.Text = "Product deleted.";
                ClearInputs();
                RefreshProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                lblStatus.Text = "Error deleting product.";
            }
        }

        // =============================
        // Refresh Button
        // =============================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshProducts();
        }

        // =============================
        // Exit Button
        // =============================
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // =============================
        // Clear Input Fields
        // =============================
        private void ClearInputs()
        {
            txtName.Clear();
            txtCategory.Clear();
            numQuantity.Value = 0;
            numPrice.Value = 0;
        }

        // =============================
        // When clicking a row
        // fill the input fields
        // =============================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            txtName.Text = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
            txtCategory.Text = dataGridView1.CurrentRow.Cells["Category"].Value.ToString();
            numQuantity.Value = Convert.ToDecimal(dataGridView1.CurrentRow.Cells["Quantity"].Value);
            numPrice.Value = Convert.ToDecimal(dataGridView1.CurrentRow.Cells["Price"].Value);
        }
    }
}
