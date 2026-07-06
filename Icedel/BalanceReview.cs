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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Icedel
{
    public partial class BalanceReview : Form
    {
        private string totalcust;
        private string totalamount;
        public BalanceReview()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
       
        private void LoadData(string filterRange)
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;"))
            {
                string query = "SELECT tblcustomer.lastname, tblcustomer.firstname, account.balance, account.accid FROM tblcustomer JOIN account ON tblcustomer.custid = account.cusid";

                if (filterRange != "All")
                {
                    var ranges = filterRange.Split('-');

                    if (ranges.Length == 2 && double.TryParse(ranges[0], out double minAmount) && double.TryParse(ranges[1], out double maxAmount))
                    {
                        query += " WHERE account.balance BETWEEN @MinAmount AND @MaxAmount";
                    }
                    else
                    {
                        MessageBox.Show("Invalid range format. Please use 'min-max'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    if (filterRange != "All")
                    {
                        var ranges = filterRange.Split('-');
                        command.Parameters.AddWithValue("@MinAmount", double.Parse(ranges[0]));
                        command.Parameters.AddWithValue("@MaxAmount", double.Parse(ranges[1]));
                    }

                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;

                    // Calculate total count and sum of balances
                    int totalCustomers = dataTable.Rows.Count;
                    double sumBalances = dataTable.AsEnumerable().Sum(row => row.Field<double>("balance"));

                    label4.Text = totalCustomers.ToString();
                    label5.Text = sumBalances.ToString("N2");

                    totalcust = totalCustomers.ToString();
                    totalamount = sumBalances.ToString();
                }
            }
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedAmount = comboBox1.SelectedItem.ToString();
            LoadData(selectedAmount);

        }

        private void BalanceReview_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(new object[] { "All", "0-100", "101- 499", "500-1000", "1100 - 2999", "3000 - 5000", "5100 - 10000" });
            comboBox1.SelectedIndex = 0; // Load initial data LoadData("All");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "PDF (*.pdf)|*.pdf";
                save.FileName = "BalanceReviewlist.pdf";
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
                                Paragraph heading = new Paragraph("BALANCE REVIEW LIST\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16));
                                Paragraph subheading = new Paragraph("ICEDEL COPERATIVE CREDIT UNION\n\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14));
                                string cashiername;
                               // string trackamount = totalamount.ToString();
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
                                // document.Add(new Paragraph("\n"));
                                document.Add(new Paragraph("Sum of Balances: " + totalamount.ToString()));
                                document.Add(new Paragraph("Total Customers: " + totalcust.ToString()));
                                // document.Add(totalcust);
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
    }
    }


