using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text.xml;
using MySql.Data.MySqlClient;
namespace Icedel
{
    public partial class LoanApplication : Form
    {
        private string receiptFname;
        private string receiptLname;
        private double receiptreqamt;
        private string receiptStartDate;
        private string receiptEndDate;
        private double amt2pay;

        public LoanApplication()
        {
            InitializeComponent();
            custID();
            this.ShowInTaskbar = false;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");
        private void label10_Click(object sender, EventArgs e)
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
                    label15.Text = "2000";

                }
                else
                {
                    int a;
                    a = int.Parse(dr[0].ToString());

                    a = a + 1;
                    label15.Text = a.ToString();
                }
                con.Close();
            }
        }


        private void Reset()
        {
            txtPay.Clear();
            txtfname.Clear();
            txtGphone.Clear();
            txtHouseAd.Clear();
            txtPurpose.Clear();
            txtAmntRequest.Clear();
            txtCard.Clear();
            txtAc.Clear();
        }
        private void txtSubmit_Click(object sender, EventArgs e)
        {
            string fname, lname, cid, card, date, phone, houseadd, gname, gphone, duration, purpose, enddate;

            fname = txtfname.Text;
            lname = txtlname.Text;
            cid = txtAc.Text;
            date = txtDate.Text;
            enddate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            card = txtCard.Text;
            phone = txtcontact.Text;
            houseadd = txtHouseAd.Text;
            gname = txtGName.Text;
            gphone = txtGphone.Text;
            double reqAmnt = double.Parse(txtAmntRequest.Text.Trim());
            double amounttopay = double.Parse(txtPay.Text);
            duration = Duration.Text;
            purpose = txtPurpose.Text;

            try
            {
                con.Open();
                MySqlTransaction transaction = con.BeginTransaction();
                MySqlCommand cmd = con.CreateCommand();
                cmd.Transaction = transaction;

                try
                {
                    // Insert into loan_info
                    cmd.CommandText = "INSERT INTO loan_info (accno, loanamount, duration, purpose, payamount, end_date) VALUES (@cid, @reqAmnt, @duration, @purpose, @amounttopay, @enddate)";
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.Parameters.AddWithValue("@reqAmnt", reqAmnt);
                    cmd.Parameters.AddWithValue("@duration", duration);
                    cmd.Parameters.AddWithValue("@purpose", purpose);
                    cmd.Parameters.AddWithValue("@amounttopay", amounttopay);
                    cmd.Parameters.AddWithValue("@enddate", enddate);
                    cmd.ExecuteNonQuery();

                    // Insert into loantbl
                    cmd.CommandText = "INSERT INTO loantbl (firstname, lastname, cid, card, date, phone, houseaddress) VALUES (@firstname, @lastname, @cid, @card, @date, @phone, @houseadd)";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@firstname", fname);
                    cmd.Parameters.AddWithValue("@lastname", lname);
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.Parameters.AddWithValue("@card", card);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@houseadd", houseadd);
                    cmd.ExecuteNonQuery();

                    // Insert into tblcustomer
                    string custID = label15.Text;
                    string acctype = "Loan Account";
                    string desc = "Loan";
                    cmd.CommandText = "INSERT INTO tblcustomer (custid, lastname, firstname, street, city, region, phone, date, email, photo) " +
                                      "VALUES (@custid, @lname, @fname, @houseadd, @city, @region, @phone, @date, NULL, NULL)";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@custid", custID);
                    cmd.Parameters.AddWithValue("@fname", fname);
                    cmd.Parameters.AddWithValue("@lname", lname);
                    cmd.Parameters.AddWithValue("@houseadd", houseadd);
                    cmd.Parameters.AddWithValue("@city", lname); // Add your city here
                    cmd.Parameters.AddWithValue("@region", "Bono East"); // Add your region here
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.ExecuteNonQuery();

                    // Insert into account
                    cmd.CommandText = "INSERT INTO account (accid, cusid, acctype, description, balance) VALUES (@acNo, @custid, @actype, @desc, @bal)";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@acNo", cid);
                    cmd.Parameters.AddWithValue("@custid", custID);
                    cmd.Parameters.AddWithValue("@actype", acctype);
                    cmd.Parameters.AddWithValue("@desc", desc);
                    cmd.Parameters.AddWithValue("@bal", reqAmnt);
                    cmd.ExecuteNonQuery();
                    //custID();
                    
                    receiptLname = lname.ToString();
                    receiptFname = fname.ToString();
                    receiptStartDate = date.ToString();
                    receiptEndDate = date.ToString();
                    receiptreqamt = reqAmnt;
                    amt2pay = amounttopay;


                    // Commit the transaction
                    transaction.Commit();
                    MessageBox.Show("Loan form submitted successfully");
                    //custID++;
                    Reset();
                    
                    GetReceit();
                }
                catch (Exception ex)
                {
                    // Rollback the transaction on error
                    transaction.Rollback();
                    MessageBox.Show("Transaction Error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
       
        private void GetReceit()
        {


            // Set the paper size for printing
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("A4", 827, 1169);

            // Debugging statement before showing the print preview dialog
            Console.WriteLine("Showing print preview dialog...");
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                // Debugging statement before printing
                Console.WriteLine("Print preview OK clicked, starting print...");
                printDocument1.Print();
                //CusIDCB.SelectedIndex = -1;
                //CusNameCB.Text = "";
                //Del();


            }



        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                // Load the image
               // Image logo = Image.FromFile("C:\\Users\\Elva\\source\\IceD\\Icedel\\Icedel\\icedel.jpg");

                // Define the location and size for the image on the page
                int logoX = 50; // X-coordinate
                int logoY = 50; // Y-coordinate
                int logoWidth = 80; // Width of the logo
                int logoHeight = 80; // Height of the logo

                // Draw the image on the graphics object
              //  e.Graphics.DrawImage(logo, new Rectangle(logoX, logoY, logoWidth, logoHeight));

                string contact = "JEMA, KINTAMPO SOUTH";
                string subtitle = "ICEDEL COOPERATIVE CREDIT UNION";


                //  string location = "Loc: Jema, Kintampo South";

                // Get the width of the printable area
                int printableWidth = e.PageBounds.Width;
                int pos = 50;

                // Calculate positions to center text
                // int titleX = (printableWidth / 2) - (int)e.Graphics.MeasureString("EVANS BAFFOE", new Font("Century Gothic", 10, FontStyle.Bold)).Width / 2;
                int subtitleX = (printableWidth / 2) - (int)e.Graphics.MeasureString(subtitle, new Font("Century Gothic", 6, FontStyle.Bold)).Width / 2;
                int contactX = (printableWidth / 2) - (int)e.Graphics.MeasureString(contact, new Font("Century Gothic", 6, FontStyle.Bold)).Width / 2;

                // Calculate center positions
                //  int centerX = 595 / 2;
                int lineWidth = 480; // Approximate width of the dashed line

                // Center the text elements on the A4 page
                // Define A4 page dimensions in pixels (assuming 96 DPI)
                int pageWidth = 794; // Width in pixels
                int pageHeight = 1123; // Height in pixels

                // Calculate center positions
                int centerX = pageWidth / 2;
                int centerY = pageHeight / 10;

                // Measure string sizes
                SizeF subtitleSize = e.Graphics.MeasureString(subtitle, new Font("Century Gothic", 14, FontStyle.Bold));
                SizeF contactSize = e.Graphics.MeasureString(contact, new Font("Century Gothic", 12, FontStyle.Bold));
                SizeF locationSize = e.Graphics.MeasureString("LOAN RECEIPT", new Font("Century Gothic", 12, FontStyle.Bold));
                SizeF lineSize = e.Graphics.MeasureString("___________________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold));
                //  SizeF lineSize2 = e.Graphics.MeasureString("___________________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold));

                // Draw centered elements
                e.Graphics.DrawString(subtitle, new Font("Century Gothic", 14, FontStyle.Bold), Brushes.Black,
                    new PointF(centerX - subtitleSize.Width / 2, centerY - 40)); // Adjust Y for spacing above center
                e.Graphics.DrawString(contact, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black,
                    new PointF(centerX - contactSize.Width / 2, centerY - 20)); // Adjust Y slightly below subtitle
                e.Graphics.DrawString("LOAN RECEIPT", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black,
                    new PointF(centerX - locationSize.Width / 2, centerY - 2)); // Adjust Y slightly above subtitle
                                                                                // e.Graphics.DrawString(location, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black,
                e.Graphics.DrawString("___________________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black,
                   new PointF(centerX - lineSize.Width / 2, centerY + 8)); // Adjust Y for spacing below contact



                //     string datestart = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                //   string date = dateTimePicker2.Value.ToString("yyyy-MM-dd");

                // Draw extracted data
                // Setting up the names and other information with increased font size
                e.Graphics.DrawString("Lastname: " + receiptFname, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 120));
                e.Graphics.DrawString("FirstName: " + receiptLname, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 140)); // Moved down by 20
                e.Graphics.DrawString("Requested Amount: GH " + receiptreqamt, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 160));
                // Moved down by 20

                e.Graphics.DrawString("Amount be Paid: GH " + amt2pay, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 180));
                e.Graphics.DrawString("Start date: " + receiptStartDate, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 200)); // Moved down by 20
                e.Graphics.DrawString("End date: " + receiptEndDate, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 220)); // Moved down by 20

                e.Graphics.DrawString("Loan Rate: ", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 260)); // Moved down by 20

                e.Graphics.DrawString("Signature:...................................", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(500, pos + 260)); // Moved down by 20

                e.Graphics.DrawString("*****************************************************************************************************************", new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(45, pos + 280)); // Moved down by 20

                pos += 80;
                this.TopMost = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during printing: {ex.Message}", "Printing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void LoanApplication_Load(object sender, EventArgs e)
        {
            custID();
        }
    }


}
