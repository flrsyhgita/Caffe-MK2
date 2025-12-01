using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AplikasiCafe1
{
    public partial class categoriesForm : UserControl
    {
        string connection = @"Data Source=LAPTOP-CD66I1C1;Initial Catalog=aplikasilaundri;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        private int getID = 0;

        public categoriesForm()
        {
            InitializeComponent();
            displayCategories();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "" || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Empty fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection connect = new SqlConnection(connection))
            {
                try
                {
                    connect.Open();
                    string selectCategory = "SELECT * FROM categories WHERE category = @cat";

                    using (SqlCommand checkCat = new SqlCommand(selectCategory, connect))
                    {
                        checkCat.Parameters.AddWithValue("@cat", textBox1.Text.Trim());

                        using (SqlDataAdapter adapter = new SqlDataAdapter(checkCat))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if (table.Rows.Count > 0)
                            {
                                MessageBox.Show(textBox1.Text.Trim() + " is existing already", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO categories (category, status, date_insert) VALUES(@cat, @status, @date)";

                                using (SqlCommand cmd = new SqlCommand(insertData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@cat", textBox1.Text.Trim());


                                    cmd.Parameters.AddWithValue("@status", comboBox1.SelectedItem.ToString());

                                    DateTime today = DateTime.Now;
                                    cmd.Parameters.AddWithValue("@date", today);

                                    cmd.ExecuteNonQuery();

                                    MessageBox.Show("Added successfully!", "Information message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    clearFields();
                                }
                            }
                        }
                    }
                    displayCategories();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void clearFields()
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            getID = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        public void displayCategories()
        {
            CategoriesList cData = new CategoriesList();
            List<CategoriesList> listData = cData.CategorieslistData();

            dataGridView1.DataSource = listData;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];


                getID = Convert.ToInt32(row.Cells[0].Value); // ID berada di kolom 0
                textBox1.Text = row.Cells[1].Value.ToString(); // Kategori di kolom 1


                string statusValue = row.Cells[2].Value.ToString();
                comboBox1.SelectedIndex = comboBox1.Items.IndexOf(statusValue);


            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {
                MessageBox.Show("Select item first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (textBox1.Text.Trim() == "" || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Empty fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                if (MessageBox.Show($"Are you sure you want to delete this ID: {getID}?", "Confirmation Message"
                    , MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        try
                        {
                            connect.Open();
                            string updateData = "DELETE FROM categories WHERE id = @id";

                            using (SqlCommand cmd = new SqlCommand(updateData, connect))
                            {
                                cmd.Parameters.AddWithValue("@id", getID);
                                

                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Updated successfully!", "Information message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                clearFields();
                                displayCategories();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("An error occurred during update: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            displayCategories();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(getID == 0)
            {

            }
        }
    }
}