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
using MySql.Data.MySqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.ApplicationServices;
using System.Management;

namespace Icedel
{
    public partial class Menu : Form
    {
        private Form parentForm;
        private Panel menuPanel;
        public Menu()
        {
            InitializeComponent();
            ShowUsername();
            this.ShowInTaskbar = true;
            
            
        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");
        private void button1_Click(object sender, EventArgs e)
        {
            AccountRegistration ACReg = new AccountRegistration();

            ACReg.Show();
            //this.Hide();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            button1.PerformClick();
            // this.Close();


        }

        private void ShowUsername()
        {
            // Access the username using the static property
            // Replace YourStaticClass with the actual class name where recby is defined
            string msg = "You are welcome ";
            usernamel.Text = Form1.recby + ",You are welcome";
            // Assuming you have a label named lblUsername
            //  usernamel.Text = "Welcome, " + username + "!";
        }
        private void Menu_Load(object sender, EventArgs e)
        {

            InitializeComponent();
            this.IsMdiContainer = true; // Make this form an MDI container
                                        // this.Load += new System.EventHandler(this.ParentForm_Load);

            OpenChildForm(new Menu());
        }
        private void OpenChildForm(Form childForm)
        {
            childForm.MdiParent = this; // Set the parent form
            childForm.StartPosition = FormStartPosition.Manual;

            // Adjust the location of the child form to the right of the navbar
            int offset = 210; // Adjust this value based on the width of your navbar
            childForm.Location = new Point(panel2.Width + offset, 0); // Adjust the X-coordinate as needed

            childForm.Dock = DockStyle.None;
        }// Do not dock the child form, allow manual positioning
    
        private void button2_Click(object sender, EventArgs e)
        {
            //AccountReview ar = new AccountReview(this, panelLeft);
            //ar.Show();
            //AccountReview acr = new AccountReview();
            //acr.Show();
            AccountReview ar = new AccountReview(this, panelLeft); // pass Menu and left panel
            ar.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Withdraw withdraw = new Withdraw();
            withdraw.Show();
            // this.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            deposit dp = new deposit();
            dp.Show();
            //this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoanApplication ln = new LoanApplication();
            ln.Show();
            //this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {

            CashierStatement cashierrecords = new CashierStatement();
            cashierrecords.Show();
            // cashierrecords.TopMost = true;  
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form1 fm = new Form1();
            fm.Show();
            this.Hide();

        }

        private void button9_Click(object sender, EventArgs e)
        {
            Transaction ts = new Transaction(this, panelLeft);
            ts.Show();
        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void usernamel_Click(object sender, EventArgs e)
        {

        }


        private async void pictureBox11_Click(object sender, EventArgs e)
        {
            //backMesage bm = new backMesage();
            // bm.Show();
            try
            {
                string batchFilePath = @"C:\updatedatabase.bat";

                // Check if the batch file exists
                if (!File.Exists(batchFilePath))
                {
                    MessageBox.Show("Backup file not found!");
                    return;
                }

                // Start the process using the batch file
                await Task.Run(() =>
                {
                    ProcessStartInfo processInfo = new ProcessStartInfo("cmd.exe", "/c " + batchFilePath)
                    {
                        CreateNoWindow = true, // Hide the command window
                        UseShellExecute = false
                    };

                    using (Process process = Process.Start(processInfo))
                    {
                        process.WaitForExit(); // Wait for the process to complete
                    }
                    MessageBox.Show("Successful");
                });

                // Inform the user that the backup is complete
                Invoke((MethodInvoker)delegate
                {
                    MessageBox.Show("Backup completed successfully!");
                });

            }
            catch (Exception ex)
            {
                // Inform the user in case something goes wrong
                Invoke((MethodInvoker)delegate
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                });
            }




        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            DepositList dp = new DepositList();
            dp.Show();
            // dp.TopMost = true;
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            cashdisbursement ch = new cashdisbursement();
            ch.Show();

        }

        private void button8_Click(object sender, EventArgs e)
        {
            BalanceReview BR = new BalanceReview();
            BR.Show();
        }

        private void loginl_Click(object sender, EventArgs e)
        {

        }
    }
}
