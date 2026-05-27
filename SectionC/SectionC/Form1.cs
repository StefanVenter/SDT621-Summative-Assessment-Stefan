using System;
using System.Data;
using System.Windows.Forms;

namespace SectionC
{
    public partial class Form1 : Form
    {
        private DataTable tblMobilePhones;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialize in-memory table to represent tblMobilePhones
            tblMobilePhones = new DataTable("tblMobilePhones");
            tblMobilePhones.Columns.Add("MobileCode", typeof(string));
            tblMobilePhones.Columns.Add("Make", typeof(string));
            tblMobilePhones.Columns.Add("Quantity", typeof(int));
            // set primary key for quick finds
            tblMobilePhones.PrimaryKey = new DataColumn[] { tblMobilePhones.Columns["MobileCode"] };

            RefreshList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var code = txtCode.Text.Trim();
            var make = txtMake.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please enter a mobile code.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return;
            }

            if (string.IsNullOrEmpty(make))
            {
                MessageBox.Show("Please enter the make.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMake.Focus();
                return;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out var qty) || qty < 0)
            {
                MessageBox.Show("Please enter a valid non-negative quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            // Check duplicate by primary key
            var existing = tblMobilePhones.Rows.Find(code);
            if (existing != null)
            {
                MessageBox.Show("An item with this code already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = tblMobilePhones.NewRow();
            row["MobileCode"] = code;
            row["Make"] = make;
            row["Quantity"] = qty;
            tblMobilePhones.Rows.Add(row);

            RefreshList();

            lblOutput.Text = "Record Added";

            txtCode.Clear();
            txtMake.Clear();
            txtQuantity.Clear();
            txtCode.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var code = txtCode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                lblOutput.Text = "Record NOT Found";
                return;
            }

            var existing = tblMobilePhones.Rows.Find(code);
            if (existing != null)
            {
                tblMobilePhones.Rows.Remove(existing);
                RefreshList();
                lblOutput.Text = "Record Deleted";
            }
            else
            {
                lblOutput.Text = "Record NOT Found";
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            var code = txtCode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                lblOutput.Text = "Record NOT Found";
                return;
            }

            var existing = tblMobilePhones.Rows.Find(code);
            if (existing != null)
            {
                // select in listbox
                for (int i = 0; i < lstOutput.Items.Count; i++)
                {
                    if (lstOutput.Items[i] is string s && s.StartsWith(code + " ", StringComparison.OrdinalIgnoreCase))
                    {
                        lstOutput.SelectedIndex = i;
                        break;
                    }
                }

                // display found message
                lblOutput.Text = "Record Found";
            }
            else
            {
                lblOutput.Text = "Record NOT Found";
            }
        }

        private void RefreshList()
        {
            lstOutput.Items.Clear();
            foreach (DataRow r in tblMobilePhones.Rows)
            {
                var code = r.Field<string>("MobileCode");
                var make = r.Field<string>("Make");
                var qty = r.Field<int>("Quantity");
                lstOutput.Items.Add($"{code} - {make} (Qty: {qty})");
            }
        }
    }
}
