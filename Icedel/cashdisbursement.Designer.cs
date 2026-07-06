namespace Icedel
{
    partial class cashdisbursement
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
            txtDesc = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            txtBal = new Label();
            checkBox1 = new CheckBox();
            pictureBox1 = new PictureBox();
            txtCredit = new Label();
            button2 = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(23, 9);
            label1.Name = "label1";
            label1.Size = new Size(186, 27);
            label1.TabIndex = 0;
            label1.Text = "Cash Disbursement";
            // 
            // txtDesc
            // 
            txtDesc.Location = new Point(25, 86);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(200, 51);
            txtDesc.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(23, 258);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 71);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 4;
            label2.Text = "Description";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 146);
            label3.Name = "label3";
            label3.Size = new Size(85, 15);
            label3.TabIndex = 4;
            label3.Text = "Debit Amount ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 240);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 4;
            label4.Text = "Today's Date";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(256, 86);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(439, 267);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(256, 390);
            label5.Name = "label5";
            label5.Size = new Size(172, 20);
            label5.TabIndex = 4;
            label5.Text = "Total Cash Balance GH¢:";
            // 
            // txtBal
            // 
            txtBal.AutoSize = true;
            txtBal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBal.ForeColor = Color.FromArgb(0, 192, 0);
            txtBal.Location = new Point(434, 389);
            txtBal.Name = "txtBal";
            txtBal.Size = new Size(54, 21);
            txtBal.TabIndex = 7;
            txtBal.Text = "label6";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(256, 56);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(90, 19);
            checkBox1.TabIndex = 8;
            checkBox1.Text = "Sort by Date";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += cashdisbursement_Load;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_print_50;
            pictureBox1.Location = new Point(652, 49);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(29, 26);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            pictureBox1.MouseClick += pictureBox1_MouseClick;
            // 
            // txtCredit
            // 
            txtCredit.AutoSize = true;
            txtCredit.Location = new Point(23, 197);
            txtCredit.Name = "txtCredit";
            txtCredit.Size = new Size(89, 15);
            txtCredit.TabIndex = 4;
            txtCredit.Text = "Credit Amount ";
            // 
            // button2
            // 
            button2.BackColor = Color.Purple;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(85, 351);
            button2.Name = "button2";
            button2.Size = new Size(139, 34);
            button2.TabIndex = 11;
            button2.Text = "Transact";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(23, 164);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(202, 23);
            textBox1.TabIndex = 12;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(25, 215);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(198, 23);
            textBox2.TabIndex = 13;
            // 
            // cashdisbursement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(734, 450);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(button2);
            Controls.Add(pictureBox1);
            Controls.Add(checkBox1);
            Controls.Add(txtBal);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(txtCredit);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtDesc);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "cashdisbursement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "cashdisbursement";
            Load += cashdisbursement_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtDesc;
        private DateTimePicker dateTimePicker1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dataGridView1;
        private Label label5;
        private Label txtBal;
        private CheckBox checkBox1;
        private PictureBox pictureBox1;
        private Label txtCredit;
        private Button button2;
        private TextBox textBox1;
        private TextBox textBox2;
    }
}