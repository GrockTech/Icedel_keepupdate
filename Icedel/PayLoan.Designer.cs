namespace Icedel
{
    partial class PayLoan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PayLoan));
            label1 = new Label();
            dataGridView1 = new DataGridView();
            txtAC = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtOutstand = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtLoanAmt = new TextBox();
            label6 = new Label();
            txtRate = new TextBox();
            label7 = new Label();
            txtPay = new TextBox();
            button1 = new Button();
            textBox6 = new TextBox();
            button2 = new Button();
            label8 = new Label();
            txtEnddate = new TextBox();
            pictureBox1 = new PictureBox();
            button3 = new Button();
            pictureBox2 = new PictureBox();
            label9 = new Label();
            txtduration = new TextBox();
            label10 = new Label();
            dateTimePicker1 = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(64, 0, 64);
            label1.Location = new Point(23, 24);
            label1.Name = "label1";
            label1.Size = new Size(79, 23);
            label1.TabIndex = 0;
            label1.Text = "All Loans";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(23, 105);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(812, 216);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtAC
            // 
            txtAC.Location = new Point(174, 375);
            txtAC.Multiline = true;
            txtAC.Name = "txtAC";
            txtAC.Size = new Size(176, 33);
            txtAC.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Comic Sans MS", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 0, 64);
            label2.Location = new Point(23, 334);
            label2.Name = "label2";
            label2.Size = new Size(134, 23);
            label2.TabIndex = 0;
            label2.Text = "Loan Repayment";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(95, 388);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 0;
            label3.Text = "AC No.";
            // 
            // txtOutstand
            // 
            txtOutstand.Location = new Point(174, 426);
            txtOutstand.Multiline = true;
            txtOutstand.Name = "txtOutstand";
            txtOutstand.Size = new Size(176, 33);
            txtOutstand.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(62, 439);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 0;
            label4.Text = "Outstanding ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(371, 434);
            label5.Name = "label5";
            label5.Size = new Size(140, 20);
            label5.TabIndex = 0;
            label5.Text = "Amount to be Paid";
            // 
            // txtLoanAmt
            // 
            txtLoanAmt.Location = new Point(523, 426);
            txtLoanAmt.Multiline = true;
            txtLoanAmt.Name = "txtLoanAmt";
            txtLoanAmt.Size = new Size(116, 33);
            txtLoanAmt.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(30, 490);
            label6.Name = "label6";
            label6.Size = new Size(136, 20);
            label6.TabIndex = 0;
            label6.Text = "Overdue Rate (%)";
            // 
            // txtRate
            // 
            txtRate.Location = new Point(174, 477);
            txtRate.Multiline = true;
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(87, 33);
            txtRate.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(366, 490);
            label7.Name = "label7";
            label7.Size = new Size(138, 20);
            label7.TabIndex = 0;
            label7.Text = "Paying Amnt GHS";
            // 
            // txtPay
            // 
            txtPay.Location = new Point(525, 477);
            txtPay.Multiline = true;
            txtPay.Name = "txtPay";
            txtPay.Size = new Size(113, 33);
            txtPay.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(64, 0, 64);
            button1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(682, 404);
            button1.Name = "button1";
            button1.Size = new Size(136, 50);
            button1.TabIndex = 4;
            button1.Text = "Make Payment";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(23, 66);
            textBox6.Multiline = true;
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(585, 33);
            textBox6.TabIndex = 5;
            textBox6.TextChanged += textBox6_TextChanged;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(64, 0, 64);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(670, 66);
            button2.Name = "button2";
            button2.Size = new Size(165, 32);
            button2.TabIndex = 6;
            button2.Text = "Search";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(434, 387);
            label8.Name = "label8";
            label8.Size = new Size(77, 20);
            label8.TabIndex = 7;
            label8.Text = "End Date";
            // 
            // txtEnddate
            // 
            txtEnddate.Location = new Point(525, 374);
            txtEnddate.Multiline = true;
            txtEnddate.Name = "txtEnddate";
            txtEnddate.Size = new Size(109, 33);
            txtEnddate.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(623, 69);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(41, 28);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // button3
            // 
            button3.BackColor = Color.White;
            button3.FlatAppearance.BorderSize = 3;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.FromArgb(64, 0, 64);
            button3.Location = new Point(682, 460);
            button3.Name = "button3";
            button3.Size = new Size(136, 50);
            button3.TabIndex = 4;
            button3.Text = "View Loan Statement";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(799, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(44, 35);
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(19, 531);
            label9.Name = "label9";
            label9.Size = new Size(137, 20);
            label9.TabIndex = 0;
            label9.Text = "Duration (Months)";
            // 
            // txtduration
            // 
            txtduration.Location = new Point(174, 519);
            txtduration.Multiline = true;
            txtduration.Name = "txtduration";
            txtduration.Size = new Size(87, 33);
            txtduration.TabIndex = 2;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(412, 531);
            label10.Name = "label10";
            label10.Size = new Size(95, 20);
            label10.TabIndex = 0;
            label10.Text = "Paying Date";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(519, 528);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(120, 23);
            dateTimePicker1.TabIndex = 10;
            // 
            // PayLoan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(855, 589);
            Controls.Add(dateTimePicker1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label8);
            Controls.Add(button2);
            Controls.Add(textBox6);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(txtduration);
            Controls.Add(txtRate);
            Controls.Add(txtEnddate);
            Controls.Add(txtLoanAmt);
            Controls.Add(txtPay);
            Controls.Add(txtOutstand);
            Controls.Add(txtAC);
            Controls.Add(dataGridView1);
            Controls.Add(label10);
            Controls.Add(label7);
            Controls.Add(label9);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "PayLoan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PayLoan";
            Load += PayLoan_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private TextBox txtAC;
        private Label label2;
        private Label label3;
        private TextBox txtOutstand;
        private Label label4;
        private Label label5;
        private TextBox txtLoanAmt;
        private Label label6;
        private TextBox txtRate;
        private Label label7;
        private TextBox txtPay;
        private Button button1;
        private TextBox textBox6;
        private Button button2;
        private Label label8;
        private TextBox txtEnddate;
        private PictureBox pictureBox1;
        private Button button3;
        private PictureBox pictureBox2;
        private Label label9;
        private TextBox txtduration;
        private Label label10;
        private DateTimePicker dateTimePicker1;
    }
}