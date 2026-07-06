using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Icedel
{
    public partial class AccountRegistration : Form
    {
        public AccountRegistration()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
        }

        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        public void custID()
        {
            con.Open();
            string query = "select max(custid) from tblCustomer";
            MySqlCommand cmd = new MySqlCommand(query, con);

            MySqlDataReader dr;
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {

                string val = dr[0].ToString();
                if (val == "")
                {
                    cusIDLabel.Text = "1000";

                }
                else
                {
                    int a;
                    a = int.Parse(dr[0].ToString());

                    a = a + 1;
                    cusIDLabel.Text = a.ToString();
                }
                con.Close();
            }




        }

        private void AccountRegistration_Load(object sender, EventArgs e)
        {
            custID();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1;
            button3.BackColor = ColorTranslator.FromHtml("#d90a0a");
            button4.BackColor = ColorTranslator.FromHtml("#12b4cc");

        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;

            button4.BackColor = ColorTranslator.FromHtml("#12b4cc");
            button3.BackColor = ColorTranslator.FromHtml("#d90a0a ");

        }

        public void Reset()
        {
            txtFirstname.Text = "";
            txtLastname.Text = "";
            txtmail.Text = "";
            txtPhone.Text = "";
            txtStreet.Text = "";
            txtCity.Text = "";
            txtBal.Text = "";
            txtAcNo.Text = "";
            txtDesc.Text = "";

        }

        private byte[] getPhoto()
        {
            if (uploadclient.Image == null)
            {
                throw new InvalidOperationException("Image is null");
            }

            using (MemoryStream stream = new MemoryStream())
            {
                uploadclient.Image.Save(stream, uploadclient.Image.RawFormat);
                return stream.ToArray();
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {


            string cid, lname, fname, street, city, state, phone, date, email, acNo, actype, desc;

            cid = cusIDLabel.Text;
            double bal;
            lname = txtLastname.Text;
            fname = txtFirstname.Text;
            street = txtStreet.Text;
            city = txtCity.Text;
            state = txtState.Text;
            phone = txtPhone.Text;
            date = txtDate.Text;
            email = txtmail.Text;

            acNo = txtAcNo.Text;
            actype = AcType.Text;
            desc = txtDesc.Text;
            bal = double.Parse(txtBal.Text);

            if (lname == "" || fname == ""  || date == "" || acNo == "" || actype == "")
            {
                MessageBox.Show("All fields are required");

            }
            else
            {




                con.Open();
                MySqlCommand cmd = new MySqlCommand();
                MySqlTransaction transaction;
                transaction = con.BeginTransaction();


                cmd.Connection = con;
                cmd.Transaction = transaction;


                try
                {
                    cmd.CommandText = "INSERT INTO tblcustomer (custid, lastname, firstname, street, city, region, phone, date, email, photo) " +
    "VALUES (@cid, @lname, @fname, @street, @city, @region, @phone, @date, @email, @photo)";

                    // cmd.CommandText = "INSERT INTO tblcustomer (custid, lastname, firstname, street, city, region, phone, date,email, photo) " +
                    //    "VALUES (@cid, @lname, @fname, @street, @city, @email, @phone, @date, @region, @photo)";
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.Parameters.AddWithValue("@lname", lname);
                    cmd.Parameters.AddWithValue("@fname", fname);
                    cmd.Parameters.AddWithValue("@street", street);
                    cmd.Parameters.AddWithValue("@city", city);
                    cmd.Parameters.AddWithValue("@region", state);
                    cmd.Parameters.AddWithValue("@phone", phone);
                   
    
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@photo", getPhoto());
                    cmd.ExecuteNonQuery();
                
                    // Insert into the 'account' table
                    cmd.CommandText = "INSERT INTO account (accid, cusid, acctype, description, balance) VALUES (@acNo, @cid, @actype, @desc, @bal)";
                    cmd.Parameters.Clear();  // Clear parameters from the previous command
                    cmd.Parameters.AddWithValue("@acNo", acNo);
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.Parameters.AddWithValue("@actype", actype);
                    cmd.Parameters.AddWithValue("@desc", desc);
                    cmd.Parameters.AddWithValue("@bal", bal);
                    cmd.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Records inserted successfully");
                   
                    Reset();
                   // custID();

                }


                catch (Exception ex)
                {

                    transaction.Rollback();
                    MessageBox.Show(ex.ToString());


                }
                finally
                {
                    con.Close();
                }
            }


        }




        private void button2_Click(object sender, EventArgs e)
        {
            //this.Close();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK) { 
            uploadclient.Image = new Bitmap(openFileDialog.FileName); 
            }
        }
    }
}
