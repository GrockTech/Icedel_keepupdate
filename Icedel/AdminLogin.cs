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
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
        }

        private void LoginTbn_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Customers_Click(object sender, EventArgs e)
        {
            customerOperations csop = new customerOperations();
            csop.Show();
            this.Hide();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            RegisterWorkers rw = new RegisterWorkers();
            rw.Show();
            rw.TopMost = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ActoAc actoAc = new ActoAc();
            actoAc.Show();
            actoAc.TopMost = true;
        }

        private void statement_Click(object sender, EventArgs e)
        {
            statement st = new statement();
            st.Show();

        }

        private void loan_Click(object sender, EventArgs e)
        {
            PayLoan py = new PayLoan();
            py.Show();
        }

        private void AdminLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
