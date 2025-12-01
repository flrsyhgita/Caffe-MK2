using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;

namespace AplikasiCafe1
{
    public partial class inventoryForm : UserControl
    {
        string connection = @"Data Source=LAPTOP-CD66I1C1;Initial Catalog=aplikasilaundri;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        private string selectedImagePath = "";

        public inventoryForm()
        {
            InitializeComponent();
            displayCategories();
            displayInventory();
        }

        public void displayCategories()
        {
            comboBox1.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connection))
            {
                try
                {
                    conn.Open();
                    string selectCat = "SELECT * FROM categories WHERE status = 'Active'";

                    using (SqlCommand cmd = new SqlCommand(selectCat, conn))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            comboBox1.Items.Add(reader["category"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        public void displayInventory()
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                try
                {
                    conn.Open();
                    string selectData = "SELECT * FROM inventory";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(selectData, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dataGridView1.DataSource = table;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading inventory: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Image Files (*.jpg; *.png; *.jpeg)|*.jpg;*.png;*.jpeg|All Files (*.*)|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = dialog.FileName;
                    pictureBox1.ImageLocation = selectedImagePath;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1 ||
                textBox2.Text.Trim() == "" ||
                textBox3.Text.Trim() == "" ||
                textBox4.Text.Trim() == "" ||
                comboBox2.SelectedIndex == -1 ||
                selectedImagePath == "")
            {
                pictureBox1.Image = null;
                MessageBox.Show("Empty fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            using (SqlConnection conn = new SqlConnection(connection))
            {
                try
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM inventory WHERE product_name = @name";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
                        if ((int)checkCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show(textBox2.Text.Trim() + " is already existing.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string insertData = @"INSERT INTO inventory 
                                            (category, product_name, price, stock, status, image, date_insert) 
                                          VALUES (@cat, @name, @price, @stock, @status, @image, @date)";

                    using (SqlCommand cmd = new SqlCommand(insertData, conn))
                    {
                        cmd.Parameters.AddWithValue("@cat", comboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@price", decimal.Parse(textBox3.Text.Trim()));
                        cmd.Parameters.AddWithValue("@stock", int.Parse(textBox4.Text.Trim()));
                        cmd.Parameters.AddWithValue("@status", comboBox2.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@date", DateTime.Now);

                        byte[] imageBytes = File.ReadAllBytes(selectedImagePath);
                        cmd.Parameters.AddWithValue("@image", imageBytes);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("New Item Added Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        clearFields();
                        displayInventory();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database/Data Input Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void clearFields()
        {
            comboBox1.SelectedIndex = -1;
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox2.SelectedIndex = -1;
            pictureBox1.Image = null;
            selectedImagePath = "";
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            clearFields();
        }
    }
}
