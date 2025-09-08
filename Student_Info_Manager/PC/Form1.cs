using System.Data;
using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace PC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LoadData()
        {
            string connectionString = "Data Source=ADNIN\\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT * FROM Students";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        { 

            string connectionString = "Data Source=ADNIN\\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT * FROM Students WHERE 1=1";

            string name = textBox1.Text.Trim();
            string idText = textBox2.Text.Trim();
            string dept = textBox3.Text.Trim();
            string country = comboBox1.SelectedItem?.ToString() ?? "";

            string sex = "";
            if (radioButton1.Checked)
                sex = "Male";
            else if (radioButton2.Checked)
                sex = "Female";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;

                    if (!string.IsNullOrEmpty(idText))
                    {
                        query += " AND Id = @Id";
                        cmd.Parameters.AddWithValue("@Id", int.Parse(idText));
                    }

                    if (!string.IsNullOrEmpty(name))
                    {
                        query += " AND Name = @Name";
                        cmd.Parameters.AddWithValue("@Name", name);
                    }

                    if (!string.IsNullOrEmpty(dept))
                    {
                        query += " AND Dept = @Dept";
                        cmd.Parameters.AddWithValue("@Dept", dept);
                    }

                    if (!string.IsNullOrEmpty(sex))
                    {
                        query += " AND Sex = @Sex";
                        cmd.Parameters.AddWithValue("@Sex", sex);
                    }

                    if (!string.IsNullOrEmpty(country))
                    {
                        query += " AND Country = @Country";
                        cmd.Parameters.AddWithValue("@Country", country);
                    }

                    cmd.CommandText = query;

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                MessageBox.Show("Please check the Confirm box to proceed with inserting data.", "Confirmation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string connectionString = "Data Source=ADNIN\\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True;";

                string query = "INSERT INTO Students (Id, Name, Dept, Sex, Country) VALUES (@Id, @Name, @Dept, @Sex, @Country)";

                string sex = "";
                if (radioButton1.Checked)
                    sex = "Male";
                else if (radioButton2.Checked)
                    sex = "Female";

                string country = comboBox1.SelectedItem?.ToString() ?? "";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", int.Parse(textBox2.Text));
                        cmd.Parameters.AddWithValue("@Name", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Dept", textBox3.Text);
                        cmd.Parameters.AddWithValue("@Sex", sex);
                        cmd.Parameters.AddWithValue("@Country", country);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("Data inserted successfully!");
                        LoadData();
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                MessageBox.Show("Please check the Confirm box to proceed with deleting data.", "Confirmation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string connectionString = "Data Source=ADNIN\\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True;";

                string query = "DELETE FROM Students WHERE Id = @Id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", int.Parse(textBox2.Text));

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record deleted successfully!");
                            LoadData();
                        }
                        else
                            MessageBox.Show("No record found with that ID.");

                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                MessageBox.Show("Please check the Confirm box to proceed with updating data.", "Confirmation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string connectionString = "Data Source=ADNIN\\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True;";

                if (!int.TryParse(textBox2.Text.Trim(), out int id))
                {
                    MessageBox.Show("Please enter a valid numeric ID.", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "UPDATE Students SET ";
                List<string> updates = new List<string>();
                SqlCommand cmd = new SqlCommand();

                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    updates.Add("Name = @Name");
                    cmd.Parameters.AddWithValue("@Name", textBox1.Text.Trim());
                }

                if (!string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    updates.Add("Dept = @Dept");
                    cmd.Parameters.AddWithValue("@Dept", textBox3.Text.Trim());
                }

                if (radioButton1.Checked || radioButton2.Checked)
                {
                    string sex = radioButton1.Checked ? "Male" : "Female";
                    updates.Add("Sex = @Sex");
                    cmd.Parameters.AddWithValue("@Sex", sex);
                }

                if (comboBox1.SelectedItem != null)
                {
                    updates.Add("Country = @Country");
                    cmd.Parameters.AddWithValue("@Country", comboBox1.SelectedItem.ToString());
                }

                if (updates.Count == 0)
                {
                    MessageBox.Show("Please fill in at least one field to update.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                query += string.Join(", ", updates) + " WHERE Id = @Id";
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.CommandText = query;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    cmd.Connection = conn;
                    try
                    {
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (rows > 0)
                        {
                            MessageBox.Show("Record updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                            MessageBox.Show("Please provide an existing ID to update its associated information.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
