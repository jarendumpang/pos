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
    public partial class receipt : Form
    {
        private DataTable receiptData;
        public receipt(DataTable dt)
        {
            InitializeComponent();
            receiptData = dt;
        }

        private void receipt_Load(object sender, EventArgs e)
        {
            int yOffset = 3;
            int finaltotal = 0;

            foreach (DataRow row in receiptData.Rows)
            {

                Label lblItem = new Label();
                lblItem.Text = row["ItemName"].ToString();
                lblItem.Location = new Point(0, yOffset);
                lblItem.AutoSize = true;

                Label lblQty = new Label();
                lblQty.Text = row["Qty"].ToString();
                lblQty.Location = new Point(110, yOffset);
                lblQty.AutoSize = true;

                Label lblPrice = new Label();
                lblPrice.Text = $"₱{row["Price"]}";
                lblPrice.Location = new Point(170, yOffset);
                lblPrice.AutoSize = true;

                Label lblTotal = new Label();
                lblTotal.Text = $"₱{row["Total"]}";
                lblTotal.Location = new Point(225, yOffset);
                lblTotal.AutoSize = true;

                panel1.Controls.Add(lblItem);
                panel1.Controls.Add(lblQty);
                panel1.Controls.Add(lblPrice);
                panel1.Controls.Add(lblTotal);

                yOffset += 15;

                decimal price = Convert.ToDecimal(row["Price"]);
                decimal qty = Convert.ToDecimal(row["Qty"]);

                decimal rowTotal = price * qty;

                row["Total"] = rowTotal;

                finaltotal += (int)rowTotal;
            }

            lblTotal.Text = $"₱{finaltotal}";

            lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }
    }
}
