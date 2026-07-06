namespace Icedel
{
    partial class AccountRegistration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountRegistration));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            txtState = new ComboBox();
            txtCity = new ComboBox();
            txtDate = new DateTimePicker();
            txtmail = new TextBox();
            txtPhone = new TextBox();
            txtStreet = new TextBox();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            cusIDLabel = new Label();
            label13 = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            btnBrowse = new Button();
            uploadclient = new PictureBox();
            AcType = new ComboBox();
            txtDesc = new TextBox();
            txtAcNo = new TextBox();
            txtBal = new TextBox();
            label15 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            panel1 = new Panel();
            button4 = new Button();
            button3 = new Button();
            button1 = new Button();
            label14 = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)uploadclient).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(15, 90);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(561, 429);
            tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(txtState);
            tabPage1.Controls.Add(txtCity);
            tabPage1.Controls.Add(txtDate);
            tabPage1.Controls.Add(txtmail);
            tabPage1.Controls.Add(txtPhone);
            tabPage1.Controls.Add(txtStreet);
            tabPage1.Controls.Add(txtFirstname);
            tabPage1.Controls.Add(txtLastname);
            tabPage1.Controls.Add(label8);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(cusIDLabel);
            tabPage1.Controls.Add(label13);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(553, 401);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // txtState
            // 
            txtState.FormattingEnabled = true;
            txtState.Items.AddRange(new object[] { "Bono East" });
            txtState.Location = new Point(172, 339);
            txtState.Name = "txtState";
            txtState.Size = new Size(287, 23);
            txtState.TabIndex = 3;
            // 
            // txtCity
            // 
            txtCity.FormattingEnabled = true;
            txtCity.Items.AddRange(new object[] { "Jema", "Jema Nkwanta", "Krabonso", "Anyima", "Chirehin", "Amoma", "Ampoma", "Paninamisa ", "Krutakyi", "Pamdu ", "Kokuma", "Ntankro", "Pramposo", "" });
            txtCity.Location = new Point(172, 176);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(287, 23);
            txtCity.TabIndex = 3;
            // 
            // txtDate
            // 
            txtDate.Location = new Point(172, 296);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(287, 23);
            txtDate.TabIndex = 2;
            // 
            // txtmail
            // 
            txtmail.Location = new Point(172, 217);
            txtmail.Name = "txtmail";
            txtmail.Size = new Size(287, 23);
            txtmail.TabIndex = 1;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(172, 256);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(287, 23);
            txtPhone.TabIndex = 1;
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(173, 133);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(287, 23);
            txtStreet.TabIndex = 1;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(173, 97);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(287, 23);
            txtFirstname.TabIndex = 1;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(172, 59);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(287, 23);
            txtLastname.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(21, 299);
            label8.Name = "label8";
            label8.Size = new Size(41, 20);
            label8.TabIndex = 0;
            label8.Text = "Date";
            label8.Click += label4_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(21, 339);
            label7.Name = "label7";
            label7.Size = new Size(57, 20);
            label7.TabIndex = 0;
            label7.Text = "Region";
            label7.Click += label4_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(21, 220);
            label6.Name = "label6";
            label6.Size = new Size(46, 20);
            label6.TabIndex = 0;
            label6.Text = "Email";
            label6.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 260);
            label5.Name = "label5";
            label5.Size = new Size(53, 20);
            label5.TabIndex = 0;
            label5.Text = "Phone";
            label5.Click += label4_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 176);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 0;
            label4.Text = "City/Town";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 135);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 0;
            label3.Text = "House No.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(22, 101);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 0;
            label2.Text = "Firstname";
            // 
            // cusIDLabel
            // 
            cusIDLabel.AutoSize = true;
            cusIDLabel.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cusIDLabel.ForeColor = Color.FromArgb(192, 0, 0);
            cusIDLabel.Location = new Point(171, 21);
            cusIDLabel.Name = "cusIDLabel";
            cusIDLabel.Size = new Size(93, 20);
            cusIDLabel.TabIndex = 0;
            cusIDLabel.Text = "Customer ID";
            cusIDLabel.Click += label1_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(25, 18);
            label13.Name = "label13";
            label13.Size = new Size(93, 20);
            label13.TabIndex = 0;
            label13.Text = "Customer ID";
            label13.Click += label1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 58);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 0;
            label1.Text = "Lastname";
            label1.Click += label1_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnBrowse);
            tabPage2.Controls.Add(uploadclient);
            tabPage2.Controls.Add(AcType);
            tabPage2.Controls.Add(txtDesc);
            tabPage2.Controls.Add(txtAcNo);
            tabPage2.Controls.Add(txtBal);
            tabPage2.Controls.Add(label15);
            tabPage2.Controls.Add(label12);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(label9);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(553, 401);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = Color.FromArgb(0, 0, 192);
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBrowse.ForeColor = Color.White;
            btnBrowse.Location = new Point(286, 304);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(91, 33);
            btnBrowse.TabIndex = 6;
            btnBrowse.Text = "browse";
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // uploadclient
            // 
            uploadclient.BorderStyle = BorderStyle.Fixed3D;
            uploadclient.Image = (Image)resources.GetObject("uploadclient.Image");
            uploadclient.Location = new Point(159, 265);
            uploadclient.Name = "uploadclient";
            uploadclient.Size = new Size(118, 114);
            uploadclient.SizeMode = PictureBoxSizeMode.Zoom;
            uploadclient.TabIndex = 5;
            uploadclient.TabStop = false;
            // 
            // AcType
            // 
            AcType.FormattingEnabled = true;
            AcType.Items.AddRange(new object[] { "Current", "Susu", "Savings", "Loan Account ", "Fix Deposit" });
            AcType.Location = new Point(162, 82);
            AcType.Name = "AcType";
            AcType.Size = new Size(212, 23);
            AcType.TabIndex = 3;
            // 
            // txtDesc
            // 
            txtDesc.Location = new Point(159, 137);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(215, 62);
            txtDesc.TabIndex = 2;
            // 
            // txtAcNo
            // 
            txtAcNo.Location = new Point(162, 26);
            txtAcNo.Name = "txtAcNo";
            txtAcNo.Size = new Size(215, 23);
            txtAcNo.TabIndex = 2;
            // 
            // txtBal
            // 
            txtBal.Location = new Point(159, 226);
            txtBal.Name = "txtBal";
            txtBal.Size = new Size(215, 23);
            txtBal.TabIndex = 2;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(33, 265);
            label15.Name = "label15";
            label15.Size = new Size(67, 20);
            label15.TabIndex = 1;
            label15.Text = "Passport";
            label15.Click += label10_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(31, 222);
            label12.Name = "label12";
            label12.Size = new Size(62, 20);
            label12.TabIndex = 1;
            label12.Text = "Balance";
            label12.Click += label10_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(30, 133);
            label11.Name = "label11";
            label11.Size = new Size(87, 20);
            label11.TabIndex = 1;
            label11.Text = "Description";
            label11.Click += label10_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(30, 80);
            label10.Name = "label10";
            label10.Size = new Size(101, 20);
            label10.TabIndex = 1;
            label10.Text = "Account Type";
            label10.Click += label10_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(33, 29);
            label9.Name = "label9";
            label9.Size = new Size(94, 20);
            label9.TabIndex = 1;
            label9.Text = "Account No.";
            // 
            // panel1
            // 
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Location = new Point(15, 91);
            panel1.Name = "panel1";
            panel1.Size = new Size(557, 39);
            panel1.TabIndex = 3;
            // 
            // button4
            // 
            button4.BackColor = Color.Blue;
            button4.FlatAppearance.BorderColor = Color.White;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.Location = new Point(99, 0);
            button4.Name = "button4";
            button4.Size = new Size(94, 38);
            button4.TabIndex = 0;
            button4.Text = "Account";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(192, 0, 192);
            button3.FlatAppearance.BorderColor = Color.White;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseDownBackColor = Color.White;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(4, -2);
            button3.Name = "button3";
            button3.Size = new Size(94, 41);
            button3.TabIndex = 0;
            button3.Text = "Customer ";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(64, 0, 64);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(582, 247);
            button1.Name = "button1";
            button1.Size = new Size(146, 63);
            button1.TabIndex = 2;
            button1.Text = "Submit";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Comic Sans MS", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Teal;
            label14.Location = new Point(15, 21);
            label14.Name = "label14";
            label14.Size = new Size(347, 35);
            label14.TabIndex = 4;
            label14.Text = "Accounts Registration Form ";
            // 
            // AccountRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(745, 554);
            Controls.Add(panel1);
            Controls.Add(label14);
            Controls.Add(button1);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AccountRegistration";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "j";
            Load += AccountRegistration_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)uploadclient).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtmail;
        private TextBox txtPhone;
        private TextBox txtStreet;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private DateTimePicker txtDate;
        private Label label10;
        private Label label9;
        private Button button1;
        private Label label11;
        private ComboBox AcType;
        private TextBox txtDesc;
        private TextBox txtAcNo;
        private TextBox txtBal;
        private Label label12;
        private Label cusIDLabel;
        private Label label13;
        private Panel panel1;
        private Button button4;
        private Button button3;
        private Label label14;
        private PictureBox uploadclient;
        private Label label15;
        private Button btnBrowse;
        private ComboBox txtCity;
        private ComboBox txtState;
    }
}