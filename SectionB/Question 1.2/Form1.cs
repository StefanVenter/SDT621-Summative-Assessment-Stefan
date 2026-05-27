using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Question_1._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGreeting_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;

            MessageBox.Show("Hello " + name + "!");
        }

        private void txtName_TextChanged(object? sender, EventArgs e)
        {
            // Handler required by designer; currently no additional behaviour needed.
        }
    }
}