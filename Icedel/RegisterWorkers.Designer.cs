namespace Icedel
{
    partial class RegisterWorkers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterWorkers));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            Fullname = new Label();
            label1 = new Label();
            label2 = new Label();
            txtfullname = new TextBox();
            txtusername = new TextBox();
            txtpass = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label3 = new Label();
            visible = new CheckBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 0, 64);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(434, 37);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(384, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(37, 31);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Fullname
            // 
            Fullname.AutoSize = true;
            Fullname.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Fullname.ForeColor = Color.FromArgb(64, 0, 64);
            Fullname.Location = new Point(36, 63);
            Fullname.Name = "Fullname";
            Fullname.Size = new Size(91, 25);
            Fullname.TabIndex = 1;
            Fullname.Text = "Fullname";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(64, 0, 64);
            label1.Location = new Point(31, 153);
            label1.Name = "label1";
            label1.Size = new Size(98, 25);
            label1.TabIndex = 1;
            label1.Text = "Username";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 0, 64);
            label2.Location = new Point(36, 254);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 1;
            label2.Text = "Password";
            label2.Click += label1_Click;
            // 
            // txtfullname
            // 
            txtfullname.Location = new Point(40, 91);
            txtfullname.Multiline = true;
            txtfullname.Name = "txtfullname";
            txtfullname.Size = new Size(348, 39);
            txtfullname.TabIndex = 2;
            // 
            // txtusername
            // 
            txtusername.Location = new Point(37, 181);
            txtusername.Multiline = true;
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(348, 39);
            txtusername.TabIndex = 2;
            // 
            // txtpass
            // 
            txtpass.Location = new Point(37, 282);
            txtpass.Multiline = true;
            txtpass.Name = "txtpass";
            txtpass.PasswordChar = '*';
            txtpass.Size = new Size(348, 39);
            txtpass.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(64, 0, 64);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(132, 347);
            button1.Name = "button1";
            button1.Size = new Size(136, 52);
            button1.TabIndex = 3;
            button1.Text = "Register";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(64, 0, 64);
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(132, 427);
            button2.Name = "button2";
            button2.Size = new Size(136, 52);
            button2.TabIndex = 3;
            button2.Text = "Reset";
            button2.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.CornflowerBlue;
            label3.Location = new Point(94, 508);
            label3.Name = "label3";
            label3.Size = new Size(197, 20);
            label3.TabIndex = 4;
            label3.Text = "Employee Registration Form";
            // 
            // visible
            // 
            visible.AutoSize = true;
            visible.ForeColor = Color.Coral;
            visible.Location = new Point(328, 327);
            visible.Name = "visible";
            visible.Size = new Size(60, 19);
            visible.TabIndex = 5;
            visible.Text = "Visible";
            visible.UseVisualStyleBackColor = true;
            visible.CheckedChanged += visible_CheckedChanged;
            // 
            // RegisterWorkers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(434, 561);
            Controls.Add(visible);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtpass);
            Controls.Add(txtusername);
            Controls.Add(txtfullname);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Fullname);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegisterWorkers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterWorkers";
            Load += RegisterWorkers_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label Fullname;
        private Label label1;
        private Label label2;
        private TextBox txtfullname;
        private TextBox txtusername;
        private TextBox txtpass;
        private Button button1;
        private Button button2;
        private Label label3;
        private CheckBox visible;
        private PictureBox pictureBox1;
    }
}