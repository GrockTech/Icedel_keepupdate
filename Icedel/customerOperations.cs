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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Icedel
{
    public partial class customerOperations : Form
    {
        public customerOperations()
        {
            InitializeComponent();
            DisplayCustomers();
            this.ShowInTaskbar = false;
        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");


        private void customerOperations_Load(object sender, EventArgs e)
        {

        }
        private void DisplayCustomers()
        {
            


            string Query = "select custid, firstname,lastname, street, city, region,phone, date, email from tblcustomer";
            MySqlCommand cmd = new MySqlCommand(Query, con);


            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            var ds = new DataSet();
            da.Fill(ds);
            // we fill data grid with the acutal data in db
            csop.DataSource = ds.Tables[0];
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (csop.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {

                csop.CurrentRow.Selected = true;
                txtlast.Text = csop.Rows[e.RowIndex].Cells["lastname"].FormattedValue.ToString();
                txtFirst.Text = csop.Rows[e.RowIndex].Cells["firstname"].FormattedValue.ToString();
                txtContact.Text = csop.Rows[e.RowIndex].Cells["phone"].FormattedValue.ToString();
                txtStreet.Text = csop.Rows[e.RowIndex].Cells["street"].FormattedValue.ToString();
                txtcust.Text = csop.Rows[e.RowIndex].Cells["custid"].FormattedValue.ToString();
                custid = Convert.ToInt32(csop.Rows[e.RowIndex].Cells["custid"].Value);
            }

            Image clientphoto = GetCustomerPhoto(custid);
            if (clientphoto != null)
            {
                pictureBox2.Image = clientphoto;
            }

        }

        private Image GetCustomerPhoto(int customerId)
        {
            Image customerImage = null;
            string query = "SELECT photo FROM tblcustomer WHERE custid = @custid";

            using (MySqlConnection conn = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense"))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@custid", customerId);

                        // Execute the query and get the photo as a byte array
                        object result = cmd.ExecuteScalar();  // Returns the first column of the first row

                        if (result != null && result != DBNull.Value)
                        {
                            byte[] photoData = (byte[])result;

                            if (photoData.Length > 0) // Ensure there's data
                            {
                                using (MemoryStream ms = new MemoryStream(photoData))
                                {
                                    customerImage = Image.FromStream(ms);
                                }
                            }
                            else
                            {
                                MessageBox.Show("No image data found for customer ID: " + customerId);
                            }
                        }
                        else
                        {
                            MessageBox.Show("No result found for customer ID: " + customerId);
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("General error: " + ex.ToString());
                }
            }

            return customerImage;
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            AdminLogin ld = new AdminLogin();
            ld.Show();
            this.Close();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
        int custid;

        private void button2_Click(object sender, EventArgs e)
        {
            string lastname, firstname, contact, street;
            lastname = txtlast.Text;
            firstname = txtFirst.Text;
            contact = txtContact.Text;
            street = txtStreet.Text;




            if (lastname == "" || firstname == "" || contact == "" || street == "")
            {
                MessageBox.Show("Select the Customer ");
            }
            else
            {
                try
                {


                    if (int.TryParse(txtcust.Text, out custid))
                    {

                        // we open db connection 
                        con.Open();
                        MySqlCommand cmd = new MySqlCommand("UPDATE tblcustomer SET lastname = @LastName, firstname = @FirstName, phone = @Contact, street = @Street WHERE custid = @custid", con);

                        // Add parameters
                        cmd.Parameters.AddWithValue("@LastName", lastname);
                        cmd.Parameters.AddWithValue("@FirstName", firstname);
                        cmd.Parameters.AddWithValue("@Contact", contact);
                        cmd.Parameters.AddWithValue("@Street", street);
                        cmd.Parameters.AddWithValue("@custid", custid);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Customer Detail Updated");
                        con.Close();
                        DisplayCustomers();
                    }
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.ToString());
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string searchTerm = txtsearch.Text.Trim();
            SearchProducts(searchTerm);

        }

        private void txtdel_Click(object sender, EventArgs e)
        {
            // delete



        }
        private void SearchProducts(string searchTerm)
        {
            try
            {

                string Query = "SELECT * FROM tblcustomer WHERE lastname LIKE @SearchTerm";
                //    SqlDataAdapter adapter = new SqlDataAdapter(Query, Con);
                MySqlCommand cmd = new MySqlCommand(Query, con);
                // con.Open();
                cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                DataTable dt = new DataTable();
                // adapter.Fill(dt);



                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                var ds = new DataSet();
                da.Fill(ds);
                // we fill data grid with the acutal data in db
                csop.DataSource = ds.Tables[0];

                //.DataSource = dt;
                // ProductsDVG.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }

        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("DELETE from tblcustomer where custid = @custid", con);
                cmd.Parameters.AddWithValue("@custid", custid);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer deleted");

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
            finally
            {
                con.Close();
                DisplayCustomers();

            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            DisplayCustomers();
        }
    }
}
