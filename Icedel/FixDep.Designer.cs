namespace Icedel
{
    partial class FixDep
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FixDep));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtFirst = new TextBox();
            txtAc = new TextBox();
            txtDep = new TextBox();
            txtReceive = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            label7 = new Label();
            dateTimePicker2 = new DateTimePicker();
            button1 = new Button();
            txtLast = new TextBox();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtBal = new TextBox();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(378, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 50);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(24, 91);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 1;
            label1.Text = "Fullname";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Blue;
            label2.Location = new Point(24, 143);
            label2.Name = "label2";
            label2.Size = new Size(94, 20);
            label2.TabIndex = 1;
            label2.Text = "Account No:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Blue;
            label3.Location = new Point(24, 274);
            label3.Name = "label3";
            label3.Size = new Size(141, 20);
            label3.TabIndex = 1;
            label3.Text = "Amount to be Paid:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Blue;
            label4.Location = new Point(24, 221);
            label4.Name = "label4";
            label4.Size = new Size(124, 20);
            label4.TabIndex = 1;
            label4.Text = "Deposit Amount:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Blue;
            label5.Location = new Point(24, 325);
            label5.Name = "label5";
            label5.Size = new Size(81, 20);
            label5.TabIndex = 1;
            label5.Text = "Start Date:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Blue;
            label6.Location = new Point(25, 376);
            label6.Name = "label6";
            label6.Size = new Size(75, 20);
            label6.TabIndex = 1;
            label6.Text = "End Date:";
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(163, 87);
            txtFirst.Multiline = true;
            txtFirst.Name = "txtFirst";
            txtFirst.ReadOnly = true;
            txtFirst.Size = new Size(99, 32);
            txtFirst.TabIndex = 2;
            // 
            // txtAc
            // 
            txtAc.Location = new Point(163, 132);
            txtAc.Multiline = true;
            txtAc.Name = "txtAc";
            txtAc.ReadOnly = true;
            txtAc.Size = new Size(204, 31);
            txtAc.TabIndex = 3;
            txtAc.TextChanged += textBox1_TextChanged;
            // 
            // txtDep
            // 
            txtDep.Location = new Point(163, 213);
            txtDep.Multiline = true;
            txtDep.Name = "txtDep";
            txtDep.Size = new Size(204, 30);
            txtDep.TabIndex = 4;
            // 
            // txtReceive
            // 
            txtReceive.Location = new Point(163, 264);
            txtReceive.Multiline = true;
            txtReceive.Name = "txtReceive";
            txtReceive.Size = new Size(204, 30);
            txtReceive.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(164, 323);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(199, 23);
            dateTimePicker1.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Comic Sans MS", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(192, 0, 0);
            label7.Location = new Point(25, 12);
            label7.Name = "label7";
            label7.Size = new Size(143, 23);
            label7.TabIndex = 7;
            label7.Text = "Fix Deposit Form";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(163, 373);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(200, 23);
            dateTimePicker2.TabIndex = 8;
            // 
            // button1
            // 
            button1.BackColor = Color.Blue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(163, 426);
            button1.Name = "button1";
            button1.Size = new Size(200, 35);
            button1.TabIndex = 9;
            button1.Text = "Register";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtLast
            // 
            txtLast.Location = new Point(268, 87);
            txtLast.Multiline = true;
            txtLast.Name = "txtLast";
            txtLast.ReadOnly = true;
            txtLast.Size = new Size(99, 32);
            txtLast.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(268, 68);
            label8.Name = "label8";
            label8.Size = new Size(54, 15);
            label8.TabIndex = 10;
            label8.Text = "Surname";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(164, 68);
            label9.Name = "label9";
            label9.Size = new Size(59, 15);
            label9.TabIndex = 10;
            label9.Text = "Firstname";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Blue;
            label10.Location = new Point(24, 178);
            label10.Name = "label10";
            label10.Size = new Size(126, 20);
            label10.TabIndex = 1;
            label10.Text = "Account Balance:";
            // 
            // txtBal
            // 
            txtBal.Location = new Point(164, 178);
            txtBal.Name = "txtBal";
            txtBal.ReadOnly = true;
            txtBal.Size = new Size(199, 23);
            txtBal.TabIndex = 11;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            printPreviewDialog1.Load += printPreviewDialog1_Load;
            printPreviewDialog1.PreviewKeyDown += printPreviewDialog1_PreviewKeyDown;
            // 
            // FixDep
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(438, 471);
            Controls.Add(txtBal);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(button1);
            Controls.Add(dateTimePicker2);
            Controls.Add(label7);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtReceive);
            Controls.Add(txtDep);
            Controls.Add(txtAc);
            Controls.Add(txtLast);
            Controls.Add(txtFirst);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label10);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FixDep";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FixDep";
            Load += FixDep_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtFirst;
        private TextBox txtAc;
        private TextBox txtDep;
        private TextBox txtReceive;
        private DateTimePicker dateTimePicker1;
        private Label label7;
        private DateTimePicker dateTimePicker2;
        private Button button1;
        private TextBox txtLast;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtBal;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}