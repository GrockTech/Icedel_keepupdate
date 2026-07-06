namespace Icedel
{
    partial class Loan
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
            button1 = new Button();
            txtSubmit = new Button();
            txtStatus = new ComboBox();
            txtbirth = new DateTimePicker();
            txtPurpose = new TextBox();
            txtPaid = new TextBox();
            txtDuration = new TextBox();
            txtreqAmnt = new TextBox();
            txthouse = new TextBox();
            txtphone = new TextBox();
            txtAcc = new TextBox();
            txtFullname = new TextBox();
            label4 = new Label();
            label7 = new Label();
            label10 = new Label();
            label9 = new Label();
            label11 = new Label();
            label8 = new Label();
            label6 = new Label();
            label2 = new Label();
            label5 = new Label();
            label3 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(txtSubmit);
            groupBox1.Controls.Add(txtStatus);
            groupBox1.Controls.Add(txtbirth);
            groupBox1.Controls.Add(txtPurpose);
            groupBox1.Controls.Add(txtPaid);
            groupBox1.Controls.Add(txtDuration);
            groupBox1.Controls.Add(txtreqAmnt);
            groupBox1.Controls.Add(txthouse);
            groupBox1.Controls.Add(txtphone);
            groupBox1.Controls.Add(txtAcc);
            groupBox1.Controls.Add(txtFullname);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Verdana", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(39, 34);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(726, 679);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Loan Application Form ";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(569, 584);
            button1.Name = "button1";
            button1.Size = new Size(131, 48);
            button1.TabIndex = 4;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = false;
            // 
            // txtSubmit
            // 
            txtSubmit.BackColor = Color.Purple;
            txtSubmit.Font = new Font("Verdana", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSubmit.ForeColor = Color.White;
            txtSubmit.Location = new Point(569, 514);
            txtSubmit.Name = "txtSubmit";
            txtSubmit.Size = new Size(131, 48);
            txtSubmit.TabIndex = 4;
            txtSubmit.Text = "Submit";
            txtSubmit.UseVisualStyleBackColor = false;
            txtSubmit.Click += txtSubmit_Click;
            // 
            // txtStatus
            // 
            txtStatus.FormattingEnabled = true;
            txtStatus.Items.AddRange(new object[] { "Government Work", "Business Person ", "Unemployed" });
            txtStatus.Location = new Point(269, 601);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(230, 31);
            txtStatus.TabIndex = 3;
            // 
            // txtbirth
            // 
            txtbirth.CalendarFont = new Font("Calibri", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtbirth.Font = new Font("Verdana", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtbirth.Format = DateTimePickerFormat.Short;
            txtbirth.Location = new Point(223, 166);
            txtbirth.Name = "txtbirth";
            txtbirth.Size = new Size(328, 23);
            txtbirth.TabIndex = 2;
            // 
            // txtPurpose
            // 
            txtPurpose.Location = new Point(267, 514);
            txtPurpose.Multiline = true;
            txtPurpose.Name = "txtPurpose";
            txtPurpose.Size = new Size(232, 58);
            txtPurpose.TabIndex = 1;
            // 
            // txtPaid
            // 
            txtPaid.Location = new Point(266, 475);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(232, 31);
            txtPaid.TabIndex = 1;
            // 
            // txtDuration
            // 
            txtDuration.Location = new Point(267, 431);
            txtDuration.Name = "txtDuration";
            txtDuration.Size = new Size(232, 31);
            txtDuration.TabIndex = 1;
            // 
            // txtreqAmnt
            // 
            txtreqAmnt.Location = new Point(267, 369);
            txtreqAmnt.Name = "txtreqAmnt";
            txtreqAmnt.Size = new Size(232, 31);
            txtreqAmnt.TabIndex = 1;
            // 
            // txthouse
            // 
            txthouse.Location = new Point(223, 280);
            txthouse.Name = "txthouse";
            txthouse.Size = new Size(328, 31);
            txthouse.TabIndex = 1;
            // 
            // txtphone
            // 
            txtphone.Location = new Point(223, 216);
            txtphone.Name = "txtphone";
            txtphone.Size = new Size(328, 31);
            txtphone.TabIndex = 1;
            // 
            // txtAcc
            // 
            txtAcc.Location = new Point(223, 105);
            txtAcc.Name = "txtAcc";
            txtAcc.Size = new Size(328, 31);
            txtAcc.TabIndex = 1;
            // 
            // txtFullname
            // 
            txtFullname.Location = new Point(223, 57);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(328, 31);
            txtFullname.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 229);
            label4.Name = "label4";
            label4.Size = new Size(58, 18);
            label4.TabIndex = 0;
            label4.Text = "Phone";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(12, 333);
            label7.Name = "label7";
            label7.Size = new Size(206, 23);
            label7.TabIndex = 0;
            label7.Text = "Loan Infomration ";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(13, 610);
            label10.Name = "label10";
            label10.Size = new Size(174, 18);
            label10.TabIndex = 0;
            label10.Text = "Employment Status ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(13, 514);
            label9.Name = "label9";
            label9.Size = new Size(140, 18);
            label9.TabIndex = 0;
            label9.Text = "Purpose of Loan";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(13, 477);
            label11.Name = "label11";
            label11.Size = new Size(161, 18);
            label11.TabIndex = 0;
            label11.Text = "Amount to be paid";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 438);
            label8.Name = "label8";
            label8.Size = new Size(209, 18);
            label8.TabIndex = 0;
            label8.Text = "Duration (Years/Months)";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 382);
            label6.Name = "label6";
            label6.Size = new Size(249, 18);
            label6.TabIndex = 0;
            label6.Text = "Loan Amount Requested GH¢";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(13, 171);
            label2.Name = "label2";
            label2.Size = new Size(47, 18);
            label2.TabIndex = 0;
            label2.Text = "Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(13, 118);
            label5.Name = "label5";
            label5.Size = new Size(106, 18);
            label5.TabIndex = 0;
            label5.Text = "Account No.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 280);
            label3.Name = "label3";
            label3.Size = new Size(136, 18);
            label3.TabIndex = 0;
            label3.Text = "House Address ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 67);
            label1.Name = "label1";
            label1.Size = new Size(90, 18);
            label1.TabIndex = 0;
            label1.Text = "FullName ";
            // 
            // Loan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 693);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Loan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Loan";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtAcc;
        private TextBox txtFullname;
        private Label label4;
        private Label label2;
        private Label label5;
        private Label label3;
        private Label label1;
        private DateTimePicker txtbirth;
        private TextBox txtreqAmnt;
        private TextBox txthouse;
        private TextBox txtphone;
        private Label label7;
        private Label label6;
        private TextBox txtPurpose;
        private TextBox txtDuration;
        private Label label9;
        private Label label8;
        private ComboBox txtStatus;
        private Label label10;
        private Button button1;
        private Button txtSubmit;
        private TextBox txtPaid;
        private Label label11;
    }
}