using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using MySql.Data.MySqlClient;

namespace Icedel
{
    public partial class CashierStatement : Form
    {
        public CashierStatement()
        {
            InitializeComponent();
            getTodayTransaction();
            this.ShowInTaskbar = false;
            
        }

        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense");
        private void CashierStatement_Load(object sender, EventArgs e)
        {

        }
       
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
           
        }


     
        private void getTodayTransaction()
        {
            try
            {
                con.Open();

                string query = @"
        SELECT 
            first_name,
            last_name,
            date,
            deposit,
            withdraw
        FROM 
            transactions
        WHERE 
            STR_TO_DATE(date, '%Y-%m-%d') = CURDATE()
        ORDER BY date, ts_id;";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable transactions = new DataTable();
                        adapter.Fill(transactions);

                        // Calculate the running balance in C#
                        decimal runningBalance = 0;
                        DataTable resultTable = transactions.Clone(); // Clone the schema of the original table
                        resultTable.Columns.Add("balance", typeof(double)); // Add a new column for balance

                        foreach (DataRow row in transactions.Rows)
                        {
                            //decimal deposit = row.Field<int>("deposit");
                            //decimal withdraw = row.Field<int>("withdraw");
                            // runningBalance += deposit - withdraw;
                            int deposit = row.IsNull("deposit") ? 0 : Convert.ToInt32(row["deposit"]);
                            int withdraw = row.IsNull("withdraw") ? 0 : Convert.ToInt32(row["withdraw"]);
                            runningBalance += deposit - withdraw;
                            DataRow newRow = resultTable.NewRow();
                            newRow.ItemArray = row.ItemArray; // Copy the original row data
                            newRow["balance"] = runningBalance; // Add the calculated balance
                            resultTable.Rows.Add(newRow);
                        }

                        DCS.DataSource = resultTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                con.Close();
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {



            if (DCS.Rows.Count > 0)
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "PDF (*.pdf)|*.pdf";
                save.FileName = "casheirstatement.pdf";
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
                            PdfPTable pTable1 = new PdfPTable(DCS.Columns.Count);
                            pTable1.DefaultCell.Padding = 2;
                            pTable1.WidthPercentage = 100;
                            pTable1.HorizontalAlignment = Element.ALIGN_LEFT;
                            foreach (DataGridViewColumn col in DCS.Columns)
                            {
                                PdfPCell pCell = new PdfPCell(new Phrase(col.HeaderText));
                                pTable1.AddCell(pCell);
                            }
                            foreach (DataGridViewRow viewRow in DCS.Rows)
                            {
                                foreach (DataGridViewCell dcell in viewRow.Cells)
                                {
                                    pTable1.AddCell(dcell.Value?.ToString() ?? string.Empty);
                                }
                            }

                            using (FileStream fileStream = new FileStream(save.FileName, FileMode.Create))
                            {

                                Paragraph heading = new Paragraph("CASHIER STATEMENT\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16));
                                Paragraph subheading = new Paragraph("ICEDEL COPERATIVE CREDIT UNION\n\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14));
                                string cashiername;
                                cashiername = Form1.recby;

                                Paragraph sign = new Paragraph("Signed By:" + cashiername, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14));


                                Document document = new Document(PageSize.A4, 8f, 16f, 16f, 8f);
                                PdfWriter.GetInstance(document, fileStream);
                                document.Open();
                                document.Add(heading);
                                document.Add(subheading);
                                document.Add(pTable1);
                                document.Add(new Paragraph("\n\n")); // Add some space between the tables
                                //document.Add(pTable2);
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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}
