namespace Icedel
{
    partial class CashierStatement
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
            label2 = new Label();
            DCS = new DataGridView();
            label3 = new Label();
            btnPrint = new Button();
            ((System.ComponentModel.ISupportInitialize)DCS).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(24, 19);
            label1.Name = "label1";
            label1.Size = new Size(240, 27);
            label1.TabIndex = 0;
            label1.Text = "Daily Cashier Statement";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(296, 84);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 1;
            // 
            // DCS
            // 
            DCS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DCS.Location = new Point(24, 84);
            DCS.Name = "DCS";
            DCS.Size = new Size(706, 412);
            DCS.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Blue;
            label3.Location = new Point(286, 519);
            label3.Name = "label3";
            label3.Size = new Size(218, 20);
            label3.TabIndex = 5;
            label3.Text = "Icedel Coperative Credit Union";
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.Teal;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrint.ForeColor = Color.Transparent;
            btnPrint.Location = new Point(646, 551);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(84, 37);
            btnPrint.TabIndex = 6;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // CashierStatement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(767, 600);
            Controls.Add(btnPrint);
            Controls.Add(label3);
            Controls.Add(DCS);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CashierStatement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CashierStatement";
            Load += CashierStatement_Load;
            ((System.ComponentModel.ISupportInitialize)DCS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DataGridView DCS;
        private Label label3;
        private Button btnPrint;
    }
}