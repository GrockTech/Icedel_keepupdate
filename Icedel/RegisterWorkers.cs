using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.Entity;
using MySql.Data.MySqlClient;

namespace Icedel
{
    public partial class RegisterWorkers : Form
    {
        public RegisterWorkers()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        //     MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=root; password=;");

        // btn registger function 
        private void button1_Click(object sender, EventArgs e)
        {
            string fullname = txtfullname.Text;
            string username = txtusername.Text;
            string password = txtpass.Text;

            if (string.IsNullOrEmpty(fullname) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("All fields are required");
                return;
            }

            try
            {
                using (var con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;"))
                {
                    con.Open();

                    // Check if the username already exists
                    string checkQuery = "SELECT COUNT(*) FROM admin WHERE username = @username";
                    using (var checkCmd = new MySqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@username", username);
                        int userExists = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (userExists > 0)
                        {
                            MessageBox.Show("Username already exists");
                            return;
                        }
                    }

                    // Insert the new user
                    string insertQuery = "INSERT INTO admin (fullname, username, password) VALUES (@fullname, @username, @password)";
                    using (var insertCmd = new MySqlCommand(insertQuery, con))
                    {
                        insertCmd.Parameters.AddWithValue("@fullname", fullname);
                        insertCmd.Parameters.AddWithValue("@username", username);
                        insertCmd.Parameters.AddWithValue("@password", password); // Consider hashing the password
                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("User registered successfully");
                    AdminLogin ad = new AdminLogin();
                    ad.Show();
                    this.Close();

                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void visible_CheckedChanged(object sender, EventArgs e)
        {
            if (visible.Checked)
            {
                txtpass.PasswordChar = '\0';
            }
            else
            {
                txtpass.PasswordChar = '*';
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RegisterWorkers_Load(object sender, EventArgs e)
        {

        }
    }
}

      //  private void pictureBox1_Click(object sender, EventArgs e)
       // {
         //   AdminLogin ad = new AdminLogin();
         //   ad.Show();
         //   this.Close();
        
    
    //   DataTable table = new DataTable();
    //  adapter.Fill(table);



        
    

