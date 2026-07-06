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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Icedel
{
    public partial class AccountReview : Form
    {
        private Form parentForm;
        private Panel menuPanel;
        public AccountReview(Form parent, Panel leftPanel)
        {

            InitializeComponent();
            DisplayCustomers();
            this.ShowInTaskbar = false;
            //parentForm = parent;
            //menuPanel = leftPanel;

          //  int extraMargin = 40;
            parentForm = parent;
            menuPanel = leftPanel;

            // Set manual positioning
            //this.StartPosition = FormStartPosition.Manual + extraMargin;

            //// Get exact screen location of the left panel
            //Point panelLocation = menuPanel.PointToScreen(Point.Empty);

            //// Position AccountReview exactly to the right of the panel
            //this.Left = panelLocation.X + menuPanel.Width;
            //this.Top = panelLocation.Y;

            //// Optional: match parent height
            //this.Height = menuPanel.Height; // or parentForm.Height

            int extraMargin = 40;

            // Get exact screen location of the left panel
            Point panelLocation = menuPanel.PointToScreen(Point.Empty);

            // Position AccountReview exactly to the right of the panel + extra margin
            this.Left = panelLocation.X + menuPanel.Width + extraMargin;
            this.Top = panelLocation.Y;

            // Optional: match parent height
            this.Height = menuPanel.Height;
            customerDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            customerDataGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            customerDataGrid.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
        }
        MySqlConnection con = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;");
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void DisplayCustomers()
        {
            //con.Open();
            string Query = "select custid,lastname,firstname,street,city,email,phone,region from tblcustomer";
            MySqlCommand cmd = new MySqlCommand(Query, con);


            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            var ds = new DataSet();
            da.Fill(ds);
            // we fill data grid with the acutal data in db
            customerDataGrid.DataSource = ds.Tables[0];
        }

        
        private Image GetCustomerPhoto(int customerId)
        {
            Image customerImage = null;
            string query = "SELECT photo FROM tblcustomer WHERE custid = @custid";

            using (MySqlConnection conn = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense"))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@custid", customerId);

                        // Execute the query and get the photo as a byte array
                        object result = cmd.ExecuteScalar();  // Returns the first column of the first row

                        if (result != null && result != DBNull.Value)
                        {
                            byte[] photoData = (byte[])result;

                            if (photoData.Length > 0) // Ensure there's data
                            {
                                using (MemoryStream ms = new MemoryStream(photoData))
                                {
                                    customerImage = Image.FromStream(ms);
                                }
                            }
                            else
                            {
                                MessageBox.Show("No image data found for customer ID: " + customerId);
                            }
                        }
                        else
                        {
                            MessageBox.Show("No result found for customer ID: " + customerId);
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("General error: " + ex.ToString());
                }
            }

            return customerImage;
        }

        private void AccountRe()

        {
            //  string query = " select t1.bn";

        }

        private void AccountReview_Load(object sender, EventArgs e)
        {
            comboBox2.Items.AddRange(new object[] { "All", "0-100", "101- 499", "500-1000", "1100 - 2999", "3000 - 5000", "5100 - 10000" }); 
            comboBox2.SelectedIndex = 0; // Load initial data LoadData("All");

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            customerDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void customerDataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (customerDataGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
                // filling text boxes 
                customerDataGrid.CurrentRow.Selected = true;
                txtLast.Text = customerDataGrid.Rows[e.RowIndex].Cells["lastname"].FormattedValue.ToString();
                txtFirst.Text = customerDataGrid.Rows[e.RowIndex].Cells["firstname"].FormattedValue.ToString();
                txtTown.Text = customerDataGrid.Rows[e.RowIndex].Cells["city"].FormattedValue.ToString();


                int custID = Convert.ToInt32(customerDataGrid.Rows[e.RowIndex].Cells["custid"].FormattedValue.ToString());


                string query = "SELECT accid, acctype, balance FROM account WHERE cusid = @custID";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@custID", custID);

                    // Open the connection only if it's closed
                    if (con.State != ConnectionState.Open)
                    {
                        con.Open();
                    }

                    using (MySqlDataReader dataReader = cmd.ExecuteReader())
                    {
                        while (dataReader.Read())
                        {
                            txtaccno.Text = dataReader["accid"].ToString();
                            txtType.Text = dataReader["acctype"].ToString();
                            txtbl.Text = dataReader["balance"].ToString();
                        }
                    }

                    Image clientphoto = GetCustomerPhoto(custID);
                    if (clientphoto != null)
                    {
                        pictureBox2.Image = clientphoto;
                    }
                }


                // The connection will be closed automatically if it was opened in a using statement.

            }

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {


            string searchTerm = txtSearch.Text.Trim();
            SearchProducts(searchTerm);


        }
        private void SearchProducts(string searchTerm)
        {
            try
            {

                string Query = "SELECT * FROM tblcustomer WHERE lastname LIKE @SearchTerm OR firstname LIKE @SearchTerm";
                //    SqlDataAdapter adapter = new SqlDataAdapter(Query, Con);
                MySqlCommand cmd = new MySqlCommand(Query, con);
                // con.Open();
                cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                DataTable dt = new DataTable();
                // adapter.Fill(dt);



                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                var ds = new DataSet();
                da.Fill(ds);
                // we fill data grid with the acutal data in db
                customerDataGrid.DataSource = ds.Tables[0];

                //.DataSource = dt;
                // ProductsDVG.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DisplayCustomers();
            txtSearch.Text = "";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string Actype = comboBox1.SelectedItem.ToString();
            // con.Open();
            string query = "SELECT tblcustomer.*, account.acctype " +
               "FROM tblcustomer " +
               "JOIN account ON tblcustomer.custid = account.cusid " +
               "WHERE account.acctype = @acctype";

            //string querry = "SELECT * FROM tblcustomers WHERE @acctype = acctype ";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@acctype", Actype);
            // DataTable dt = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            // var dt = new DataTable();
            // MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            var ds = new DataSet();
            adapter.Fill(ds);

            // Fill the DataGridView with the data from the DataSet
            customerDataGrid.DataSource = ds.Tables[0];



        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            string acbal = txtbl.Text;
            string lastname = txtLast.Text;
            string firstname = txtFirst.Text;
            string Acno = txtaccno.Text;



            FixDep fx = new FixDep(lastname, firstname, Acno, acbal);
            fx.Show();
            fx.TopMost = true;

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedAmount = comboBox2.SelectedItem.ToString();
            LoadData(selectedAmount);

        }
        private void LoadData(string filterRange)
        {
          
            using (MySqlConnection connection = new MySqlConnection("server=localhost; database=bankdb; username=gidcode; password=techsense;"))
            {
                string query = "SELECT tblcustomer.*, account.balance FROM tblcustomer JOIN account ON tblcustomer.custid = account.cusid";

                if (filterRange != "All")
                {
                    var ranges = filterRange.Split('-');

                    if (ranges.Length == 2 && double.TryParse(ranges[0], out double minAmount) && double.TryParse(ranges[1], out double maxAmount))
                    {
                        query += " WHERE account.balance BETWEEN @MinAmount AND @MaxAmount";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@MinAmount", minAmount);
                            command.Parameters.AddWithValue("@MaxAmount", maxAmount);

                            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            customerDataGrid.DataSource = dataTable;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid range format. Please use 'min-max'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        customerDataGrid.DataSource = dataTable;
                    }
                }
            }

        
    }

    }
}
