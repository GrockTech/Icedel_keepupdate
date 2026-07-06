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
    public partial class ActoAc : Form
    {
        public ActoAc()
        {
            InitializeComponent();
        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");

        private void btnTransfer_Click(object sender, EventArgs e)
        {

            string fromacc, toacc, date;
            double bal;

            fromacc = txtFrom.Text;
            toacc = txtTo.Text;
            date = txtDate.Text;
            bal = double.Parse(txtAmount.Text);
            

            con.Open();
            MySqlCommand cmd = new MySqlCommand();
            MySqlTransaction transaction;
            transaction = con.BeginTransaction();
            cmd.Connection = con;
            cmd.Transaction = transaction;
            try
            {
                // we are inserting data from form to transaction table 
                cmd.CommandText = "insert into transfer(f_acc,t_acc,date,amount) values('" + fromacc + "', '" + toacc + "', '" + date + "', '" + bal + "') ";
                cmd.ExecuteNonQuery();

                // this is where we substract bal from the account no to which transfer is made from   
                cmd.CommandText = "update account set balance = balance - '" + bal + "' where accid = '" + fromacc + "' ";
                cmd.ExecuteNonQuery();

                // here we add the transfer amount to the receipt account number 
                cmd.CommandText = "update account set balance = balance + '" + bal + "' where accid = '" + toacc + "' ";
                cmd.ExecuteNonQuery();

                transaction.Commit();
                MessageBox.Show("Cash Transfer successful");

                txtFrom.Clear();
                txtTo.ResetText();
                txtAmount.Clear();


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

        private void btnCancel_Click(object sender, EventArgs e)
        {
          
            AdminLogin adm = new AdminLogin();
            adm.Show();
            this.Close();
           


        }
    }
}
