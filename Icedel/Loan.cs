using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Icedel
{
    public partial class Loan : Form
    {
        public Loan()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");
        private void txtSubmit_Click(object sender, EventArgs e)
        {
            string fullname, accno, date, phone, houseno, purpose, status;
            double loanamount;
            int duration;

            fullname = txtFullname.Text;
            accno = txtAcc.Text;
            date = txtbirth.Text;
            phone = txtphone.Text;
            houseno = txthouse.Text;
            purpose = txtPurpose.Text;
            status = txtStatus.Text;
            loanamount = double.Parse(txtreqAmnt.Text);
            duration = Int32.Parse(txtDuration.Text);


            if (fullname == "" | accno == "" | date == "" | phone == "" | houseno == "" | status == "")
            {
                MessageBox.Show("all fields are required");
            }
            else
            {

                con.Open();
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = con;

                try
                {
                    cmd.CommandText = " insert into loanform (fullname,accno,date,phone,houseno,loanamount,duration,purpose,status values('" + fullname + "','" + accno + "', '" + date + "', '" + phone + "', '" + houseno + "', '" + purpose + "', '" + status + "', '" + loanamount + "', '" + duration + "')";

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
                finally
                {
                    con.Close();
                }




            }




        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
