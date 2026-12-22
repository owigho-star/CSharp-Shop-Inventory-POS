using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ShopInventoryPOS
{
    public partial class stockform : Form
    {
        private List<Product> inventory = new List<Product>();
        private List<CartItem> cart = new List<CartItem>();
        int sellQty; decimal price; int qty;

        public stockform()
        {
            InitializeComponent();
            SeedSampleData();
            RefreshInventoryGrid();
            UpdateReceiptPreview();
        }
        // Pre-load 3 sample items so the app looks ready on startup
        private void SeedSampleData()
        {
            inventory.Add(new Product { Name = "Wireless Mouse", Price = 15.00m, Stock = 20 });
            inventory.Add(new Product { Name = "USB-C Cable", Price = 8.50m, Stock = 35 });
            inventory.Add(new Product { Name = "Laptop Stand", Price = 25.00m, Stock = 10 });
            inventory.Add(new Product { Name = "WebCam", Price = 50.00m, Stock = 8 });
            inventory.Add(new Product { Name = "HDMI Cable (10m)", Price = 5.00m, Stock = 19 });
            inventory.Add(new Product { Name = "HDMI Cable (3m)", Price = 1.90m, Stock = 5 });
        }

        private void RefreshInventoryGrid()
        {
            dgvInventory.DataSource = null;
            dgvInventory.DataSource = inventory;
        }
        private void stockform_Load(object sender, EventArgs e)
        {

        }

        // 1. Add new item or restock an existing item
        private void btnAddStock_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text) ||
               !decimal.TryParse(txtPrice.Text, out  price) ||
               !int.TryParse(txtQty.Text, out qty) || price < 0 || qty <= 0)
            {
                MessageBox.Show("Enter a valid item name, price, and quantity.");
                return;
            }

            var existing = inventory.FirstOrDefault(p => p.Name.Equals(txtItemName.Text.Trim(), StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                existing.Price = price;
                existing.Stock += qty;
            }
            else
            {
                inventory.Add(new Product { Name = txtItemName.Text.Trim(), Price = price, Stock = qty });
            }

            txtItemName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            RefreshInventoryGrid();
        }

        // 2. Add selected inventory item to the customer's receipt
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvInventory.CurrentRow == null)
            {
                MessageBox.Show("Select a product from the inventory table first.");
                return;
            }

            if (!int.TryParse(txtSellQty.Text, out sellQty) || sellQty <= 0)
            {
                MessageBox.Show("Enter a valid quantity to sell.");
                return;
            }

            var selectedProduct = (Product)dgvInventory.CurrentRow.DataBoundItem;

            if (sellQty > selectedProduct.Stock)
            {
                MessageBox.Show($"Only {selectedProduct.Stock} units in stock!");
                return;
            }

            selectedProduct.Stock -= sellQty;

            var existingCartItem = cart.FirstOrDefault(c => c.Name == selectedProduct.Name);
            if (existingCartItem != null)
            {
                existingCartItem.Quantity += sellQty;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Name = selectedProduct.Name,
                    UnitPrice = selectedProduct.Price,
                    Quantity = sellQty
                });
            }

            RefreshInventoryGrid();
            UpdateReceiptPreview();
        }

        // Helper to format the live receipt text box
        private void UpdateReceiptPreview()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("==================================");
            sb.AppendLine("OWIGHOSTAR TECH HUB STORE RECEIPT ");
            sb.AppendLine($"      Date: {DateTime.Now:yyyy-MM-dd HH:mm}");
            sb.AppendLine("==================================");

            decimal grandTotal = 0;
            foreach (var item in cart)
            {
                decimal lineTotal = item.UnitPrice * item.Quantity;
                grandTotal += lineTotal;
                sb.AppendLine($"{item.Name} x{item.Quantity}  -  ${lineTotal:F2}");
            }

            sb.AppendLine("----------------------------------");
            sb.AppendLine($"TOTAL DUE:              ${grandTotal:F2}");
            sb.AppendLine("==================================");

            txtReceipt.Text = sb.ToString();
            lblTotal.Text = $"Total: ${grandTotal:F2}";
        }

        // 3. Save receipt to a text file and clear the cart for the next customer
        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text Receipt (*.txt)|*.txt";
                sfd.FileName = $"Receipt_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, txtReceipt.Text);
                    MessageBox.Show("Sale completed and receipt saved!", "Success");
                    cart.Clear();
                    UpdateReceiptPreview();
                }
            }
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //ensure a an actal item was clicked not the header
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
                //show selected item
                txtSelItem.Text = row.Cells[0].Value?.ToString() ?? "";
                txtSellQty.Clear();
                txtSellQty.Focus();
            }

        }

        private void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class CartItem
    {
        public string Name { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}