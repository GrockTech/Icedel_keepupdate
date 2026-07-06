namespace Icedel
{
    partial class customerOperations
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(customerOperations));
            Customers = new Label();
            csop = new DataGridView();
            txtsearch = new TextBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            txtlast = new TextBox();
            txtFirst = new TextBox();
            txtContact = new TextBox();
            txtStreet = new TextBox();
            txtcust = new TextBox();
            pictureBox2 = new PictureBox();
            button3 = new Button();
            pictureBox3 = new PictureBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)csop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // Customers
            // 
            Customers.AutoSize = true;
            Customers.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Customers.ForeColor = Color.White;
            Customers.Location = new Point(51, 9);
            Customers.Name = "Customers";
            Customers.Size = new Size(149, 38);
            Customers.TabIndex = 0;
            Customers.Text = "Customers";
            // 
            // csop
            // 
            csop.AllowUserToAddRows = false;
            csop.AllowUserToDeleteRows = false;
            csop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            csop.GridColor = SystemColors.InactiveBorder;
            csop.Location = new Point(55, 124);
            csop.Name = "csop";
            csop.ReadOnly = true;
            csop.Size = new Size(748, 425);
            csop.TabIndex = 1;
            csop.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtsearch
            // 
            txtsearch.Location = new Point(55, 82);
            txtsearch.Multiline = true;
            txtsearch.Name = "txtsearch";
            txtsearch.Size = new Size(608, 36);
            txtsearch.TabIndex = 2;
            txtsearch.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(64, 0, 64);
            button1.ForeColor = Color.White;
            button1.Location = new Point(702, 82);
            button1.Name = "button1";
            button1.Size = new Size(101, 36);
            button1.TabIndex = 3;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(847, 103);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 4;
            label1.Text = "Last Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.System;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(847, 161);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 4;
            label2.Text = "First Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(847, 220);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 4;
            label3.Text = "Contact";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.FlatStyle = FlatStyle.System;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(847, 278);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 4;
            label4.Text = "Location";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.FlatStyle = FlatStyle.System;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(847, 338);
            label5.Name = "label5";
            label5.Size = new Size(71, 15);
            label5.TabIndex = 4;
            label5.Text = "Custumer id";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 192, 0);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(1053, 522);
            button2.Name = "button2";
            button2.Size = new Size(115, 38);
            button2.TabIndex = 5;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(876, 528);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(46, 38);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // txtlast
            // 
            txtlast.Location = new Point(928, 95);
            txtlast.Name = "txtlast";
            txtlast.Size = new Size(203, 23);
            txtlast.TabIndex = 7;
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(928, 153);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(203, 23);
            txtFirst.TabIndex = 7;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(928, 212);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(203, 23);
            txtContact.TabIndex = 7;
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(928, 270);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(203, 23);
            txtStreet.TabIndex = 7;
            txtStreet.TextChanged += textBox5_TextChanged;
            // 
            // txtcust
            // 
            txtcust.Location = new Point(928, 330);
            txtcust.Name = "txtcust";
            txtcust.Size = new Size(203, 23);
            txtcust.TabIndex = 7;
            txtcust.TextChanged += textBox5_TextChanged;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(971, 370);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(144, 132);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Red;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(928, 522);
            button3.Name = "button3";
            button3.Size = new Size(122, 38);
            button3.TabIndex = 9;
            button3.Text = "Delete";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(669, 84);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(32, 36);
            pictureBox3.TabIndex = 10;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(59, 56);
            label6.Name = "label6";
            label6.Size = new Size(109, 15);
            label6.TabIndex = 11;
            label6.Text = "Search by lastname";
            // 
            // customerOperations
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 0, 64);
            ClientSize = new Size(1200, 600);
            Controls.Add(label6);
            Controls.Add(pictureBox3);
            Controls.Add(button3);
            Controls.Add(pictureBox2);
            Controls.Add(txtcust);
            Controls.Add(txtStreet);
            Controls.Add(txtContact);
            Controls.Add(txtFirst);
            Controls.Add(txtlast);
            Controls.Add(pictureBox1);
            Controls.Add(button2);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(txtsearch);
            Controls.Add(csop);
            Controls.Add(Customers);
            FormBorderStyle = FormBorderStyle.None;
            Name = "customerOperations";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "customerOperations";
            Load += customerOperations_Load;
            ((System.ComponentModel.ISupportInitialize)csop).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Customers;
        private DataGridView csop;
        private TextBox txtsearch;
        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button2;
        private PictureBox pictureBox1;
        private TextBox txtlast;
        private TextBox txtFirst;
        private TextBox txtContact;
        private TextBox txtStreet;
        private TextBox txtcust;
        private PictureBox pictureBox2;
        private Button button3;
        private PictureBox pictureBox3;
        private Label label6;
    }
}