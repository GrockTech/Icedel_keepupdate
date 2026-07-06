namespace Icedel
{
    partial class ActoAc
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
            btnCancel = new Button();
            btnTransfer = new Button();
            groupBox1 = new GroupBox();
            txtDate = new DateTimePicker();
            txtAmount = new TextBox();
            txtTo = new TextBox();
            txtFrom = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Blue;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Emoji", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(431, 380);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 52);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnTransfer
            // 
            btnTransfer.BackColor = Color.Blue;
            btnTransfer.FlatStyle = FlatStyle.Flat;
            btnTransfer.Font = new Font("Segoe UI Historic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTransfer.ForeColor = Color.White;
            btnTransfer.Location = new Point(275, 380);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(150, 52);
            btnTransfer.TabIndex = 3;
            btnTransfer.Text = "Transfer";
            btnTransfer.UseVisualStyleBackColor = false;
            btnTransfer.Click += btnTransfer_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtDate);
            groupBox1.Controls.Add(txtAmount);
            groupBox1.Controls.Add(txtTo);
            groupBox1.Controls.Add(txtFrom);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(154, 18);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(492, 345);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Account to Account Transaction";
            // 
            // txtDate
            // 
            txtDate.Font = new Font("Arial", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtDate.Location = new Point(144, 192);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(273, 25);
            txtDate.TabIndex = 2;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(144, 251);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(273, 33);
            txtAmount.TabIndex = 1;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(144, 126);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(273, 33);
            txtTo.TabIndex = 1;
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(144, 66);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(273, 33);
            txtFrom.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(26, 266);
            label4.Name = "label4";
            label4.Size = new Size(61, 18);
            label4.TabIndex = 0;
            label4.Text = "Amount";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(26, 198);
            label3.Name = "label3";
            label3.Size = new Size(41, 18);
            label3.TabIndex = 0;
            label3.Text = "Date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 135);
            label2.Name = "label2";
            label2.Size = new Size(86, 18);
            label2.TabIndex = 0;
            label2.Text = "To Acc. No.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 75);
            label1.Name = "label1";
            label1.Size = new Size(104, 18);
            label1.TabIndex = 0;
            label1.Text = "From Acc. No.";
            // 
            // ActoAc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnTransfer);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ActoAc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ActoAc";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCancel;
        private Button btnTransfer;
        private GroupBox groupBox1;
        private DateTimePicker txtDate;
        private TextBox txtAmount;
        private TextBox txtTo;
        private TextBox txtFrom;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}