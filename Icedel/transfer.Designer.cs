namespace Icedel
{
    partial class btnCancel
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
            txtdate = new DateTimePicker();
            txtAmt = new TextBox();
            txtTo = new TextBox();
            txtfrom = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnTransfer = new Button();
            button2 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtdate);
            groupBox1.Controls.Add(txtAmt);
            groupBox1.Controls.Add(txtTo);
            groupBox1.Controls.Add(txtfrom);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(21, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(534, 374);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Account to Account Transaction";
            // 
            // txtdate
            // 
            txtdate.Location = new Point(135, 198);
            txtdate.Name = "txtdate";
            txtdate.Size = new Size(346, 29);
            txtdate.TabIndex = 3;
            // 
            // txtAmt
            // 
            txtAmt.Location = new Point(135, 269);
            txtAmt.Name = "txtAmt";
            txtAmt.Size = new Size(346, 29);
            txtAmt.TabIndex = 2;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(135, 129);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(346, 29);
            txtTo.TabIndex = 2;
            // 
            // txtfrom
            // 
            txtfrom.Location = new Point(135, 67);
            txtfrom.Name = "txtfrom";
            txtfrom.Size = new Size(346, 29);
            txtfrom.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 277);
            label4.Name = "label4";
            label4.Size = new Size(69, 21);
            label4.TabIndex = 1;
            label4.Text = "Amount";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 203);
            label3.Name = "label3";
            label3.Size = new Size(44, 21);
            label3.TabIndex = 1;
            label3.Text = "Date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 129);
            label2.Name = "label2";
            label2.Size = new Size(89, 21);
            label2.TabIndex = 1;
            label2.Text = "To Acc. no.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 67);
            label1.Name = "label1";
            label1.Size = new Size(110, 21);
            label1.TabIndex = 0;
            label1.Text = "From Acc. no.";
            // 
            // btnTransfer
            // 
            btnTransfer.FlatAppearance.BorderSize = 4;
            btnTransfer.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTransfer.Location = new Point(156, 406);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(142, 44);
            btnTransfer.TabIndex = 1;
            btnTransfer.Text = "Transfer";
            btnTransfer.UseVisualStyleBackColor = true;
            btnTransfer.Click += btnTransfer_Click;
            // 
            // button2
            // 
            button2.FlatAppearance.BorderSize = 4;
            button2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(310, 407);
            button2.Name = "button2";
            button2.Size = new Size(142, 44);
            button2.TabIndex = 1;
            button2.Text = "Cancel";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(593, 503);
            Controls.Add(button2);
            Controls.Add(btnTransfer);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "btnCancel";
            Text = "transfer";
            Load += btnCancel_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtAmt;
        private TextBox txtTo;
        private TextBox txtfrom;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker txtdate;
        private Button btnTransfer;
        private Button button2;
    }
}