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
using System.Windows.Forms.Design;

namespace Icedel
{
    public partial class Withdraw : Form
    {
        public Withdraw()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string value = searchBox.Text;

                string query1 = @"
        SELECT 
            account.balance, 
            tblcustomer.firstname, 
            tblcustomer.lastname
        FROM 
            account
        INNER JOIN 
            tblcustomer
        ON 
            account.cusid = tblcustomer.custid
        WHERE 
            account.accid = @accid";

                MySqlCommand cmd1 = new MySqlCommand(query1, con);
                cmd1.Parameters.AddWithValue("@accid", value);

                MySqlDataReader rd1 = cmd1.ExecuteReader();

                // Reading each and every row with a while loop
                while (rd1.Read())
                {
                    if (rd1["balance"] != DBNull.Value)
                    {
                        decimal balance = Convert.ToDecimal(rd1["balance"]);
                        txtBal.Text = balance.ToString("N2");
                    }
                    else
                    {
                        txtBal.Text = "0.00"; // or handle the null case as needed
                    }


                    textBox1.Text = rd1["lastname"].ToString();
                    textBox2.Text = rd1["firstname"].ToString();
                }
                //   int value1 = Int32.Parse(value);
                Image clientphoto = GetCustomerPhoto(value);
                if (clientphoto != null)
                {
                    pictureBox1.Image = clientphoto;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
            finally
            {
                con.Close();
            }

        }
        private Image GetCustomerPhoto(string value)
        {
            Image customerImage = null;
            // string query = "SELECT photo FROM tblcustomer WHERE custid = @custid";

            string query1 = @"
        SELECT 
            tblcustomer.photo 
           
        FROM 
            account
        INNER JOIN 
            tblcustomer
        ON 
            account.cusid = tblcustomer.custid
        WHERE 
            account.accid = @accid
        LIMIT 1
";

            using (MySqlConnection conn = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense"))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query1, conn))
                    {
                        cmd.Parameters.AddWithValue("@accid", value);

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
                                MessageBox.Show("No image data found for customer ID: " + value);
                            }
                        }
                        else
                        {
                            MessageBox.Show("No result found for customer ID: " + value);
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message.ToString());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("General error: " + ex.ToString());
                }
            }

            return customerImage;
        }


        private void btnDeposit_Click(object sender, EventArgs e)
        {
            string withdrawAmount;

            string acno, date, naration;
            double bal, withdraw;
            double currentBal;
            //taking values from field respecively 
            acno = searchBox.Text;
            date = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            //  date = dateTimePicker1.Value();
            bal = double.Parse(txtBal.Text);
            withdraw = double.Parse(txtWithdraw.Text);
            // currentBal = double.Parse(txtbalance.Text);
            naration = txtNarrate.Text;
            string fname, lname;
            fname = textBox1.Text;
            lname = textBox2.Text;

            con.Open();
            MySqlCommand cmd = new MySqlCommand();
            MySqlTransaction transaction;
            transaction = con.BeginTransaction();
            cmd.Connection = con;
            cmd.Transaction = transaction;
            try
            {
                // we are inserting data from form to transaction table 
                if (withdraw > bal)
                {
                    MessageBox.Show("Insufficient Balance");
                }
                else
                {


                    //cmd.CommandText = "insert into transactions(accid,date,narration,bal,withdraw) values('" + acno + "','" + date  + "', '" + naration + "',  '" + bal + "', '" + withdraw + "') ";
                    cmd.CommandText = "insert into transactions(accid, first_name, last_name,date,narration, bal,withdraw ) values(@accid, @first_name, @last_name, @date, @narration, @bal, @withdraw) ";
                    cmd.Parameters.AddWithValue("@accid", acno);
                    cmd.Parameters.AddWithValue("@first_name", fname);
                    cmd.Parameters.AddWithValue("@last_name", lname);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@narration", naration);
                    cmd.Parameters.AddWithValue("@bal", bal - withdraw);
                    cmd.Parameters.AddWithValue("@withdraw", withdraw);


                    cmd.ExecuteNonQuery();

                    // this is where we update account to reflect the depsited amount   
                    cmd.CommandText = "update account set balance = balance - '" + withdraw + "' where accid = '" + acno + "' ";
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    MessageBox.Show("Cash withdrawal successful");
                    cmd.CommandText = "SELECT balance FROM account WHERE accid = @acno";
                    cmd.Parameters.AddWithValue("@acno", acno);
                    bal = Convert.ToDouble(cmd.ExecuteScalar());
                    txtbalance.Text = "GH₵" + "" + bal.ToString("N2");

                    searchBox.Clear();
                    dateTimePicker1.ResetText();
                    txtBal.Clear();
                    txtWithdraw.Clear();
                    txtNarrate.Clear();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                con.Close();
            }




























        }

        private void Withdraw_Load(object sender, EventArgs e)
        {

        }

        private void searchBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
