using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Icedel
{
    public partial class PayLoan : Form
    {
        public PayLoan()
        {
            InitializeComponent();
            DisplayLoans();
            this.ShowInTaskbar = false;
        }

        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");
        private void PayLoan_Load(object sender, EventArgs e)
        {

        }


        private void DisplayLoans()
        {
            string querry = "SELECT * FROM loan_info li JOIN loantbl lt ON li.accno = lt.cid WHERE li.accno = lt.cid;";

            MySqlCommand cmd = new MySqlCommand(querry, con);


            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            var ds = new DataSet();
            da.Fill(ds);
            // we fill data grid with the acutal data in db
            dataGridView1.DataSource = ds.Tables[0];

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
                // filling text boxes 
                dataGridView1.CurrentRow.Selected = true;
                txtAC.Text = dataGridView1.Rows[e.RowIndex].Cells["accno"].FormattedValue.ToString();
                txtLoanAmt.Text = dataGridView1.Rows[e.RowIndex].Cells["payamount"].FormattedValue.ToString();
                txtEnddate.Text = dataGridView1.Rows[e.RowIndex].Cells["end_date"].FormattedValue.ToString();
                txtduration.Text = dataGridView1.Rows[e.RowIndex].Cells["duration"].FormattedValue.ToString();


                LoadLoanAmount();

            }





        }
        private void LoadLoanAmount()
        {
            try
            {
                con.Open();
                string query = "SELECT payamount FROM loan_info WHERE accno = @accno";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@accno", txtAC.Text);
                var result = cmd.ExecuteScalar();
                if (result != null)
                {
                    txtLoanAmt.Text = result.ToString();
                    // txtOutstand.Text = result.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();

            // Get the values from the text boxes
            decimal amttobepaid = Convert.ToDecimal(txtLoanAmt.Text);
            decimal paymentAmount = Convert.ToDecimal(txtPay.Text); // Assuming you have a text box for payment amount
            decimal newLoanAmount = amttobepaid - paymentAmount;
            string paymentdate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            try
            {

                // Update the loan amount in the database
                string updateQuery = "UPDATE loan_info SET payamount = @newLoanAmount WHERE accno = @accno";
                MySqlCommand updateCmd = new MySqlCommand(updateQuery, con);
                updateCmd.Parameters.AddWithValue("@newLoanAmount", newLoanAmount);
                updateCmd.Parameters.AddWithValue("@accno", txtAC.Text);
                updateCmd.ExecuteNonQuery();
                MessageBox.Show("Payment made successfuly");



                // Insert the payment details into the payments table
                string insertQuery = "INSERT INTO payment_loan (accno, payment_amount,loan_balance, payment_date) VALUES (@accno, @paymentAmount, @loanBalance,  @paymentDate)";
                MySqlCommand insertCmd = new MySqlCommand(insertQuery, con);
                insertCmd.Parameters.AddWithValue("@accno", txtAC.Text);
                insertCmd.Parameters.AddWithValue("@paymentAmount", paymentAmount);
                insertCmd.Parameters.AddWithValue("@loanBalance", newLoanAmount);
                insertCmd.Parameters.AddWithValue("@paymentDate", paymentdate);
                insertCmd.ExecuteNonQuery();



                // Check if the loan is paid off
                if (newLoanAmount <= 0)
                {
                    string updateStatusQuery = "UPDATE loan_info SET status = 'Paid Off' WHERE accno = @accno";
                    MySqlCommand updateStatusCmd = new MySqlCommand(updateStatusQuery, con);
                    updateStatusCmd.Parameters.AddWithValue("@accno", txtAC.Text);
                    updateStatusCmd.ExecuteNonQuery();
                    MessageBox.Show("Loan is fully paid off!");
                }
                else
                {
                    MessageBox.Show("Payment made successfully!");
                }
                txtOutstand.Text = newLoanAmount.ToString();

                DisplayLoans();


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

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string account = txtAC.Text;
            // ViewLoan.DataSource = ds.Tables[0]; 
            viewLoanStatements vs = new viewLoanStatements(account);
            vs.Show();
            this.Hide();


        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
