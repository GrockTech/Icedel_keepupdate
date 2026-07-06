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

namespace Icedel
{
    public partial class viewLoanStatements : Form
    {
        private string account;
        public viewLoanStatements(string account)
        {
            this.account = account;
            InitializeComponent();
            LoadSt();
            this.ShowInTaskbar = false;
        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");
        private void viewLoanStatements_Load(object sender, EventArgs e)
        {

        }
        private void LoadSt()
        {
            int track = Convert.ToInt32(account);
            try
            {
                string GetLoan = "SELECT * FROM payment_loan WHERE accno = @accno";
                MySqlCommand cmd = new MySqlCommand(GetLoan, con);
                cmd.Parameters.AddWithValue("@accno", track);
                con.Open();

                MySqlDataAdapter read = new MySqlDataAdapter(cmd);
                var ds = new DataSet();
                read.Fill(ds);
                dataGridView2.DataSource = ds.Tables[0];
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

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
