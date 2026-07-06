using iTextSharp.text.pdf;
using iTextSharp.text;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using MySql.Data.MySqlClient;

namespace Icedel
{
    public partial class statement : Form
    {
        public statement()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
        }
        string lastname, firstname, accountType, accno;


        private void btnAccount_Click(object sender, EventArgs e)
        {
            string acno = txtAccount.Text;
            string fromdate, todate;
            fromdate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            todate = dateTimePicker2.Value.ToString("yyyy-MM-dd");

            if (string.IsNullOrEmpty(acno))
            {
                MessageBox.Show("Please enter an account number.");
                return;
            }

            if (fromdate == "" || todate == "")
            {
                MessageBox.Show("Selct the range", "info");
            }
            var statementData = GetStatementData(acno, fromdate, todate);

            // Bind data to DataGridView
            dataGridView1.DataSource = statementData;
        }
        private void getUserDetails()

        {
            string con = "server=localhost; database=bankdb; username=gidcode; password=techsense;";

            // string accountDetails = "SELECT t.accid FROM transactions  t INNER JOIN account a ON t.accid = a.accid INNER JOIN tblcustomer c ON a.cusid = c.custid  ";
            string accountDetails = "SELECT t.accid, c.* FROM transactions t INNER JOIN account a ON t.accid = a.accid INNER JOIN tblcustomer c ON a.cusid = c.custid";


            MySqlConnection coonn = new MySqlConnection(con);

            coonn.Open();
            MySqlCommand cmd = new MySqlCommand(accountDetails, coonn);
            cmd.Connection = coonn;
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {

                // accountType = reader["acctype"].ToString();
                firstname = reader["firstname"].ToString();
                lastname = reader["lastname"].ToString();
                accno = reader["accid"].ToString();

                //txtbl.Text = dataReader["balance"].ToString();

            }



        }

        private DataTable GetStatementData(string acno, string fromdate, string todate)
        {
            DataTable dt = new DataTable();


            string con = "server=localhost; database=bankdb; username=gidcode; password=techsense;";
            using (MySqlConnection conn = new MySqlConnection(con))
            {

                string querry = "SELECT * from transactions WHERE accid = @AccoutNo AND date BETWEEN @Fdate AND @Tdate";




                using (MySqlCommand cmd = new MySqlCommand(querry, conn))
                {

                    cmd.Parameters.AddWithValue("@AccoutNo", acno);
                    cmd.Parameters.AddWithValue("@Fdate", fromdate);
                    cmd.Parameters.AddWithValue("@Tdate", todate);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);


                }

            }


            return dt;
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            AdminLogin adminLogin = new AdminLogin();
            adminLogin.Show();
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "PDF (*.pdf)|*.pdf";
                save.FileName = "Statement.pdf";
                bool ErrorMessage = false;
                if (save.ShowDialog() == DialogResult.OK)
                {
                    if (File.Exists(save.FileName))
                    {
                        try
                        {
                            File.Delete(save.FileName);
                        }
                        catch (Exception ex)
                        {
                            ErrorMessage = true;
                            MessageBox.Show("Unable to write data to disk: " + ex.Message);
                        }
                    }
                    if (!ErrorMessage)
                    {
                        try
                        {
                            // Create PdfPTable for DCS
                            PdfPTable pTable1 = new PdfPTable(dataGridView1.Columns.Count);
                            pTable1.DefaultCell.Padding = 2;
                            pTable1.WidthPercentage = 100;
                            pTable1.HorizontalAlignment = Element.ALIGN_LEFT;
                            foreach (DataGridViewColumn col in dataGridView1.Columns)
                            {
                                PdfPCell pCell = new PdfPCell(new Phrase(col.HeaderText));
                                pTable1.AddCell(pCell);
                            }
                            foreach (DataGridViewRow viewRow in dataGridView1.Rows)
                            {
                                foreach (DataGridViewCell dcell in viewRow.Cells)
                                {
                                    pTable1.AddCell(dcell.Value?.ToString() ?? string.Empty);
                                }
                            }

                            using (FileStream fileStream = new FileStream(save.FileName, FileMode.Create))
                            {


                                getUserDetails();
                                Paragraph heading = new Paragraph("STATEMENT\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16));
                                Paragraph subheading = new Paragraph("ICEDEL COPERATIVE CREDIT UNION\n\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14));
                                string cashiername;
                                //  cashiername = Form1.recby;

                                Paragraph sign = new Paragraph("Signed By:", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14));
                                Paragraph fname = new Paragraph("Fullname:" + firstname + " " + lastname, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10));
                                Paragraph accountNumber = new Paragraph("Account Number:" + " " + accno, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10));



                                Document document = new Document(PageSize.A4, 8f, 16f, 16f, 8f);
                                PdfWriter.GetInstance(document, fileStream);
                                document.Open();
                                document.Add(heading);
                                document.Add(subheading);
                                document.Add(fname);
                                document.Add(new Paragraph("\n"));
                                document.Add(accountNumber);
                                document.Add(new Paragraph("\n\n"));
                                document.Add(pTable1);
                                document.Add(new Paragraph("\n\n")); // Add some space between the tables
                                                                     //    document.Add(pTable2);
                                document.Add(new Paragraph("\n\n")); // Add some space between the tables

                                document.Add(sign);
                                document.Close();
                                fileStream.Close();
                            }
                            MessageBox.Show("Data Exported Successfully", "Info");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error while exporting data: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No Record Found", "Info");
            }

        }

        private void statement_Load(object sender, EventArgs e)
        {

        }
    }
}
