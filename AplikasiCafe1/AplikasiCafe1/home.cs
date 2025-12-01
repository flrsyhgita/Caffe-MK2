using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplikasiCafe1
{
    public partial class home : Form
    {
        public home()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure want to logout", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();

                this.Hide();
            }
        }

        private void home_Load(object sender, EventArgs e)
        {
            // Logic saat Form 'home' dimuat
        }

        // --- METHOD dashboard1_Load SUDAH DIHAPUS ---

        private void button2_Click(object sender, EventArgs e)
        {
            // Menampilkan Dashboard
            dashboard1.Visible = true;
            shopForm1.Visible = false;
            inventoryForm1.Visible = false;
            categoriesForm1.Visible = false;
            customersForm1.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Menampilkan Shop Form
            dashboard1.Visible = false;
            shopForm1.Visible = true;
            inventoryForm1.Visible = false;
            categoriesForm1.Visible = false;
            customersForm1.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Menampilkan Inventory Form
            dashboard1.Visible = false;
            shopForm1.Visible = false;
            inventoryForm1.Visible = true;
            categoriesForm1.Visible = false;
            customersForm1.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {

            dashboard1.Visible = false;
            shopForm1.Visible = false;
            inventoryForm1.Visible = false;
            categoriesForm1.Visible = false;
            customersForm1.Visible = true;
        }
    }
}