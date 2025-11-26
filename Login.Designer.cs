namespace TaskFlow
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            cuiLabel1 = new CuoreUI.Controls.cuiLabel();
            cuiLabel2 = new CuoreUI.Controls.cuiLabel();
            btnLogin = new CuoreUI.Controls.cuiButton();
            TxtUsuario = new CuoreUI.Controls.cuiTextBox();
            TxtContraseña = new CuoreUI.Controls.cuiTextBox();
            cuiLabel4 = new CuoreUI.Controls.cuiLabel();
            cuiLabel5 = new CuoreUI.Controls.cuiLabel();
            cuiLabel6 = new CuoreUI.Controls.cuiLabel();
            linkLabel1 = new LinkLabel();
            cuiPictureBox1 = new CuoreUI.Controls.cuiPictureBox();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // cuiLabel1
            // 
            cuiLabel1.Content = "Nombre\\ de\\ usuario";
            cuiLabel1.Font = new Font("Segoe UI", 10F);
            cuiLabel1.HorizontalAlignment = StringAlignment.Center;
            cuiLabel1.Location = new Point(387, 288);
            cuiLabel1.Margin = new Padding(4, 3, 4, 3);
            cuiLabel1.Name = "cuiLabel1";
            cuiLabel1.Size = new Size(125, 18);
            cuiLabel1.TabIndex = 0;
            cuiLabel1.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiLabel2
            // 
            cuiLabel2.Content = "Contraseña";
            cuiLabel2.Font = new Font("Segoe UI", 10F);
            cuiLabel2.HorizontalAlignment = StringAlignment.Center;
            cuiLabel2.Location = new Point(387, 378);
            cuiLabel2.Margin = new Padding(4, 3, 4, 3);
            cuiLabel2.Name = "cuiLabel2";
            cuiLabel2.Size = new Size(80, 18);
            cuiLabel2.TabIndex = 1;
            cuiLabel2.VerticalAlignment = StringAlignment.Near;
            // 
            // btnLogin
            // 
            btnLogin.CheckButton = false;
            btnLogin.Checked = false;
            btnLogin.CheckedBackground = Color.FromArgb(255, 106, 0);
            btnLogin.CheckedForeColor = Color.White;
            btnLogin.CheckedImageTint = Color.White;
            btnLogin.CheckedOutline = Color.FromArgb(255, 106, 0);
            btnLogin.Content = "Iniciar Sesión";
            btnLogin.DialogResult = DialogResult.None;
            btnLogin.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnLogin.ForeColor = Color.White;
            btnLogin.HoverBackground = Color.FromArgb(20, 61, 118);
            btnLogin.HoverForeColor = Color.White;
            btnLogin.HoverImageTint = Color.White;
            btnLogin.HoverOutline = Color.FromArgb(32, 128, 128, 128);
            btnLogin.Image = null;
            btnLogin.ImageAutoCenter = true;
            btnLogin.ImageExpand = new Point(0, 0);
            btnLogin.ImageOffset = new Point(0, 0);
            btnLogin.Location = new Point(387, 457);
            btnLogin.Name = "btnLogin";
            btnLogin.NormalBackground = Color.RoyalBlue;
            btnLogin.NormalForeColor = Color.White;
            btnLogin.NormalImageTint = Color.White;
            btnLogin.NormalOutline = Color.FromArgb(64, 128, 128, 128);
            btnLogin.OutlineThickness = 1F;
            btnLogin.PressedBackground = Color.WhiteSmoke;
            btnLogin.PressedForeColor = Color.FromArgb(32, 32, 32);
            btnLogin.PressedImageTint = Color.White;
            btnLogin.PressedOutline = Color.FromArgb(64, 128, 128, 128);
            btnLogin.Rounding = new Padding(8);
            btnLogin.Size = new Size(402, 45);
            btnLogin.TabIndex = 2;
            btnLogin.TextAlignment = StringAlignment.Center;
            btnLogin.TextOffset = new Point(0, 0);
            btnLogin.Click += btnLogin_Click;
            // 
            // TxtUsuario
            // 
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
            TxtUsuario.Location = new Point(387, 313);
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
            TxtUsuario.ContentChanged += TxtUsuario_ContentChanged;
            // 
            // TxtContraseña
            // 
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
            TxtContraseña.Location = new Point(387, 403);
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
            TxtContraseña.ContentChanged += TxtContraseña_ContentChanged;
            // 
            // cuiLabel4
            // 
            cuiLabel4.Content = "Gestión\\ de\\ Tareas\\ Simplificada";
            cuiLabel4.Font = new Font("Segoe UI", 10F);
            cuiLabel4.HorizontalAlignment = StringAlignment.Center;
            cuiLabel4.Location = new Point(509, 239);
            cuiLabel4.Margin = new Padding(4, 3, 4, 3);
            cuiLabel4.Name = "cuiLabel4";
            cuiLabel4.Size = new Size(190, 18);
            cuiLabel4.TabIndex = 7;
            cuiLabel4.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiLabel5
            // 
            cuiLabel5.Content = "Aún\\ no\\ tiene\\ una\\ cuenta\\?";
            cuiLabel5.Font = new Font("Segoe UI", 10F);
            cuiLabel5.HorizontalAlignment = StringAlignment.Center;
            cuiLabel5.Location = new Point(387, 521);
            cuiLabel5.Margin = new Padding(4, 3, 4, 3);
            cuiLabel5.Name = "cuiLabel5";
            cuiLabel5.Size = new Size(163, 18);
            cuiLabel5.TabIndex = 8;
            cuiLabel5.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiLabel6
            // 
            cuiLabel6.Content = "Registrese\\ ahora!";
            cuiLabel6.Cursor = Cursors.Hand;
            cuiLabel6.Font = new Font("Segoe UI", 9.75F, FontStyle.Underline, GraphicsUnit.Point, 0);
            cuiLabel6.HorizontalAlignment = StringAlignment.Center;
            cuiLabel6.Location = new Point(549, 521);
            cuiLabel6.Margin = new Padding(4, 3, 4, 3);
            cuiLabel6.Name = "cuiLabel6";
            cuiLabel6.Size = new Size(109, 18);
            cuiLabel6.TabIndex = 9;
            cuiLabel6.VerticalAlignment = StringAlignment.Near;
            cuiLabel6.Click += cuiLabel6_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.DimGray;
            linkLabel1.AutoSize = true;
            linkLabel1.DisabledLinkColor = Color.Black;
            linkLabel1.Font = new Font("Segoe UI", 9.75F, FontStyle.Underline);
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(465, 427);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(0, 17);
            linkLabel1.TabIndex = 10;
            // 
            // cuiPictureBox1
            // 
            cuiPictureBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cuiPictureBox1.BackColor = Color.Transparent;
            cuiPictureBox1.Content = Properties.Resources.LogoTaskFlow__1_;
            cuiPictureBox1.ImageTint = Color.White;
            cuiPictureBox1.Location = new Point(1101, 659);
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
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(38, 177, 134);
            label2.ImageAlign = ContentAlignment.MiddleRight;
            label2.Location = new Point(591, 193);
            label2.Name = "label2";
            label2.Size = new Size(96, 46);
            label2.TabIndex = 16;
            label2.Text = "Flow";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(20, 61, 118);
            label1.Location = new Point(515, 193);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(89, 46);
            label1.TabIndex = 15;
            label1.Text = "Task";
            label1.TextAlign = ContentAlignment.MiddleRight;
            label1.UseMnemonic = false;
            // 
            // Login
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1184, 741);
            Controls.Add(cuiPictureBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(linkLabel1);
            Controls.Add(cuiLabel6);
            Controls.Add(cuiLabel5);
            Controls.Add(cuiLabel4);
            Controls.Add(TxtContraseña);
            Controls.Add(TxtUsuario);
            Controls.Add(btnLogin);
            Controls.Add(cuiLabel2);
            Controls.Add(cuiLabel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " TaskFlow";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CuoreUI.Controls.cuiLabel cuiLabel1;
        private CuoreUI.Controls.cuiLabel cuiLabel2;
        private CuoreUI.Controls.cuiButton btnLogin;
        private CuoreUI.Controls.cuiTextBox TxtUsuario;
        private CuoreUI.Controls.cuiTextBox TxtContraseña;
        private CuoreUI.Controls.cuiLabel cuiLabel4;
        private CuoreUI.Controls.cuiLabel cuiLabel5;
        private CuoreUI.Controls.cuiLabel cuiLabel6;
        private LinkLabel linkLabel1;
        private CuoreUI.Controls.cuiPictureBox cuiPictureBox1;
        private Label label2;
        private Label label1;
    }
}
