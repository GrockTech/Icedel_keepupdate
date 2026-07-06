using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text.pdf;
using iTextSharp.text;
using MySql.Data.MySqlClient;

namespace Icedel
{
    public partial class cashdisbursement : Form
    {
        public cashdisbursement()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");


        private void cashdisbursement_Load(object sender, EventArgs e)
        {
            getBalance();
            getList();
        }
        private void getBalance()
        {
            // con.Open();

         
            if (con.State == ConnectionState.Closed) con.Open(); // Ensure connection is open

            MySqlCommand cmd = new MySqlCommand();
            MySqlTransaction transaction = con.BeginTransaction();
            cmd.Connection = con;
            cmd.Transaction = transaction;
            double balance;

            try
            {
                // Fetch the latest balance
                cmd.CommandText = "SELECT Balance FROM disbursements ORDER BY disb_id DESC LIMIT 1";

                object result = cmd.ExecuteScalar();

                // Check if the result is not null or DBNull
                if (result != null && result != DBNull.Value)
                {
                    balance = Convert.ToDouble(result);
                    txtBal.Text = "GH₵" + balance.ToString("N2");
                }
                else
                {
                    // Handle cases where there's no balance record
                    txtBal.Text = "GH₵0.00";
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        


        }
        private void getList()
        {


            if (con.State == ConnectionState.Closed) con.Open();
            string Query = "SELECT Description, Credit, Debit, date_disb, Balance FROM disbursements";

            MySqlCommand cmd = new MySqlCommand(Query, con);

            DataTable dt = new DataTable();




            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            var ds = new DataSet();
            da.Fill(ds);
            // we fill data grid with the acutal data in db
            dataGridView1.DataSource = ds.Tables[0];

            con.Close();
        }

        double trackTotal;
        private void button1_Click(object sender, EventArgs e)
        {


        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = con;

            string sortColumn = "date_disb"; // Default sort option
            string sortOrder = "ASC"; // Can be "ASC" or "DESC"
            string currentDate = DateTime.Now.ToString("yyyy-MM-dd"); // Get current date in the format 'YYYY-MM-DD'

            if (checkBox1.Checked)
            {
                cmd.CommandText = "SELECT * FROM disbursements WHERE date_disb = @currentDate ORDER BY " + sortColumn + " " + sortOrder;
                cmd.Parameters.AddWithValue("@currentDate", currentDate); // Use parameter to prevent SQL injection
            }
            else
            {
                cmd.CommandText = "SELECT * FROM disbursements ORDER BY " + sortColumn + " " + sortOrder;
            }

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            // Bind DataTable to your UI (e.g., DataGridView, ListView)
            dataGridView1.DataSource = dt;
        }


        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "PDF (*.pdf)|*.pdf";
                save.FileName = "Disbursement.pdf";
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


                                // getUserDetails();
                                Paragraph heading = new Paragraph("CASH DISBURSEMENT LIST\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16));
                                Paragraph subheading = new Paragraph("ICEDEL COPERATIVE CREDIT UNION\n\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14));
                                string cashiername;
                                //  cashiername = Form1.recby;

                                Paragraph sign = new Paragraph("Signed By:", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14));
                                // Paragraph fname = new Paragraph("Fullname:" + firstname + " " + lastname, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10));
                                // Paragraph accountNumber = new Paragraph("Account Number:" + " " + accno, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10));



                                Document document = new Document(PageSize.A4, 8f, 16f, 16f, 8f);
                                PdfWriter.GetInstance(document, fileStream);
                                document.Open();
                                document.Add(heading);
                                document.Add(subheading);
                                // document.Add(fname);
                                document.Add(new Paragraph("\n"));
                                //   document.Add(accountNumber);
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

        

        private void button2_Click(object sender, EventArgs e)
        {
            string desc = txtDesc.Text.Trim();
            string ddate = dateTimePicker1.Value.ToString("yyyy-MM-dd"); // Ensure date format is consistent

            double debit = 0, credit = 0;

            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double.TryParse(textBox1.Text.Trim(), out debit);
            }

            // Parse credit
            if (!string.IsNullOrWhiteSpace(textBox2.Text))
            {
                double.TryParse(textBox2.Text.Trim(), out credit);
            }

            // Ensure at least one of the values is provided
            if (string.IsNullOrWhiteSpace(desc) || (debit == 0 && credit == 0))
            {
                MessageBox.Show("All fields are required!");
                return;
            }

            if (con.State == ConnectionState.Closed) con.Open(); // Ensure connection is open

            MySqlTransaction transaction = con.BeginTransaction();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = con;
            cmd.Transaction = transaction;

            try
            {
                // Step 1: Get the last balance from disbursements table
                double lastBalance = 0;
                cmd.CommandText = "SELECT Balance FROM disbursements ORDER BY disb_id DESC LIMIT 1"; // Fetch last balance
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    lastBalance = Convert.ToDouble(result);
                }

                // Step 2: Calculate new balance
                double newBalance = lastBalance + credit - debit;

                // Step 3: Insert new record into disbursements
                cmd.CommandText = "INSERT INTO disbursements (Description, Debit, Credit, date_disb, Balance) VALUES (@Desc, @Debit, @Credit, @Date, @Balance)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Desc", desc);
                cmd.Parameters.AddWithValue("@Debit", debit);
                cmd.Parameters.AddWithValue("@Credit", credit);
                cmd.Parameters.AddWithValue("@Date", ddate);
                cmd.Parameters.AddWithValue("@Balance", newBalance);
                cmd.ExecuteNonQuery();

                // Step 4: Commit transaction
                transaction.Commit();
                
                MessageBox.Show("Transaction Successful");
                textBox1.Text = "";
                textBox2.Text = "";
                txtDesc.Text = "";

                getBalance(); // Refresh balance in UI
                getList();    // Refresh transaction list in UI
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }



    }
}

