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
    public partial class Transaction : Form
    {
        private Panel menuPanel;
        public Transaction(Form parent, Panel leftPanel)
        {
            InitializeComponent();
            LoadTransaction();
            this.ShowInTaskbar = false;

            menuPanel = leftPanel;
            // Set manual positioning
            this.StartPosition = FormStartPosition.Manual;

            // Get exact screen location of the left panel
            Point panelLocation = menuPanel.PointToScreen(Point.Empty);
            int extraMargin = 50;
            // Position AccountReview exactly to the right of the panel
            this.Left = panelLocation.X + menuPanel.Width + extraMargin;
            this.Top = panelLocation.Y;

            // Optional: match parent height
            this.Height = menuPanel.Height;
        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");
        private void button1_Click(object sender, EventArgs e)
        {
             string value = txtSearch.Text;
            string query = "select * from transactions where accid = @value";

            con.Open();

            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@value", value);

            //    MySqlDataReader rd = cmd.ExecuteReader();

            //reading each an every row with while loop


            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            var ds = new DataSet();
            da.Fill(ds);
            // we fill data grid with the acutal data in db
            tsGrid.DataSource = ds.Tables[0];


            try
            {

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
        private void sortby()
        {
            string datesort = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            con.Open();

            string querry = "select * from transactions WHERE date =@DD";

            MySqlCommand cmd = new MySqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@DD", datesort);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            var ds = new DataSet();
            da.Fill(ds);
            tsGrid.DataSource = ds.Tables[0];



            con.Close();

        }
        private void LoadTransaction()
        {
            try
            {
                con.Open();
                string querry = "select * from transactions";
                MySqlCommand cmd = new MySqlCommand(querry, con);
                // MySqlDataReader dr = cmd.ExecuteReader();
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                var ds = new DataSet();
                da.Fill(ds);
                tsGrid.DataSource = ds.Tables[0];

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally { con.Close(); }
        }
        private void Transaction_Load(object sender, EventArgs e)
        {
            tsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            LoadTransaction();

        }

        private void tsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            sortby();
        }
    }
}
