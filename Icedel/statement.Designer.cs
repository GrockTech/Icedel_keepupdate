namespace Icedel
{
    partial class statement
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
            label1 = new Label();
            txtAccount = new TextBox();
            label2 = new Label();
            btnAccount = new Button();
            fromDate = new Label();
            label3 = new Label();
            dataGridView1 = new DataGridView();
            label4 = new Label();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            btnSave = new Button();
            btnB = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(231, 9);
            label1.Name = "label1";
            label1.Size = new Size(329, 25);
            label1.TabIndex = 0;
            label1.Text = "ICEDEL COPERATIVE CREDIT UNION ";
            // 
            // txtAccount
            // 
            txtAccount.Location = new Point(155, 85);
            txtAccount.Multiline = true;
            txtAccount.Name = "txtAccount";
            txtAccount.Size = new Size(377, 32);
            txtAccount.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(23, 86);
            label2.Name = "label2";
            label2.Size = new Size(126, 20);
            label2.TabIndex = 2;
            label2.Text = "Account Number";
            // 
            // btnAccount
            // 
            btnAccount.BackColor = Color.FromArgb(64, 0, 64);
            btnAccount.FlatStyle = FlatStyle.Flat;
            btnAccount.ForeColor = Color.White;
            btnAccount.Location = new Point(538, 84);
            btnAccount.Name = "btnAccount";
            btnAccount.Size = new Size(121, 33);
            btnAccount.TabIndex = 3;
            btnAccount.Text = "Search Account";
            btnAccount.UseVisualStyleBackColor = false;
            btnAccount.Click += btnAccount_Click;
            // 
            // fromDate
            // 
            fromDate.AutoSize = true;
            fromDate.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            fromDate.Location = new Point(23, 135);
            fromDate.Name = "fromDate";
            fromDate.Size = new Size(49, 20);
            fromDate.TabIndex = 2;
            fromDate.Text = "From:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(297, 137);
            label3.Name = "label3";
            label3.Size = new Size(29, 20);
            label3.TabIndex = 2;
            label3.Text = "To:";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(11, 190);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(648, 347);
            dataGridView1.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(283, 34);
            label4.Name = "label4";
            label4.Size = new Size(209, 25);
            label4.TabIndex = 0;
            label4.Text = "ACCOUNT STATEMENT";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(78, 132);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 6;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Location = new Point(332, 134);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(200, 23);
            dateTimePicker2.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(64, 0, 64);
            btnSave.FlatStyle = FlatStyle.Popup;
            btnSave.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(671, 301);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(96, 42);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnB
            // 
            btnB.BackColor = Color.Blue;
            btnB.FlatStyle = FlatStyle.Popup;
            btnB.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnB.ForeColor = Color.White;
            btnB.Location = new Point(671, 365);
            btnB.Name = "btnB";
            btnB.Size = new Size(96, 43);
            btnB.TabIndex = 9;
            btnB.Text = "Exit";
            btnB.UseVisualStyleBackColor = false;
            btnB.Click += btnB_Click;
            // 
            // statement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 563);
            Controls.Add(btnB);
            Controls.Add(btnSave);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(dataGridView1);
            Controls.Add(label3);
            Controls.Add(fromDate);
            Controls.Add(btnAccount);
            Controls.Add(label2);
            Controls.Add(txtAccount);
            Controls.Add(label4);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "statement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "statement";
            Load += statement_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAccount;
        private Label label2;
        private Button btnAccount;
        private Label fromDate;
        private Label label3;
        private DataGridView dataGridView1;
        private Label label4;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private Button btnSave;
        private Button btnB;
    }
}