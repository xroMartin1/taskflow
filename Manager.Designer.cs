namespace TaskFlow
{
    partial class Manager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Manager));
            panelHeader = new CuoreUI.Controls.cuiPanel();
            BtnCerrarSesion = new CuoreUI.Controls.cuiButton();
            cuiPictureBox1 = new CuoreUI.Controls.cuiPictureBox();
            label2 = new Label();
            label1 = new Label();
            lblUsuario = new CuoreUI.Controls.cuiLabel();
            panelMenu = new CuoreUI.Controls.cuiPanel();
            btnReports = new CuoreUI.Controls.cuiButton();
            btnProjects = new CuoreUI.Controls.cuiButton();
            btnTask = new CuoreUI.Controls.cuiButton();
            btnDashboard = new CuoreUI.Controls.cuiButton();
            panelContent = new CuoreUI.Controls.cuiPanel();
            panelHeader.SuspendLayout();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelHeader.Controls.Add(BtnCerrarSesion);
            panelHeader.Controls.Add(cuiPictureBox1);
            panelHeader.Controls.Add(label2);
            panelHeader.Controls.Add(label1);
            panelHeader.Controls.Add(lblUsuario);
            panelHeader.Location = new Point(0, 45);
            panelHeader.Name = "panelHeader";
            panelHeader.OutlineThickness = 0.1F;
            panelHeader.PanelColor = Color.White;
            panelHeader.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            panelHeader.Rounding = new Padding(0);
            panelHeader.Size = new Size(1184, 85);
            panelHeader.TabIndex = 0;
            // 
            // BtnCerrarSesion
            // 
            BtnCerrarSesion.CheckButton = false;
            BtnCerrarSesion.Checked = false;
            BtnCerrarSesion.CheckedBackground = Color.FromArgb(255, 106, 0);
            BtnCerrarSesion.CheckedForeColor = Color.White;
            BtnCerrarSesion.CheckedImageTint = Color.White;
            BtnCerrarSesion.CheckedOutline = Color.FromArgb(255, 106, 0);
            BtnCerrarSesion.Content = "Cerrar Sesión";
            BtnCerrarSesion.DialogResult = DialogResult.None;
            BtnCerrarSesion.Font = new Font("Microsoft Sans Serif", 9.75F);
            BtnCerrarSesion.ForeColor = Color.Black;
            BtnCerrarSesion.HoverBackground = Color.White;
            BtnCerrarSesion.HoverForeColor = Color.Black;
            BtnCerrarSesion.HoverImageTint = Color.White;
            BtnCerrarSesion.HoverOutline = Color.FromArgb(32, 128, 128, 128);
            BtnCerrarSesion.Image = null;
            BtnCerrarSesion.ImageAutoCenter = true;
            BtnCerrarSesion.ImageExpand = new Point(0, 0);
            BtnCerrarSesion.ImageOffset = new Point(0, 0);
            BtnCerrarSesion.Location = new Point(1061, 27);
            BtnCerrarSesion.Name = "BtnCerrarSesion";
            BtnCerrarSesion.NormalBackground = Color.White;
            BtnCerrarSesion.NormalForeColor = Color.Black;
            BtnCerrarSesion.NormalImageTint = Color.White;
            BtnCerrarSesion.NormalOutline = Color.FromArgb(64, 128, 128, 128);
            BtnCerrarSesion.OutlineThickness = 1F;
            BtnCerrarSesion.PressedBackground = Color.WhiteSmoke;
            BtnCerrarSesion.PressedForeColor = Color.FromArgb(32, 32, 32);
            BtnCerrarSesion.PressedImageTint = Color.White;
            BtnCerrarSesion.PressedOutline = Color.FromArgb(64, 128, 128, 128);
            BtnCerrarSesion.Rounding = new Padding(8);
            BtnCerrarSesion.Size = new Size(103, 34);
            BtnCerrarSesion.TabIndex = 14;
            BtnCerrarSesion.TextAlignment = StringAlignment.Center;
            BtnCerrarSesion.TextOffset = new Point(0, 0);
            BtnCerrarSesion.Click += BtnCerrarSesion_Click;
            // 
            // cuiPictureBox1
            // 
            cuiPictureBox1.BackColor = Color.Transparent;
            cuiPictureBox1.Content = Properties.Resources.LogoTaskFlow__1_;
            cuiPictureBox1.ImageTint = Color.White;
            cuiPictureBox1.Location = new Point(8, 7);
            cuiPictureBox1.Margin = new Padding(4, 3, 4, 3);
            cuiPictureBox1.Name = "cuiPictureBox1";
            cuiPictureBox1.OutlineThickness = 1F;
            cuiPictureBox1.PanelOutlineColor = Color.Empty;
            cuiPictureBox1.Rotation = 0;
            cuiPictureBox1.Rounding = new Padding(8);
            cuiPictureBox1.Size = new Size(70, 70);
            cuiPictureBox1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(38, 177, 134);
            label2.ImageAlign = ContentAlignment.MiddleRight;
            label2.Location = new Point(154, 17);
            label2.Name = "label2";
            label2.Size = new Size(96, 46);
            label2.TabIndex = 13;
            label2.Text = "Flow";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(20, 61, 118);
            label1.Location = new Point(76, 17);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(89, 46);
            label1.TabIndex = 12;
            label1.Text = "Task";
            label1.TextAlign = ContentAlignment.MiddleRight;
            label1.UseMnemonic = false;
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.BackColor = Color.Transparent;
            lblUsuario.Content = "Bienvenido,\\ Admin";
            lblUsuario.Font = new Font("Segoe UI", 12F);
            lblUsuario.HorizontalAlignment = StringAlignment.Far;
            lblUsuario.Location = new Point(770, 33);
            lblUsuario.Margin = new Padding(4, 3, 4, 3);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(278, 24);
            lblUsuario.TabIndex = 10;
            lblUsuario.VerticalAlignment = StringAlignment.Near;
            // 
            // panelMenu
            // 
            panelMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelMenu.Controls.Add(btnReports);
            panelMenu.Controls.Add(btnProjects);
            panelMenu.Controls.Add(btnTask);
            panelMenu.Controls.Add(btnDashboard);
            panelMenu.Location = new Point(0, 130);
            panelMenu.Name = "panelMenu";
            panelMenu.OutlineThickness = 0.1F;
            panelMenu.PanelColor = Color.White;
            panelMenu.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            panelMenu.Rounding = new Padding(0);
            panelMenu.Size = new Size(193, 613);
            panelMenu.TabIndex = 1;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.Transparent;
            btnReports.CheckButton = false;
            btnReports.Checked = false;
            btnReports.CheckedBackground = Color.Transparent;
            btnReports.CheckedForeColor = Color.Black;
            btnReports.CheckedImageTint = Color.White;
            btnReports.CheckedOutline = Color.Transparent;
            btnReports.Content = "Reportes";
            btnReports.DialogResult = DialogResult.None;
            btnReports.Font = new Font("Segoe UI", 14F);
            btnReports.ForeColor = SystemColors.ControlText;
            btnReports.HoverBackground = Color.Transparent;
            btnReports.HoverForeColor = Color.MediumBlue;
            btnReports.HoverImageTint = Color.White;
            btnReports.HoverOutline = Color.Transparent;
            btnReports.Image = Properties.Resources.chart_column_big;
            btnReports.ImageAutoCenter = false;
            btnReports.ImageExpand = new Point(0, 0);
            btnReports.ImageOffset = new Point(25, -1);
            btnReports.Location = new Point(0, 171);
            btnReports.Name = "btnReports";
            btnReports.NormalBackground = Color.Transparent;
            btnReports.NormalForeColor = SystemColors.ControlText;
            btnReports.NormalImageTint = Color.White;
            btnReports.NormalOutline = Color.Transparent;
            btnReports.OutlineThickness = 1F;
            btnReports.PressedBackground = Color.Transparent;
            btnReports.PressedForeColor = Color.Black;
            btnReports.PressedImageTint = Color.White;
            btnReports.PressedOutline = Color.Transparent;
            btnReports.Rounding = new Padding(0);
            btnReports.Size = new Size(250, 45);
            btnReports.TabIndex = 3;
            btnReports.TextAlignment = StringAlignment.Near;
            btnReports.TextOffset = new Point(30, 0);
            btnReports.Click += btnReports_Click;
            // 
            // btnProjects
            // 
            btnProjects.BackColor = Color.Transparent;
            btnProjects.CheckButton = false;
            btnProjects.Checked = false;
            btnProjects.CheckedBackground = Color.Transparent;
            btnProjects.CheckedForeColor = Color.Black;
            btnProjects.CheckedImageTint = Color.White;
            btnProjects.CheckedOutline = Color.Transparent;
            btnProjects.Content = "Proyectos";
            btnProjects.DialogResult = DialogResult.None;
            btnProjects.Font = new Font("Segoe UI", 14F);
            btnProjects.ForeColor = SystemColors.ControlText;
            btnProjects.HoverBackground = Color.Transparent;
            btnProjects.HoverForeColor = Color.MediumBlue;
            btnProjects.HoverImageTint = Color.White;
            btnProjects.HoverOutline = Color.Transparent;
            btnProjects.Image = Properties.Resources.folder;
            btnProjects.ImageAutoCenter = false;
            btnProjects.ImageExpand = new Point(0, 0);
            btnProjects.ImageOffset = new Point(25, -1);
            btnProjects.Location = new Point(0, 120);
            btnProjects.Name = "btnProjects";
            btnProjects.NormalBackground = Color.Transparent;
            btnProjects.NormalForeColor = SystemColors.ControlText;
            btnProjects.NormalImageTint = Color.White;
            btnProjects.NormalOutline = Color.Transparent;
            btnProjects.OutlineThickness = 1F;
            btnProjects.PressedBackground = Color.Transparent;
            btnProjects.PressedForeColor = Color.Black;
            btnProjects.PressedImageTint = Color.White;
            btnProjects.PressedOutline = Color.Transparent;
            btnProjects.Rounding = new Padding(0);
            btnProjects.Size = new Size(250, 45);
            btnProjects.TabIndex = 2;
            btnProjects.TextAlignment = StringAlignment.Near;
            btnProjects.TextOffset = new Point(30, 0);
            btnProjects.Click += btnProjects_Click;
            // 
            // btnTask
            // 
            btnTask.BackColor = Color.Transparent;
            btnTask.CheckButton = false;
            btnTask.Checked = false;
            btnTask.CheckedBackground = Color.Transparent;
            btnTask.CheckedForeColor = Color.Black;
            btnTask.CheckedImageTint = Color.White;
            btnTask.CheckedOutline = Color.Transparent;
            btnTask.Content = "Tareas";
            btnTask.DialogResult = DialogResult.None;
            btnTask.Font = new Font("Segoe UI", 14F);
            btnTask.ForeColor = SystemColors.ControlText;
            btnTask.HoverBackground = Color.Transparent;
            btnTask.HoverForeColor = Color.MediumBlue;
            btnTask.HoverImageTint = Color.White;
            btnTask.HoverOutline = Color.Transparent;
            btnTask.Image = Properties.Resources.clipboard_check;
            btnTask.ImageAutoCenter = false;
            btnTask.ImageExpand = new Point(0, 0);
            btnTask.ImageOffset = new Point(25, -1);
            btnTask.Location = new Point(0, 69);
            btnTask.Name = "btnTask";
            btnTask.NormalBackground = Color.Transparent;
            btnTask.NormalForeColor = SystemColors.ControlText;
            btnTask.NormalImageTint = Color.White;
            btnTask.NormalOutline = Color.Transparent;
            btnTask.OutlineThickness = 1F;
            btnTask.PressedBackground = Color.Transparent;
            btnTask.PressedForeColor = Color.Black;
            btnTask.PressedImageTint = Color.White;
            btnTask.PressedOutline = Color.Transparent;
            btnTask.Rounding = new Padding(0);
            btnTask.Size = new Size(250, 45);
            btnTask.TabIndex = 1;
            btnTask.TextAlignment = StringAlignment.Near;
            btnTask.TextOffset = new Point(30, 0);
            btnTask.Click += btnTask_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.Transparent;
            btnDashboard.CheckButton = false;
            btnDashboard.Checked = true;
            btnDashboard.CheckedBackground = Color.Transparent;
            btnDashboard.CheckedForeColor = Color.Black;
            btnDashboard.CheckedImageTint = Color.White;
            btnDashboard.CheckedOutline = Color.Transparent;
            btnDashboard.Content = "Dashboard";
            btnDashboard.DialogResult = DialogResult.None;
            btnDashboard.Font = new Font("Segoe UI", 14F);
            btnDashboard.ForeColor = SystemColors.ControlText;
            btnDashboard.HoverBackground = Color.Transparent;
            btnDashboard.HoverForeColor = Color.MediumBlue;
            btnDashboard.HoverImageTint = Color.Black;
            btnDashboard.HoverOutline = Color.Transparent;
            btnDashboard.Image = Properties.Resources.user;
            btnDashboard.ImageAutoCenter = false;
            btnDashboard.ImageExpand = new Point(0, 0);
            btnDashboard.ImageOffset = new Point(25, -1);
            btnDashboard.Location = new Point(0, 18);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.NormalBackground = Color.Transparent;
            btnDashboard.NormalForeColor = SystemColors.ControlText;
            btnDashboard.NormalImageTint = Color.White;
            btnDashboard.NormalOutline = Color.Transparent;
            btnDashboard.OutlineThickness = 1F;
            btnDashboard.PressedBackground = Color.Transparent;
            btnDashboard.PressedForeColor = Color.Black;
            btnDashboard.PressedImageTint = Color.White;
            btnDashboard.PressedOutline = Color.Transparent;
            btnDashboard.Rounding = new Padding(0);
            btnDashboard.Size = new Size(250, 45);
            btnDashboard.TabIndex = 0;
            btnDashboard.TextAlignment = StringAlignment.Near;
            btnDashboard.TextOffset = new Point(30, 0);
            btnDashboard.Click += btnDashboard_Click;
            // 
            // panelContent
            // 
            panelContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelContent.Location = new Point(193, 130);
            panelContent.Name = "panelContent";
            panelContent.OutlineThickness = 0.1F;
            panelContent.PanelColor = Color.White;
            panelContent.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            panelContent.Rounding = new Padding(0);
            panelContent.Size = new Size(991, 613);
            panelContent.TabIndex = 2;
            // 
            // Manager
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1184, 743);
            Controls.Add(panelContent);
            Controls.Add(panelMenu);
            Controls.Add(panelHeader);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Manager";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " TaskFlow";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiPanel panelHeader;
        private CuoreUI.Controls.cuiPanel panelMenu;
        private CuoreUI.Controls.cuiPanel panelContent;
        private CuoreUI.Controls.cuiLabel lblUsuario;
        private CuoreUI.Controls.cuiButton btnDashboard;
        private CuoreUI.Controls.cuiButton btnProjects;
        private CuoreUI.Controls.cuiButton btnTask;
        private CuoreUI.Controls.cuiButton btnReports;
        private Label label1;
        private Label label2;
        private CuoreUI.Controls.cuiPictureBox cuiPictureBox1;
        private CuoreUI.Controls.cuiButton BtnCerrarSesion;
    }
}