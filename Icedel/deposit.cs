using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Icedel
{
    
    public partial class deposit : Form
    {
        private double cbalance;
        public deposit()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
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
                  //  txtBal.Text = rd1["balance"].ToString();
                    textBox1.Text = rd1["lastname"].ToString();
                    textBox2.Text = rd1["firstname"].ToString();
                    //     txtfirst.Text = rd1["firstname"].ToString(); // Assuming you have a textbox for the first name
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


        //get photo query 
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




        //private void btnDeposit_Click(object sender, EventArgs e)
        //{
        //    string acno, date, narrate;
        //    double bal, deposit, currentbal;
        //   // string currentbal = txtbalance.Text;
        //    //taking values from field respecively 
        //    acno = searchBox.Text;
        //    // date = dateTimePicker1.Text;
        //    date = dateTimePicker1.Value.ToString("yyyy-MM-dd");
        //    bal = double.Parse(txtBal.Text);
        //    deposit = double.Parse(txtDep.Text);
        //    //bal = double.Parse(txtbalance.Text);
        //    narrate = txtNarrate.Text;
        //    string fname = textBox1.Text;
        //    string lname = textBox2.Text;

        //    con.Open();
        //    MySqlCommand cmd = new MySqlCommand();
        //    MySqlTransaction transaction;
        //    transaction = con.BeginTransaction();
        //    cmd.Connection = con;
        //    cmd.Transaction = transaction;
        //    try
        //    {
        //        if(txtDep.Text == "" || acno == "")
        //        {
        //            MessageBox.Show("enter a valid amount");
        //        }
        //        else
        //        {


        //        // we are inserting data from form to transaction table 
        //        cmd.CommandText = "insert into transactions(accid, first_name, last_name,date,narration, bal,deposit ) values(@AC, @FN, @LN, @DD, @NR, @BL, @DP) ";
        //        cmd.Parameters.AddWithValue("@AC", acno);
        //        cmd.Parameters.AddWithValue("@FN", fname);
        //        cmd.Parameters.AddWithValue("@LN", lname);
        //        cmd.Parameters.AddWithValue("@DD", date);
        //        cmd.Parameters.AddWithValue("@NR",narrate);
        //        cmd.Parameters.AddWithValue("@BL", bal + deposit);
        //        cmd.Parameters.AddWithValue("@DP", deposit);
        //        cmd.ExecuteNonQuery();

        //        // this is where we update account to reflect the depsited amount   
        //        cmd.CommandText = "update account set balance = balance + '" + deposit + "' where accid = '" + acno + "' ";
        //        cmd.ExecuteNonQuery();
        //        transaction.Commit();
        //        MessageBox.Show("Cash Deposited successfuly");

        //        searchBox.Clear();
        //        dateTimePicker1.ResetText();
        //        txtBal.Clear();
        //        txtDep.Clear();
        //        txtNarrate.Clear();

        //        cmd.CommandText = "SELECT balance FROM account WHERE accid = @acno";
        //        cmd.Parameters.AddWithValue("@acno", acno);
        //        bal = Convert.ToDouble(cmd.ExecuteScalar());
        //        txtbalance.Text = "GH₵" + "" + bal.ToString("N2")  ;

        //    }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.ToString());
        //    }
        //    finally
        //    {
        //        con.Close();
        //    }



        //}
      //  MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDep.Text) || string.IsNullOrWhiteSpace(searchBox.Text))
            {
                MessageBox.Show("Enter a valid amount");
                return;
            }

            string acno = searchBox.Text;
            string date = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            double bal = double.Parse(txtBal.Text);
            double deposit = double.Parse(txtDep.Text);
            string narrate = txtNarrate.Text;
            string fname = textBox1.Text;
            string lname = textBox2.Text;

            using (MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;"))
            {
                con.Open();
                using (MySqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // INSERT into transactions
                        using (MySqlCommand cmd1 = new MySqlCommand(
                            "INSERT INTO transactions(accid, first_name, last_name, date, narration, bal, deposit) " +
                            "VALUES(@AC, @FN, @LN, @DD, @NR, @BL, @DP)", con, transaction))
                        {
                            cmd1.Parameters.AddWithValue("@AC", acno);
                            cmd1.Parameters.AddWithValue("@FN", fname);
                            cmd1.Parameters.AddWithValue("@LN", lname);
                            cmd1.Parameters.AddWithValue("@DD", date);
                            cmd1.Parameters.AddWithValue("@NR", narrate);
                            cmd1.Parameters.AddWithValue("@BL", bal + deposit);
                            cmd1.Parameters.AddWithValue("@DP", deposit);
                            cmd1.ExecuteNonQuery();
                        }

                        // UPDATE account balance
                        using (MySqlCommand cmd2 = new MySqlCommand(
                            "UPDATE account SET balance = balance + @DP WHERE accid = @AC", con, transaction))
                        {
                            cmd2.Parameters.AddWithValue("@DP", deposit);
                            cmd2.Parameters.AddWithValue("@AC", acno);
                            cmd2.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        MessageBox.Show("Cash deposited successfully");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("ERROR: " + ex.Message);
                        return;
                    }
                }

                // ALWAYS refresh balance after commit
                using (MySqlCommand cmd3 = new MySqlCommand("SELECT balance FROM account WHERE accid = @AC", con))
                {
                    cmd3.Parameters.AddWithValue("@AC", acno);
                    double newBal = Convert.ToDouble(cmd3.ExecuteScalar());
                    txtbalance.Text = "GH₵ " + newBal.ToString("N2");
                }
            }

            // Clear fields
            searchBox.Clear();
            txtBal.Clear();
            txtDep.Clear();
            txtNarrate.Clear();
        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtBal_TextChanged(object sender, EventArgs e)
        {

        }

        private void deposit_Load(object sender, EventArgs e)
        {

        }
    }
}
