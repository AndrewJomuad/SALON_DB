using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PrelimAppsdev
{
    public partial class Form2 : Form
    {
        // Connection string moved inside the class so all methods can see it
        string connString = @"Server=ANDREW\SQLEXPRESS; Database=MIDTERM_DB; Integrated Security=True; TrustServerCertificate=True;";

        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    // Using your updated table INFO_DB and excluding QueNum (Identity)
                    string insertQuery = "INSERT INTO INFO_DB (FullName, Email, ContactNumber) " +
                                         "VALUES (@name, @email, @contact)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", textBox2.Text.Trim());

                        // Parsing for numeric(18,0) compatibility
                        if (decimal.TryParse(textBox3.Text.Trim(), out decimal contactVal))
                        {
                            cmd.Parameters.AddWithValue("@contact", contactVal);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@contact", 0);
                        }

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Data successfully saved to INFO_DB!", "Success");

                        textBox1.Clear();
                        textBox2.Clear();
                        textBox3.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error");
                }
            }
        }

        // FIX: Added these empty methods back to resolve your "does not exist" errors
        private void label1_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void Form2_Load(object sender, EventArgs e) { }
    }
}