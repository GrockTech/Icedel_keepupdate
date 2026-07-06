namespace Icedel
{
    partial class Withdraw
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
            groupBox1 = new GroupBox();
            txtbalance = new TextBox();
            label8 = new Label();
            textBox2 = new TextBox();
            pictureBox1 = new PictureBox();
            textBox1 = new TextBox();
            label6 = new Label();
            btnDeposit = new Button();
            btnSearch = new Button();
            dateTimePicker1 = new DateTimePicker();
            txtWithdraw = new TextBox();
            txtNarrate = new TextBox();
            txtBal = new TextBox();
            searchBox = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label9 = new Label();
            label10 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtbalance);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnDeposit);
            groupBox1.Controls.Add(btnSearch);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(txtWithdraw);
            groupBox1.Controls.Add(txtNarrate);
            groupBox1.Controls.Add(txtBal);
            groupBox1.Controls.Add(searchBox);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(26, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(643, 461);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txtbalance
            // 
            txtbalance.BackColor = Color.WhiteSmoke;
            txtbalance.BorderStyle = BorderStyle.None;
            txtbalance.Location = new Point(492, 391);
            txtbalance.Name = "txtbalance";
            txtbalance.Size = new Size(100, 22);
            txtbalance.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(508, 335);
            label8.Name = "label8";
            label8.Size = new Size(54, 21);
            label8.TabIndex = 13;
            label8.Text = "Photo";
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.WhiteSmoke;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.ForeColor = Color.Green;
            textBox2.Location = new Point(485, 109);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(100, 22);
            textBox2.TabIndex = 12;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(465, 171);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 147);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.WhiteSmoke;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.ForeColor = Color.Green;
            textBox1.Location = new Point(485, 75);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(100, 22);
            textBox1.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(192, 0, 0);
            label6.Location = new Point(451, 39);
            label6.Name = "label6";
            label6.Size = new Size(164, 18);
            label6.TabIndex = 7;
            label6.Text = "Account Holder's Info:";
            // 
            // btnDeposit
            // 
            btnDeposit.BackColor = Color.FromArgb(64, 0, 64);
            btnDeposit.FlatStyle = FlatStyle.Flat;
            btnDeposit.ForeColor = Color.White;
            btnDeposit.Location = new Point(268, 370);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(131, 34);
            btnDeposit.TabIndex = 4;
            btnDeposit.Text = "Withdraw";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(64, 0, 64);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(122, 368);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(131, 34);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "2024/9/26";
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(115, 111);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(284, 29);
            dateTimePicker1.TabIndex = 3;
            // 
            // txtWithdraw
            // 
            txtWithdraw.Location = new Point(115, 306);
            txtWithdraw.Name = "txtWithdraw";
            txtWithdraw.Size = new Size(284, 29);
            txtWithdraw.TabIndex = 2;
            // 
            // txtNarrate
            // 
            txtNarrate.Location = new Point(115, 225);
            txtNarrate.Multiline = true;
            txtNarrate.Name = "txtNarrate";
            txtNarrate.Size = new Size(284, 65);
            txtNarrate.TabIndex = 2;
            // 
            // txtBal
            // 
            txtBal.Location = new Point(115, 181);
            txtBal.Name = "txtBal";
            txtBal.Size = new Size(284, 29);
            txtBal.TabIndex = 2;
            // 
            // searchBox
            // 
            searchBox.Location = new Point(115, 34);
            searchBox.Name = "searchBox";
            searchBox.Size = new Size(284, 29);
            searchBox.TabIndex = 2;
            searchBox.TextChanged += searchBox_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 311);
            label4.Name = "label4";
            label4.Size = new Size(96, 21);
            label4.TabIndex = 1;
            label4.Text = "Amount GH";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 225);
            label5.Name = "label5";
            label5.Size = new Size(79, 21);
            label5.TabIndex = 1;
            label5.Text = "Narration";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 186);
            label3.Name = "label3";
            label3.Size = new Size(66, 21);
            label3.TabIndex = 1;
            label3.Text = "Balance";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 114);
            label2.Name = "label2";
            label2.Size = new Size(44, 21);
            label2.TabIndex = 1;
            label2.Text = "Date";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 39);
            label1.Name = "label1";
            label1.Size = new Size(101, 21);
            label1.TabIndex = 0;
            label1.Text = "Account No.";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.FromArgb(0, 192, 0);
            label9.Location = new Point(484, 361);
            label9.Name = "label9";
            label9.Size = new Size(125, 21);
            label9.TabIndex = 13;
            label9.Text = "Current Balance";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Teal;
            label10.Location = new Point(40, 14);
            label10.Name = "label10";
            label10.Size = new Size(222, 27);
            label10.TabIndex = 15;
            label10.Text = "Cash Withdrawal Form";
            // 
            // Withdraw
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(696, 533);
            Controls.Add(label10);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Withdraw";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Withdraw";
            Load += Withdraw_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnDeposit;
        private Button btnSearch;
        private DateTimePicker dateTimePicker1;
        private TextBox txtWithdraw;
        private TextBox txtBal;
        private TextBox searchBox;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtNarrate;
        private Label label5;
        private Label label6;
        private TextBox textBox1;
        private PictureBox pictureBox1;
        private TextBox textBox2;
        private Label label8;
        private Label label9;
        private TextBox txtbalance;
        private Label label10;
    }
}