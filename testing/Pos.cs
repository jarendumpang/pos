using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testing
{
    public partial class Pos : Form
    {
        public Pos()
        {
            InitializeComponent();
        }


        private void Pos_Load(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user=root;password=;database=pos_db;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT name, price FROM products";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string name = reader["name"].ToString();
                    decimal price = Convert.ToDecimal(reader["price"]);

                    if (name == "Coke")
                        pnlCoke.Tag = new { Name = name, Price = price };

                    else if (name == "Pepsi")
                        pnlPepsi.Tag = new { Name = name, Price = price };

                    else if (name == "Sprite")
                        pnlMountaindew.Tag = new { Name = name, Price = price };

                    else if (name == "Royal")
                        pnlWater.Tag = new { Name = name, Price = price };

                    else if (name == "Burger")
                        pnlBread.Tag = new { Name = name, Price = price };

                    else if (name == "Cheeseburger")
                        pnlChips.Tag = new { Name = name, Price = price };

                    else if (name == "Hotdog")
                        pnlKopi.Tag = new { Name = name, Price = price };

                    else if (name == "Fries")
                        pnlBiscuit.Tag = new { Name = name, Price = price };

                    else if (name == "Chicken Wings")
                        pnlNoodles.Tag = new { Name = name, Price = price };

                    else if (name == "Rice Meal")
                        pnlJuice.Tag = new { Name = name, Price = price };

                    else if (name == "Fried Chicken")
                        pnlMilk.Tag = new { Name = name, Price = price };

                    else if (name == "Spaghetti")
                        pnlCandy.Tag = new { Name = name, Price = price };
                }
            }

           
            AddClickEvent(pnlCoke);
            AddClickEvent(pnlPepsi);
            AddClickEvent(pnlMountaindew);
            AddClickEvent(pnlWater);
            AddClickEvent(pnlBread);
            AddClickEvent(pnlChips);
            AddClickEvent(pnlKopi);
            AddClickEvent(pnlBiscuit);
            AddClickEvent(pnlNoodles);
            AddClickEvent(pnlJuice);
            AddClickEvent(pnlMilk);
            AddClickEvent(pnlCandy);
        }

        private void pnlCoke_Click(object sender, EventArgs e)
        {
            Control clicked = sender as Control;

            while (clicked != null && !(clicked is Panel))
            {
                clicked = clicked.Parent;
            }

            Panel pnl = clicked as Panel;

            if (pnl == null || pnl.Tag == null)
                return;

            var data = (dynamic)pnl.Tag;

            string name = data.Name;
            decimal price = data.Price;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value?.ToString() == name)
                {
                    int qty = Convert.ToInt32(row.Cells[2].Value);
                    qty++;

                    row.Cells[2].Value = qty;
                    row.Cells[3].Value = qty * price;
                    return;
                }
            }

            dataGridView1.Rows.Add(name, price, 1, price);
        }

        private void AddClickEvent(Control ctrl)
        {
            ctrl.Click += pnlCoke_Click;

            foreach (Control child in ctrl.Controls)
            {
                child.Click += pnlCoke_Click;
            }
        }

        private void btnCompute_Click_1(object sender, EventArgs e)
        {
            decimal totalprice = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    decimal price = Convert.ToDecimal(row.Cells["colPrice"].Value);
                    decimal qty = Convert.ToDecimal(row.Cells["colQty"].Value);

                    decimal rowTotal = price * qty;

                    row.Cells["colTotal"].Value = rowTotal;

                    totalprice += rowTotal;
                }
            }
            lblTotalPrice.Text = $"₱{totalprice}";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (this.dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(this.dataGridView1.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Please Select Product to Delete");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            lblTotalPrice.Text = "₱00.00";
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ItemName");
            dt.Columns.Add("Price");
            dt.Columns.Add("Qty");
            dt.Columns.Add("Total");

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                dt.Rows.Add(
                    row.Cells["ColName"].Value,
                    row.Cells["colPrice"].Value,
                    row.Cells["colQty"].Value,
                    row.Cells["colTotal"].Value
                );
            }

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No data available for receipt.");
                return;
            }

            receipt receiptForm = new receipt(dt);
            receiptForm.Show();
        }
    }
}
