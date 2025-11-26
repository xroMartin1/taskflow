namespace TaskFlow.User_Controls
{
    partial class UcProyects
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            btnCrearProyecto = new CuoreUI.Controls.cuiButton();
            flowLayoutPanel1 = new FlowLayoutPanel();
            cuiLabel1 = new CuoreUI.Controls.cuiLabel();
            SuspendLayout();
            // 
            // btnCrearProyecto
            // 
            btnCrearProyecto.Anchor = AnchorStyles.Right;
            btnCrearProyecto.CheckButton = false;
            btnCrearProyecto.Checked = false;
            btnCrearProyecto.CheckedBackground = Color.FromArgb(255, 106, 0);
            btnCrearProyecto.CheckedForeColor = Color.LightCyan;
            btnCrearProyecto.CheckedImageTint = Color.Wheat;
            btnCrearProyecto.CheckedOutline = Color.FromArgb(255, 106, 0);
            btnCrearProyecto.Content = "Nuevo Proyecto";
            btnCrearProyecto.DialogResult = DialogResult.None;
            btnCrearProyecto.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btnCrearProyecto.ForeColor = Color.White;
            btnCrearProyecto.HoverBackground = Color.White;
            btnCrearProyecto.HoverForeColor = Color.Black;
            btnCrearProyecto.HoverImageTint = Color.White;
            btnCrearProyecto.HoverOutline = Color.FromArgb(32, 128, 128, 128);
            btnCrearProyecto.Image = Properties.Resources.plus;
            btnCrearProyecto.ImageAutoCenter = true;
            btnCrearProyecto.ImageExpand = new Point(2, 2);
            btnCrearProyecto.ImageOffset = new Point(0, 0);
            btnCrearProyecto.Location = new Point(817, 10);
            btnCrearProyecto.Name = "btnCrearProyecto";
            btnCrearProyecto.NormalBackground = Color.FromArgb(37, 99, 235);
            btnCrearProyecto.NormalForeColor = Color.White;
            btnCrearProyecto.NormalImageTint = Color.White;
            btnCrearProyecto.NormalOutline = Color.FromArgb(64, 128, 128, 128);
            btnCrearProyecto.OutlineThickness = 1F;
            btnCrearProyecto.PressedBackground = Color.WhiteSmoke;
            btnCrearProyecto.PressedForeColor = Color.FromArgb(32, 32, 32);
            btnCrearProyecto.PressedImageTint = Color.White;
            btnCrearProyecto.PressedOutline = Color.FromArgb(64, 128, 128, 128);
            btnCrearProyecto.Rounding = new Padding(8);
            btnCrearProyecto.Size = new Size(153, 41);
            btnCrearProyecto.TabIndex = 1;
            btnCrearProyecto.TextAlignment = StringAlignment.Center;
            btnCrearProyecto.TextOffset = new Point(0, 0);
            btnCrearProyecto.Click += btnCrearProyecto_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.None;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(3, 86);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(985, 522);
            flowLayoutPanel1.TabIndex = 2;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // cuiLabel1
            // 
            cuiLabel1.Content = "Mis\\ Proyectos";
            cuiLabel1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            cuiLabel1.HorizontalAlignment = StringAlignment.Center;
            cuiLabel1.Location = new Point(4, 15);
            cuiLabel1.Margin = new Padding(4, 3, 4, 3);
            cuiLabel1.MaximumSize = new Size(250, 70);
            cuiLabel1.Name = "cuiLabel1";
            cuiLabel1.Size = new Size(203, 40);
            cuiLabel1.TabIndex = 3;
            cuiLabel1.VerticalAlignment = StringAlignment.Near;
            // 
            // UcProyects
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(cuiLabel1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(btnCrearProyecto);
            Name = "UcProyects";
            Size = new Size(991, 611);
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiButton btnCrearProyecto;
        private FlowLayoutPanel flowLayoutPanel1;
        private CuoreUI.Controls.cuiLabel cuiLabel1;
    }
}
