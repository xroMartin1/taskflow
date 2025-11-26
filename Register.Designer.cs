namespace TaskFlow
{
    partial class Register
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Register));
            cuiLabel1 = new CuoreUI.Controls.cuiLabel();
            cuiLabel2 = new CuoreUI.Controls.cuiLabel();
            btnRegister = new CuoreUI.Controls.cuiButton();
            TxtUsuario = new CuoreUI.Controls.cuiTextBox();
            TxtContraseña = new CuoreUI.Controls.cuiTextBox();
            cuiLabel4 = new CuoreUI.Controls.cuiLabel();
            cuiLabel5 = new CuoreUI.Controls.cuiLabel();
            cuiLabel6 = new CuoreUI.Controls.cuiLabel();
            cuiPictureBox1 = new CuoreUI.Controls.cuiPictureBox();
            label2 = new Label();
            label1 = new Label();
            TxtContraseña2 = new CuoreUI.Controls.cuiTextBox();
            cuiLabel3 = new CuoreUI.Controls.cuiLabel();
            SuspendLayout();
            // 
            // cuiLabel1
            // 
            cuiLabel1.Anchor = AnchorStyles.None;
            cuiLabel1.Content = "Nombre\\ de\\ usuario";
            cuiLabel1.Font = new Font("Segoe UI", 10F);
            cuiLabel1.HorizontalAlignment = StringAlignment.Center;
            cuiLabel1.Location = new Point(387, 221);
            cuiLabel1.Margin = new Padding(4, 3, 4, 3);
            cuiLabel1.Name = "cuiLabel1";
            cuiLabel1.Size = new Size(125, 18);
            cuiLabel1.TabIndex = 0;
            cuiLabel1.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiLabel2
            // 
            cuiLabel2.Anchor = AnchorStyles.None;
            cuiLabel2.Content = "Contraseña";
            cuiLabel2.Font = new Font("Segoe UI", 10F);
            cuiLabel2.HorizontalAlignment = StringAlignment.Center;
            cuiLabel2.Location = new Point(387, 311);
            cuiLabel2.Margin = new Padding(4, 3, 4, 3);
            cuiLabel2.Name = "cuiLabel2";
            cuiLabel2.Size = new Size(80, 18);
            cuiLabel2.TabIndex = 1;
            cuiLabel2.VerticalAlignment = StringAlignment.Near;
            // 
            // btnRegister
            // 
            btnRegister.Anchor = AnchorStyles.None;
            btnRegister.CheckButton = false;
            btnRegister.Checked = false;
            btnRegister.CheckedBackground = Color.FromArgb(255, 106, 0);
            btnRegister.CheckedForeColor = Color.White;
            btnRegister.CheckedImageTint = Color.White;
            btnRegister.CheckedOutline = Color.FromArgb(255, 106, 0);
            btnRegister.Content = "Registrarse";
            btnRegister.DialogResult = DialogResult.None;
            btnRegister.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnRegister.ForeColor = Color.White;
            btnRegister.HoverBackground = Color.FromArgb(20, 61, 118);
            btnRegister.HoverForeColor = Color.White;
            btnRegister.HoverImageTint = Color.White;
            btnRegister.HoverOutline = Color.FromArgb(32, 128, 128, 128);
            btnRegister.Image = null;
            btnRegister.ImageAutoCenter = true;
            btnRegister.ImageExpand = new Point(0, 0);
            btnRegister.ImageOffset = new Point(0, 0);
            btnRegister.Location = new Point(387, 485);
            btnRegister.Name = "btnRegister";
            btnRegister.NormalBackground = Color.RoyalBlue;
            btnRegister.NormalForeColor = Color.White;
            btnRegister.NormalImageTint = Color.White;
            btnRegister.NormalOutline = Color.FromArgb(64, 128, 128, 128);
            btnRegister.OutlineThickness = 1F;
            btnRegister.PressedBackground = Color.WhiteSmoke;
            btnRegister.PressedForeColor = Color.FromArgb(32, 32, 32);
            btnRegister.PressedImageTint = Color.White;
            btnRegister.PressedOutline = Color.FromArgb(64, 128, 128, 128);
            btnRegister.Rounding = new Padding(8);
            btnRegister.Size = new Size(402, 45);
            btnRegister.TabIndex = 2;
            btnRegister.TextAlignment = StringAlignment.Center;
            btnRegister.TextOffset = new Point(0, 0);
            btnRegister.Click += btnRegister_Click;
            // 
            // TxtUsuario
            // 
            TxtUsuario.Anchor = AnchorStyles.None;
            TxtUsuario.BackgroundColor = Color.White;
            TxtUsuario.Content = "";
            TxtUsuario.FocusBackgroundColor = Color.White;
            TxtUsuario.FocusImageTint = Color.White;
            TxtUsuario.FocusOutlineColor = Color.FromArgb(255, 106, 0);
            TxtUsuario.Font = new Font("Microsoft Sans Serif", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtUsuario.ForeColor = Color.Gray;
            TxtUsuario.Image = Properties.Resources.user;
            TxtUsuario.ImageExpand = new Point(1, 1);
            TxtUsuario.ImageOffset = new Point(0, 0);
            TxtUsuario.Location = new Point(387, 246);
            TxtUsuario.Margin = new Padding(4);
            TxtUsuario.Multiline = false;
            TxtUsuario.Name = "TxtUsuario";
            TxtUsuario.NormalImageTint = Color.White;
            TxtUsuario.OutlineColor = Color.FromArgb(128, 128, 128, 128);
            TxtUsuario.Padding = new Padding(35, 12, 35, 0);
            TxtUsuario.PasswordChar = false;
            TxtUsuario.PlaceholderColor = SystemColors.ScrollBar;
            TxtUsuario.PlaceholderText = "Usuario";
            TxtUsuario.Rounding = new Padding(8);
            TxtUsuario.Size = new Size(402, 39);
            TxtUsuario.TabIndex = 3;
            TxtUsuario.TextOffset = new Size(20, 0);
            TxtUsuario.UnderlinedStyle = true;
            // 
            // TxtContraseña
            // 
            TxtContraseña.Anchor = AnchorStyles.None;
            TxtContraseña.BackgroundColor = Color.White;
            TxtContraseña.Content = "";
            TxtContraseña.FocusBackgroundColor = Color.White;
            TxtContraseña.FocusImageTint = Color.White;
            TxtContraseña.FocusOutlineColor = Color.FromArgb(255, 106, 0);
            TxtContraseña.Font = new Font("Microsoft Sans Serif", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtContraseña.ForeColor = Color.Gray;
            TxtContraseña.Image = Properties.Resources.lock_keyhole;
            TxtContraseña.ImageExpand = new Point(0, 0);
            TxtContraseña.ImageOffset = new Point(0, 0);
            TxtContraseña.Location = new Point(387, 336);
            TxtContraseña.Margin = new Padding(4);
            TxtContraseña.Multiline = false;
            TxtContraseña.Name = "TxtContraseña";
            TxtContraseña.NormalImageTint = Color.White;
            TxtContraseña.OutlineColor = Color.FromArgb(128, 128, 128, 128);
            TxtContraseña.Padding = new Padding(35, 12, 35, 0);
            TxtContraseña.PasswordChar = true;
            TxtContraseña.PlaceholderColor = SystemColors.WindowFrame;
            TxtContraseña.PlaceholderText = "**********";
            TxtContraseña.Rounding = new Padding(8);
            TxtContraseña.Size = new Size(402, 39);
            TxtContraseña.TabIndex = 4;
            TxtContraseña.TextOffset = new Size(20, 0);
            TxtContraseña.UnderlinedStyle = true;
            // 
            // cuiLabel4
            // 
            cuiLabel4.Anchor = AnchorStyles.None;
            cuiLabel4.Content = "Gestión\\ de\\ Tareas\\ Simplificada";
            cuiLabel4.Font = new Font("Segoe UI", 10F);
            cuiLabel4.HorizontalAlignment = StringAlignment.Center;
            cuiLabel4.Location = new Point(509, 172);
            cuiLabel4.Margin = new Padding(4, 3, 4, 3);
            cuiLabel4.Name = "cuiLabel4";
            cuiLabel4.Size = new Size(190, 18);
            cuiLabel4.TabIndex = 7;
            cuiLabel4.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiLabel5
            // 
            cuiLabel5.Anchor = AnchorStyles.None;
            cuiLabel5.Content = "Ya\\ tiene\\ una\\ cuenta\\?";
            cuiLabel5.Font = new Font("Segoe UI", 10F);
            cuiLabel5.HorizontalAlignment = StringAlignment.Near;
            cuiLabel5.Location = new Point(387, 549);
            cuiLabel5.Margin = new Padding(4, 3, 4, 3);
            cuiLabel5.Name = "cuiLabel5";
            cuiLabel5.Size = new Size(135, 18);
            cuiLabel5.TabIndex = 8;
            cuiLabel5.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiLabel6
            // 
            cuiLabel6.Anchor = AnchorStyles.None;
            cuiLabel6.Content = "Iniciar\\ sesión";
            cuiLabel6.Cursor = Cursors.Hand;
            cuiLabel6.Font = new Font("Segoe UI", 9.75F, FontStyle.Underline, GraphicsUnit.Point, 0);
            cuiLabel6.HorizontalAlignment = StringAlignment.Near;
            cuiLabel6.Location = new Point(516, 549);
            cuiLabel6.Margin = new Padding(4, 3, 4, 3);
            cuiLabel6.Name = "cuiLabel6";
            cuiLabel6.Size = new Size(85, 18);
            cuiLabel6.TabIndex = 9;
            cuiLabel6.VerticalAlignment = StringAlignment.Near;
            cuiLabel6.Click += cuiLabel6_Click;
            // 
            // cuiPictureBox1
            // 
            cuiPictureBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cuiPictureBox1.BackColor = Color.Transparent;
            cuiPictureBox1.Content = Properties.Resources.LogoTaskFlow__1_;
            cuiPictureBox1.ImageTint = Color.White;
            cuiPictureBox1.Location = new Point(1101, 614);
            cuiPictureBox1.Margin = new Padding(4, 3, 4, 3);
            cuiPictureBox1.Name = "cuiPictureBox1";
            cuiPictureBox1.OutlineThickness = 1F;
            cuiPictureBox1.PanelOutlineColor = Color.Empty;
            cuiPictureBox1.Rotation = 0;
            cuiPictureBox1.Rounding = new Padding(8);
            cuiPictureBox1.Size = new Size(70, 70);
            cuiPictureBox1.TabIndex = 14;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(38, 177, 134);
            label2.ImageAlign = ContentAlignment.MiddleRight;
            label2.Location = new Point(591, 126);
            label2.Name = "label2";
            label2.Size = new Size(96, 46);
            label2.TabIndex = 16;
            label2.Text = "Flow";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(20, 61, 118);
            label1.Location = new Point(515, 126);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(89, 46);
            label1.TabIndex = 15;
            label1.Text = "Task";
            label1.TextAlign = ContentAlignment.MiddleRight;
            label1.UseMnemonic = false;
            // 
            // TxtContraseña2
            // 
            TxtContraseña2.Anchor = AnchorStyles.None;
            TxtContraseña2.BackgroundColor = Color.White;
            TxtContraseña2.Content = "";
            TxtContraseña2.FocusBackgroundColor = Color.White;
            TxtContraseña2.FocusImageTint = Color.White;
            TxtContraseña2.FocusOutlineColor = Color.FromArgb(255, 106, 0);
            TxtContraseña2.Font = new Font("Microsoft Sans Serif", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtContraseña2.ForeColor = Color.Gray;
            TxtContraseña2.Image = Properties.Resources.lock_keyhole;
            TxtContraseña2.ImageExpand = new Point(0, 0);
            TxtContraseña2.ImageOffset = new Point(0, 0);
            TxtContraseña2.Location = new Point(387, 427);
            TxtContraseña2.Margin = new Padding(4);
            TxtContraseña2.Multiline = false;
            TxtContraseña2.Name = "TxtContraseña2";
            TxtContraseña2.NormalImageTint = Color.White;
            TxtContraseña2.OutlineColor = Color.FromArgb(128, 128, 128, 128);
            TxtContraseña2.Padding = new Padding(35, 12, 35, 0);
            TxtContraseña2.PasswordChar = true;
            TxtContraseña2.PlaceholderColor = SystemColors.WindowFrame;
            TxtContraseña2.PlaceholderText = "**********";
            TxtContraseña2.Rounding = new Padding(8);
            TxtContraseña2.Size = new Size(402, 39);
            TxtContraseña2.TabIndex = 18;
            TxtContraseña2.TextOffset = new Size(20, 0);
            TxtContraseña2.UnderlinedStyle = true;
            // 
            // cuiLabel3
            // 
            cuiLabel3.Anchor = AnchorStyles.None;
            cuiLabel3.Content = "Repetir\\ Contraseña";
            cuiLabel3.Font = new Font("Segoe UI", 10F);
            cuiLabel3.HorizontalAlignment = StringAlignment.Near;
            cuiLabel3.Location = new Point(387, 402);
            cuiLabel3.Margin = new Padding(4, 3, 4, 3);
            cuiLabel3.Name = "cuiLabel3";
            cuiLabel3.Size = new Size(171, 18);
            cuiLabel3.TabIndex = 17;
            cuiLabel3.VerticalAlignment = StringAlignment.Near;
            // 
            // Register
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1184, 696);
            Controls.Add(TxtContraseña2);
            Controls.Add(cuiLabel3);
            Controls.Add(cuiPictureBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cuiLabel6);
            Controls.Add(cuiLabel5);
            Controls.Add(cuiLabel4);
            Controls.Add(TxtContraseña);
            Controls.Add(TxtUsuario);
            Controls.Add(btnRegister);
            Controls.Add(cuiLabel2);
            Controls.Add(cuiLabel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " TaskFlow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CuoreUI.Controls.cuiLabel cuiLabel1;
        private CuoreUI.Controls.cuiLabel cuiLabel2;
        private CuoreUI.Controls.cuiButton btnRegister;
        private CuoreUI.Controls.cuiTextBox TxtUsuario;
        private CuoreUI.Controls.cuiTextBox TxtContraseña;
        private CuoreUI.Controls.cuiLabel cuiLabel4;
        private CuoreUI.Controls.cuiLabel cuiLabel5;
        private CuoreUI.Controls.cuiLabel cuiLabel6;
        private CuoreUI.Controls.cuiPictureBox cuiPictureBox1;
        private Label label2;
        private Label label1;
        private CuoreUI.Controls.cuiTextBox TxtContraseña2;
        private CuoreUI.Controls.cuiLabel cuiLabel3;
    }
}
