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
    public partial class DepositList : Form
    {
        public DepositList()
        {
            InitializeComponent();
            fetchList();
            this.ShowInTaskbar = false;
        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void fetchList()
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM fixdeposit";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                //var Datatable = new DataTable();
                var ds = new DataSet();
                adapter.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DepositList_Load(object sender, EventArgs e)
        {

        }
    }
}
