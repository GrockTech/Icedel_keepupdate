namespace Icedel
{
    partial class AccountReview
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountReview));
            customerDataGrid = new DataGridView();
            label1 = new Label();
            txtSearch = new TextBox();
            button1 = new Button();
            panel1 = new Panel();
            pictureBox3 = new PictureBox();
            label6 = new Label();
            label12 = new Label();
            label2 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtbl = new TextBox();
            txtaccno = new TextBox();
            txtType = new TextBox();
            txtTown = new TextBox();
            txtFirst = new TextBox();
            txtLast = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            label13 = new Label();
            label11 = new Label();
            label10 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)customerDataGrid).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // customerDataGrid
            // 
            customerDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            customerDataGrid.Location = new Point(17, 102);
            customerDataGrid.Name = "customerDataGrid";
            customerDataGrid.Size = new Size(954, 306);
            customerDataGrid.TabIndex = 0;
            customerDataGrid.CellClick += customerDataGrid_CellClick;
            customerDataGrid.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(17, 7);
            label1.Name = "label1";
            label1.Size = new Size(163, 30);
            label1.TabIndex = 1;
            label1.Text = "Customers List";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(21, 57);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(449, 34);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(64, 0, 64);
            button1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(510, 53);
            button1.Name = "button1";
            button1.Size = new Size(119, 34);
            button1.TabIndex = 3;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtbl);
            panel1.Controls.Add(txtaccno);
            panel1.Controls.Add(txtType);
            panel1.Controls.Add(txtTown);
            panel1.Controls.Add(txtFirst);
            panel1.Controls.Add(txtLast);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(8, 430);
            panel1.Name = "panel1";
            panel1.Size = new Size(629, 146);
            panel1.TabIndex = 4;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(586, 118);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(28, 24);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(324, 28);
            label6.Name = "label6";
            label6.Size = new Size(111, 17);
            label6.TabIndex = 0;
            label6.Text = "Account Balance:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Historic", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Blue;
            label12.Location = new Point(451, 125);
            label12.Name = "label12";
            label12.Size = new Size(129, 13);
            label12.TabIndex = 0;
            label12.Text = "Register Fix Deposit";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(148, 17);
            label2.TabIndex = 0;
            label2.Text = "User Account Details";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(324, 62);
            label5.Name = "label5";
            label5.Size = new Size(116, 17);
            label5.TabIndex = 0;
            label5.Text = "Account Number:";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(324, 96);
            label4.Name = "label4";
            label4.Size = new Size(93, 17);
            label4.TabIndex = 0;
            label4.Text = "Account Type:";
            // 
            // txtbl
            // 
            txtbl.ForeColor = Color.FromArgb(0, 192, 0);
            txtbl.Location = new Point(446, 23);
            txtbl.Name = "txtbl";
            txtbl.Size = new Size(170, 23);
            txtbl.TabIndex = 2;
            // 
            // txtaccno
            // 
            txtaccno.Location = new Point(444, 56);
            txtaccno.Name = "txtaccno";
            txtaccno.Size = new Size(170, 23);
            txtaccno.TabIndex = 2;
            // 
            // txtType
            // 
            txtType.Location = new Point(444, 90);
            txtType.Name = "txtType";
            txtType.Size = new Size(170, 23);
            txtType.TabIndex = 2;
            // 
            // txtTown
            // 
            txtTown.Location = new Point(133, 105);
            txtTown.Name = "txtTown";
            txtTown.Size = new Size(170, 23);
            txtTown.TabIndex = 2;
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(133, 62);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(170, 23);
            txtFirst.TabIndex = 2;
            // 
            // txtLast
            // 
            txtLast.Location = new Point(133, 28);
            txtLast.Name = "txtLast";
            txtLast.Size = new Size(170, 23);
            txtLast.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(16, 111);
            label8.Name = "label8";
            label8.Size = new Size(71, 17);
            label8.TabIndex = 0;
            label8.Text = "Town/City:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(16, 63);
            label7.Name = "label7";
            label7.Size = new Size(71, 17);
            label7.TabIndex = 0;
            label7.Text = "Firstname:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(16, 29);
            label3.Name = "label3";
            label3.Size = new Size(65, 17);
            label3.TabIndex = 0;
            label3.Text = "Surname:";
            // 
            // panel2
            // 
            panel2.Controls.Add(comboBox2);
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(button1);
            panel2.Location = new Point(8, 9);
            panel2.Name = "panel2";
            panel2.Size = new Size(996, 412);
            panel2.TabIndex = 5;
            panel2.Paint += panel2_Paint;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(821, 62);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 9;
            comboBox2.Text = "Balance Levels";
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Susu", "Savings", "Fixed ", "Current " });
            comboBox1.Location = new Point(650, 61);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 8;
            comboBox1.Text = "Acc Type";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.ForeColor = Color.FromArgb(192, 0, 0);
            label13.Location = new Point(821, 40);
            label13.Name = "label13";
            label13.Size = new Size(115, 15);
            label13.TabIndex = 7;
            label13.Text = "Filter by AC Balance:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.FromArgb(192, 0, 0);
            label11.Location = new Point(652, 40);
            label11.Name = "label11";
            label11.Size = new Size(98, 15);
            label11.TabIndex = 7;
            label11.Text = "Filter by AC Type:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.FromArgb(192, 0, 0);
            label10.Location = new Point(12, 33);
            label10.Name = "label10";
            label10.Size = new Size(140, 15);
            label10.TabIndex = 7;
            label10.Text = "Search by Holder's Name";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(468, 53);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Location = new Point(660, 444);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(119, 114);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(684, 561);
            label9.Name = "label9";
            label9.Size = new Size(61, 17);
            label9.TabIndex = 0;
            label9.Text = "Passport";
            label9.Click += label5_Click;
            // 
            // AccountReview
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1045, 621);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Controls.Add(label9);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Controls.Add(customerDataGrid);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AccountReview";
            StartPosition = FormStartPosition.Manual;
            Text = "AccountReview";
            Load += AccountReview_Load;
            ((System.ComponentModel.ISupportInitialize)customerDataGrid).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView customerDataGrid;
        private Label label1;
        private TextBox txtSearch;
        private Button button1;
        private Panel panel1;
        private Label label2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Panel panel2;
        private TextBox txtbl;
        private TextBox txtaccno;
        private TextBox txtType;
        private TextBox txtFirst;
        private TextBox txtLast;
        private Label label7;
        private TextBox txtTown;
        private Label label8;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label9;
        private Label label10;
        private ComboBox comboBox1;
        private Label label11;
        private Label label12;
        private PictureBox pictureBox3;
        private ComboBox comboBox2;
        private Label label13;
    }
}