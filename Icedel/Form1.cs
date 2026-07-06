using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using MySql.Data.MySqlClient;

namespace Icedel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int count;

        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");
       
        // code to show username in dashboard
        public static string username;

        public static string recby
        {
            get { return username; }
            set { username = value; }
            

        }
        private  async  void  button1_Click(object sender, EventArgs e)
        {
            count = count + 1;

            if (count > 3)
            {
                MessageBox.Show("System has been blcoked");
                Application.Exit();
            }
            string username, password;

            username = txtUsername.Text;
            password = txtPass.Text;

            if (password == "" && username == "")
            {
                // label5.Text = "Enter your login credentials";
                MessageBox.Show("Enter your login credentials");
            }
            else if (username.Length >= 10 || password.Length >= 10)
            {
                // label5.Text = "only ten characters allowed";
                MessageBox.Show("only ten characters allowed");
            }
            else
            {
                try {
                    //am going to connect this to a db employee ;'
                    
                    //  string querry = "select from admin WHERE username = @username AND password = @password";
                    string login = ("SELECT * FROM admin WHERE username =  '" + txtUsername.Text + "' and password = '" + txtPass.Text + "' ");
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand(login, con);
                    MySqlDataReader dr = cmd.ExecuteReader();
                   
                   // this.Close();



                    if (dr.Read() == true) {


                        recby = txtUsername.Text;
                        this.DialogResult = DialogResult.OK;

                        progress pg = new progress();
                        pg.Show();
                        this.Hide();

                        // Simulate some work being done
                       await Task.Delay(2000); // Adjust the delay as needed

                        // Show the menu form after the progress form completes its task


                        Menu menu = new Menu();
                        menu.Show();
                        
                      //  pg.Close();
                      this.Hide();






                    }
                    else
                    {
                        // label5.Text = "Invalid username or password";
                        MessageBox.Show("Invalid username or password");
                        txtUsername.Clear();
                        txtPass.Clear();
                        txtUsername.Focus();

                    }


                } catch(Exception ex) 
                {
                    MessageBox.Show(ex.ToString());


                    //MessageBox(ex.ToString());
                }finally { con.Close(); }
                
                

            }





        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //  label5.Text = "";
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
        private void label1_Click(object sender, EventArgs e)
        {
            string password = txtPass.Text;
            string username = txtUsername.Text;

            if (password == "" && username == "")
            {
                MessageBox.Show("Enter your Credentials");
            }
            if (username == "director" && password == "123456")
            {
                AdminLogin ad = new AdminLogin();
                ad.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Credentials");
            }

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void visible_CheckedChanged(object sender, EventArgs e)
        {
            if (visible.Checked)
            {
                txtPass.PasswordChar = '\0';
            }
            else
            {
                txtPass.PasswordChar = '*';
            }
        }
    }
}
