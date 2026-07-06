using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Icedel
{
    public partial class FixDep : Form
    {



        private string fname, lname, Acno, acbal;
        //private double depositamount;
        public FixDep(string firstname, string lastname, string Acno, string acbal)
        {
            //th this.txtFi = firstname;
            // this.txtFirst
            this.fname = firstname;
            this.lname = lastname;
            this.Acno = Acno;
            this.acbal = acbal;

            InitializeComponent();
            fetchDetail();
            this.ShowInTaskbar = false;

        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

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


        private void fetchDetail()
        {
            // txtFirst.Text = 
            // txtFirst = lname;
            txtFirst.Text = fname;
            txtLast.Text = lname;
            txtAc.Text = Acno;
            txtBal.Text = acbal;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //int track = 0;
        double DepAmount;

        // string fname, lname, Acno, maturedAmount, startDate, endDate;
        private void button1_Click(object sender, EventArgs e)
        {

            if (!double.TryParse(txtDep.Text, out DepAmount))
            {
                MessageBox.Show("Invalid deposit amount.");
                return;
            }

            fname = txtFirst.Text;
            lname = txtLast.Text;
            Acno = txtAc.Text;
            string maturedAmount = txtReceive.Text; // Ensure this is correctly handled
            string startDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string endDate = dateTimePicker2.Value.ToString("yyyy-MM-dd"); // Assuming a second DateTimePicker for end date

            using (MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;"))
            {
                con.Open();
                MySqlTransaction transaction = con.BeginTransaction();
                MySqlCommand cmd = con.CreateCommand();
                cmd.Transaction = transaction;

                try
                {

                    // Insert into fixdeposit
                    cmd.CommandText = "INSERT INTO fixdeposit (firstname, lastname, account_number, depositamount, matured_amount, start_date, end_date) " +
                                      "VALUES (@FN, @LN, @AN, @DA, @MA, @SD, @ED)";
                    cmd.Parameters.AddWithValue("@FN", fname);
                    cmd.Parameters.AddWithValue("@LN", lname);
                    cmd.Parameters.AddWithValue("@AN", Acno);
                    cmd.Parameters.AddWithValue("@DA", DepAmount);
                    cmd.Parameters.AddWithValue("@MA", maturedAmount);
                    cmd.Parameters.AddWithValue("@SD", startDate);
                    cmd.Parameters.AddWithValue("@ED", endDate);
                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();

                    // Update account balance
                    cmd.CommandText = "UPDATE account SET balance = balance - @DA WHERE accid = @AN";
                    cmd.Parameters.AddWithValue("@DA", DepAmount);
                    cmd.Parameters.AddWithValue("@AN", Acno);
                    cmd.ExecuteNonQuery();

                    // Commit the transaction
                    transaction.Commit();
                    MessageBox.Show("Registration successful!");
                    this.Close();
                    // track = 1;
                    // Clear form fields
                    GetReceit();
                    txtFirst.Clear();
                    txtLast.Clear();
                    txtAc.Clear();
                    txtReceive.Clear();
                    dateTimePicker1.ResetText();
                    dateTimePicker2.ResetText();
                    txtDep.Clear();
                    txtBal.Clear();

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"An error occurred: {ex.Message}");
                }


            }

        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }


        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                // Load the image
                Image logo = Image.FromFile("C:\\Users\\Elva\\source\\IceD\\Icedel\\Icedel\\icedel.jpg");

                // Define the location and size for the image on the page
                int logoX = 50; // X-coordinate
                int logoY = 50; // Y-coordinate
                int logoWidth = 80; // Width of the logo
                int logoHeight = 80; // Height of the logo

                // Draw the image on the graphics object
                e.Graphics.DrawImage(logo, new Rectangle(logoX, logoY, logoWidth, logoHeight));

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
                SizeF locationSize = e.Graphics.MeasureString("FIXED DEPOSIT RECEIPT", new Font("Century Gothic", 12, FontStyle.Bold));
                SizeF lineSize = e.Graphics.MeasureString("___________________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold));
                //  SizeF lineSize2 = e.Graphics.MeasureString("___________________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold));

                // Draw centered elements
                e.Graphics.DrawString(subtitle, new Font("Century Gothic", 14, FontStyle.Bold), Brushes.Black,
                    new PointF(centerX - subtitleSize.Width / 2, centerY - 40)); // Adjust Y for spacing above center
                e.Graphics.DrawString(contact, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black,
                    new PointF(centerX - contactSize.Width / 2, centerY - 20)); // Adjust Y slightly below subtitle
                e.Graphics.DrawString("FIXED DEPOSIT RECEIPT", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black,
                    new PointF(centerX - locationSize.Width / 2, centerY - 2)); // Adjust Y slightly above subtitle
                                                                                // e.Graphics.DrawString(location, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black,
                e.Graphics.DrawString("___________________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black,
                   new PointF(centerX - lineSize.Width / 2, centerY + 8)); // Adjust Y for spacing below contact

                //  e.Graphics.DrawString("_________________________________________________________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black,
                //  new PointF(centerX - lineSize.Width / 2, centerY + 2)); // Adjust Y for spacing below contact



                //int depamount = Convert.ToInt32(txtDep.Text);


                string datestart = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                string enddate = dateTimePicker2.Value.ToString("yyyy-MM-dd");

                // Draw extracted data
                // Setting up the names and other information with increased font size
                e.Graphics.DrawString("Lastname: " + fname, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 120));
                e.Graphics.DrawString("FirstName: " + lname, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 140)); // Moved down by 20
                e.Graphics.DrawString("Deposit Amount: GH " + DepAmount, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 160)); // Moved down by 20
                e.Graphics.DrawString("Start date: " + datestart, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 180)); // Moved down by 20
                e.Graphics.DrawString("End date: " + enddate, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Black, new Point(45, pos + 200)); // Moved down by 20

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

#pragma warning disable CS0219 // Variable is assigned but its value is never used
        int lineSpacing = 20;

        private void printPreviewDialog1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {

        }

        private void FixDep_Load(object sender, EventArgs e)
        {

        }
#pragma warning restore CS0219 // Variable is assigned but its value is never used

        //       e.Graphics.DrawString("******Powered by: GrockTech Consult******", new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(50, pos + 80));


        //     e.Graphics.DrawString("Grand Total: GH¢" + GrdTotal.Text + ".00", new Font("Centry Gothic", 8, FontStyle.Bold), Brushes.Crimson, new Point(50, pos + 40));
        //e.Graphics.DrawString("***************************GrockTech Consult**********************" , new Font("Centry Gothic", 8, FontStyle.Bold), Brushes.Crimson, new Point(50, pos + 50 + lineSpacing));
        //   e.Graphics.DrawLine(Pens.Black, new Point(50, pos + 70), new Point(250, pos + 70));

        // Draw the footer text




        //    Subtotal = Convert.ToInt32(Quantity.Text) * Pprice;




    }
}
