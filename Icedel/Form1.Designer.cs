namespace Icedel
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            visible = new CheckBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            cancelBtn = new Button();
            LoginTbn = new Button();
            txtPass = new TextBox();
            txtUsername = new TextBox();
            label5 = new Label();
            label2 = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            pictureBox5 = new PictureBox();
            label6 = new Label();
            label8 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(visible);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(cancelBtn);
            panel1.Controls.Add(LoginTbn);
            panel1.Controls.Add(txtPass);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(819, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(546, 763);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // visible
            // 
            visible.AutoSize = true;
            visible.ForeColor = Color.Coral;
            visible.Location = new Point(417, 448);
            visible.Name = "visible";
            visible.Size = new Size(60, 19);
            visible.TabIndex = 8;
            visible.Text = "Visible";
            visible.UseVisualStyleBackColor = true;
            visible.CheckedChanged += visible_CheckedChanged;
            // 
            // pictureBox4
            // 
            pictureBox4.BorderStyle = BorderStyle.FixedSingle;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(61, 388);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(43, 46);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(61, 296);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(44, 48);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(241, 64);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(72, 63);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // cancelBtn
            // 
            cancelBtn.BackColor = Color.Blue;
            cancelBtn.FlatStyle = FlatStyle.Flat;
            cancelBtn.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cancelBtn.ForeColor = Color.White;
            cancelBtn.Location = new Point(61, 545);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(416, 43);
            cancelBtn.TabIndex = 5;
            cancelBtn.Text = "Exit";
            cancelBtn.UseVisualStyleBackColor = false;
            cancelBtn.Click += cancelBtn_Click;
            // 
            // LoginTbn
            // 
            LoginTbn.BackColor = Color.Blue;
            LoginTbn.FlatAppearance.BorderColor = Color.FromArgb(192, 192, 255);
            LoginTbn.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 224, 224);
            LoginTbn.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 224, 224);
            LoginTbn.FlatStyle = FlatStyle.Flat;
            LoginTbn.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginTbn.ForeColor = Color.White;
            LoginTbn.Location = new Point(61, 471);
            LoginTbn.Name = "LoginTbn";
            LoginTbn.Size = new Size(416, 50);
            LoginTbn.TabIndex = 2;
            LoginTbn.Text = "Login";
            LoginTbn.UseVisualStyleBackColor = false;
            LoginTbn.Click += button1_Click;
            // 
            // txtPass
            // 
            txtPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPass.Location = new Point(103, 388);
            txtPass.Multiline = true;
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(374, 46);
            txtPass.TabIndex = 1;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Sitka Text", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(103, 296);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(374, 48);
            txtUsername.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bahnschrift", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Blue;
            label5.Location = new Point(200, 605);
            label5.Name = "label5";
            label5.Size = new Size(148, 18);
            label5.TabIndex = 0;
            label5.Text = "Continue as Manager";
            label5.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Blue;
            label2.Location = new Point(58, 356);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 0;
            label2.Text = "Password";
            label2.Click += label1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Franklin Gothic Medium", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Blue;
            label4.Location = new Point(163, 241);
            label4.Name = "label4";
            label4.Size = new Size(211, 37);
            label4.TabIndex = 0;
            label4.Text = "CREDIT UNION";
            label4.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Franklin Gothic Medium", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Blue;
            label3.Location = new Point(125, 202);
            label3.Name = "label3";
            label3.Size = new Size(298, 37);
            label3.TabIndex = 0;
            label3.Text = "ICEDEL COPERATIVE ";
            label3.Click += label1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(58, 268);
            label1.Name = "label1";
            label1.Size = new Size(98, 25);
            label1.TabIndex = 0;
            label1.Text = "Username";
            label1.Click += label1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(203, 28);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(145, 140);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 30000;
            timer1.Tick += timer1_Tick;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(-3, 3);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(822, 763);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 1;
            pictureBox5.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Blue;
            label6.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(171, 469);
            label6.Name = "label6";
            label6.Size = new Size(432, 50);
            label6.TabIndex = 9;
            label6.Text = "BANKING WITH ICEDEL";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Blue;
            label8.Location = new Point(223, 520);
            label8.Name = "label8";
            label8.Size = new Size(335, 25);
            label8.TabIndex = 9;
            label8.Text = "Powered by: Smartsense Technologies";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1366, 768);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(pictureBox5);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox txtPass;
        private TextBox txtUsername;
        private Label label2;
        private Button LoginTbn;
        private Label label3;
        private System.Windows.Forms.Timer timer1;
        private Button cancelBtn;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Label label5;
        private CheckBox visible;
        private PictureBox pictureBox5;
        private Label label6;
        private Label label8;
    }
}
