namespace TaskFlow.User_Controls
{
    partial class UcReports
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
            panel2 = new Panel();
            cuiPanel1 = new CuoreUI.Controls.cuiPanel();
            cuiLabel3 = new CuoreUI.Controls.cuiLabel();
            panel3 = new Panel();
            cuiPanel2 = new CuoreUI.Controls.cuiPanel();
            lblNumeroTotalCreadas = new Label();
            lblDescripcionPendientes = new CuoreUI.Controls.cuiLabel();
            cuiPanel3 = new CuoreUI.Controls.cuiPanel();
            lblNumeroCompletadas = new Label();
            lblDescripcionCompletadas = new CuoreUI.Controls.cuiLabel();
            cuiPanel4 = new CuoreUI.Controls.cuiPanel();
            lblNumeroCompletud = new Label();
            lblDescripcionVencer = new CuoreUI.Controls.cuiLabel();
            cuiPanel5 = new CuoreUI.Controls.cuiPanel();
            lblNumeroPromedioPorDia = new Label();
            lblDescripcionProyectos = new CuoreUI.Controls.cuiLabel();
            panel4 = new Panel();
            cuiPanel6 = new CuoreUI.Controls.cuiPanel();
            panelDistribucionPorEstado = new CuoreUI.Controls.cuiPanel();
            cuiLabel1 = new CuoreUI.Controls.cuiLabel();
            cuiPanel20 = new CuoreUI.Controls.cuiPanel();
            panelTareasPorProyecto = new CuoreUI.Controls.cuiPanel();
            cuiLabel5 = new CuoreUI.Controls.cuiLabel();
            panel5 = new Panel();
            cuiPanel7 = new CuoreUI.Controls.cuiPanel();
            panelProductividad = new CuoreUI.Controls.cuiPanel();
            cuiLabel2 = new CuoreUI.Controls.cuiLabel();
            panel2.SuspendLayout();
            cuiPanel1.SuspendLayout();
            panel3.SuspendLayout();
            cuiPanel2.SuspendLayout();
            cuiPanel3.SuspendLayout();
            cuiPanel4.SuspendLayout();
            cuiPanel5.SuspendLayout();
            panel4.SuspendLayout();
            cuiPanel6.SuspendLayout();
            cuiPanel20.SuspendLayout();
            panel5.SuspendLayout();
            cuiPanel7.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(cuiPanel1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(991, 88);
            panel2.TabIndex = 1;
            // 
            // cuiPanel1
            // 
            cuiPanel1.Controls.Add(cuiLabel3);
            cuiPanel1.Location = new Point(50, 21);
            cuiPanel1.Name = "cuiPanel1";
            cuiPanel1.OutlineThickness = 1F;
            cuiPanel1.PanelColor = Color.White;
            cuiPanel1.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel1.Rounding = new Padding(12);
            cuiPanel1.Size = new Size(878, 60);
            cuiPanel1.TabIndex = 5;
            // 
            // cuiLabel3
            // 
            cuiLabel3.BackColor = Color.Transparent;
            cuiLabel3.Content = "¿Cómo\\ van\\ tus\\ proyectos\\?";
            cuiLabel3.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            cuiLabel3.HorizontalAlignment = StringAlignment.Center;
            cuiLabel3.Location = new Point(7, 12);
            cuiLabel3.Margin = new Padding(4, 3, 4, 3);
            cuiLabel3.MaximumSize = new Size(500, 70);
            cuiLabel3.Name = "cuiLabel3";
            cuiLabel3.Size = new Size(349, 40);
            cuiLabel3.TabIndex = 6;
            cuiLabel3.VerticalAlignment = StringAlignment.Near;
            // 
            // panel3
            // 
            panel3.Controls.Add(cuiPanel2);
            panel3.Controls.Add(cuiPanel3);
            panel3.Controls.Add(cuiPanel4);
            panel3.Controls.Add(cuiPanel5);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 88);
            panel3.Name = "panel3";
            panel3.Size = new Size(991, 119);
            panel3.TabIndex = 2;
            // 
            // cuiPanel2
            // 
            cuiPanel2.Controls.Add(lblNumeroTotalCreadas);
            cuiPanel2.Controls.Add(lblDescripcionPendientes);
            cuiPanel2.Location = new Point(50, 6);
            cuiPanel2.Name = "cuiPanel2";
            cuiPanel2.OutlineThickness = 1F;
            cuiPanel2.PanelColor = Color.White;
            cuiPanel2.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel2.Rounding = new Padding(12);
            cuiPanel2.Size = new Size(215, 103);
            cuiPanel2.TabIndex = 3;
            // 
            // lblNumeroTotalCreadas
            // 
            lblNumeroTotalCreadas.AutoSize = true;
            lblNumeroTotalCreadas.BackColor = Color.Transparent;
            lblNumeroTotalCreadas.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroTotalCreadas.ForeColor = Color.RoyalBlue;
            lblNumeroTotalCreadas.Location = new Point(7, 21);
            lblNumeroTotalCreadas.Name = "lblNumeroTotalCreadas";
            lblNumeroTotalCreadas.Size = new Size(40, 47);
            lblNumeroTotalCreadas.TabIndex = 8;
            lblNumeroTotalCreadas.Text = "5";
            // 
            // lblDescripcionPendientes
            // 
            lblDescripcionPendientes.BackColor = Color.Transparent;
            lblDescripcionPendientes.Content = "Total\\ Creadas";
            lblDescripcionPendientes.Font = new Font("Segoe UI", 10F);
            lblDescripcionPendientes.HorizontalAlignment = StringAlignment.Near;
            lblDescripcionPendientes.Location = new Point(16, 63);
            lblDescripcionPendientes.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionPendientes.Name = "lblDescripcionPendientes";
            lblDescripcionPendientes.Size = new Size(112, 21);
            lblDescripcionPendientes.TabIndex = 0;
            lblDescripcionPendientes.VerticalAlignment = StringAlignment.Center;
            // 
            // cuiPanel3
            // 
            cuiPanel3.Controls.Add(lblNumeroCompletadas);
            cuiPanel3.Controls.Add(lblDescripcionCompletadas);
            cuiPanel3.Location = new Point(271, 6);
            cuiPanel3.Name = "cuiPanel3";
            cuiPanel3.OutlineThickness = 1F;
            cuiPanel3.PanelColor = Color.White;
            cuiPanel3.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel3.Rounding = new Padding(12);
            cuiPanel3.Size = new Size(215, 103);
            cuiPanel3.TabIndex = 4;
            // 
            // lblNumeroCompletadas
            // 
            lblNumeroCompletadas.AutoSize = true;
            lblNumeroCompletadas.BackColor = Color.Transparent;
            lblNumeroCompletadas.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroCompletadas.ForeColor = Color.Green;
            lblNumeroCompletadas.Location = new Point(6, 21);
            lblNumeroCompletadas.Name = "lblNumeroCompletadas";
            lblNumeroCompletadas.Size = new Size(40, 47);
            lblNumeroCompletadas.TabIndex = 7;
            lblNumeroCompletadas.Text = "5";
            // 
            // lblDescripcionCompletadas
            // 
            lblDescripcionCompletadas.BackColor = Color.Transparent;
            lblDescripcionCompletadas.Content = "Completadas";
            lblDescripcionCompletadas.Font = new Font("Segoe UI", 10F);
            lblDescripcionCompletadas.HorizontalAlignment = StringAlignment.Near;
            lblDescripcionCompletadas.Location = new Point(14, 63);
            lblDescripcionCompletadas.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionCompletadas.Name = "lblDescripcionCompletadas";
            lblDescripcionCompletadas.Size = new Size(121, 21);
            lblDescripcionCompletadas.TabIndex = 1;
            lblDescripcionCompletadas.VerticalAlignment = StringAlignment.Center;
            // 
            // cuiPanel4
            // 
            cuiPanel4.Controls.Add(lblNumeroCompletud);
            cuiPanel4.Controls.Add(lblDescripcionVencer);
            cuiPanel4.Location = new Point(492, 6);
            cuiPanel4.Name = "cuiPanel4";
            cuiPanel4.OutlineThickness = 1F;
            cuiPanel4.PanelColor = Color.White;
            cuiPanel4.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel4.Rounding = new Padding(12);
            cuiPanel4.Size = new Size(215, 103);
            cuiPanel4.TabIndex = 5;
            // 
            // lblNumeroCompletud
            // 
            lblNumeroCompletud.AutoSize = true;
            lblNumeroCompletud.BackColor = Color.Transparent;
            lblNumeroCompletud.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroCompletud.ForeColor = Color.FromArgb(255, 128, 0);
            lblNumeroCompletud.Location = new Point(10, 21);
            lblNumeroCompletud.Name = "lblNumeroCompletud";
            lblNumeroCompletud.Size = new Size(40, 47);
            lblNumeroCompletud.TabIndex = 6;
            lblNumeroCompletud.Text = "5";
            // 
            // lblDescripcionVencer
            // 
            lblDescripcionVencer.BackColor = Color.Transparent;
            lblDescripcionVencer.Content = "Completitud";
            lblDescripcionVencer.Font = new Font("Segoe UI", 10F);
            lblDescripcionVencer.HorizontalAlignment = StringAlignment.Near;
            lblDescripcionVencer.Location = new Point(18, 63);
            lblDescripcionVencer.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionVencer.Name = "lblDescripcionVencer";
            lblDescripcionVencer.Size = new Size(82, 21);
            lblDescripcionVencer.TabIndex = 2;
            lblDescripcionVencer.VerticalAlignment = StringAlignment.Center;
            // 
            // cuiPanel5
            // 
            cuiPanel5.Controls.Add(lblNumeroPromedioPorDia);
            cuiPanel5.Controls.Add(lblDescripcionProyectos);
            cuiPanel5.Location = new Point(713, 6);
            cuiPanel5.Name = "cuiPanel5";
            cuiPanel5.OutlineThickness = 1F;
            cuiPanel5.PanelColor = Color.White;
            cuiPanel5.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel5.Rounding = new Padding(12);
            cuiPanel5.Size = new Size(215, 103);
            cuiPanel5.TabIndex = 6;
            // 
            // lblNumeroPromedioPorDia
            // 
            lblNumeroPromedioPorDia.AutoSize = true;
            lblNumeroPromedioPorDia.BackColor = Color.Transparent;
            lblNumeroPromedioPorDia.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroPromedioPorDia.ForeColor = Color.FromArgb(192, 0, 192);
            lblNumeroPromedioPorDia.Location = new Point(10, 21);
            lblNumeroPromedioPorDia.Name = "lblNumeroPromedioPorDia";
            lblNumeroPromedioPorDia.Size = new Size(40, 47);
            lblNumeroPromedioPorDia.TabIndex = 5;
            lblNumeroPromedioPorDia.Text = "5";
            // 
            // lblDescripcionProyectos
            // 
            lblDescripcionProyectos.BackColor = Color.Transparent;
            lblDescripcionProyectos.Content = "Promedio/Dia";
            lblDescripcionProyectos.Font = new Font("Segoe UI", 10F);
            lblDescripcionProyectos.HorizontalAlignment = StringAlignment.Near;
            lblDescripcionProyectos.Location = new Point(10, 63);
            lblDescripcionProyectos.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionProyectos.Name = "lblDescripcionProyectos";
            lblDescripcionProyectos.Size = new Size(115, 21);
            lblDescripcionProyectos.TabIndex = 3;
            lblDescripcionProyectos.VerticalAlignment = StringAlignment.Center;
            // 
            // panel4
            // 
            panel4.Controls.Add(cuiPanel6);
            panel4.Controls.Add(cuiPanel20);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 207);
            panel4.Name = "panel4";
            panel4.Size = new Size(991, 182);
            panel4.TabIndex = 3;
            // 
            // cuiPanel6
            // 
            cuiPanel6.Controls.Add(panelDistribucionPorEstado);
            cuiPanel6.Controls.Add(cuiLabel1);
            cuiPanel6.Location = new Point(492, 7);
            cuiPanel6.Name = "cuiPanel6";
            cuiPanel6.OutlineThickness = 1F;
            cuiPanel6.PanelColor = Color.White;
            cuiPanel6.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel6.Rounding = new Padding(8);
            cuiPanel6.Size = new Size(436, 165);
            cuiPanel6.TabIndex = 2;
            // 
            // panelDistribucionPorEstado
            // 
            panelDistribucionPorEstado.AutoScroll = true;
            panelDistribucionPorEstado.Location = new Point(10, 31);
            panelDistribucionPorEstado.Name = "panelDistribucionPorEstado";
            panelDistribucionPorEstado.OutlineThickness = 0F;
            panelDistribucionPorEstado.PanelColor = Color.White;
            panelDistribucionPorEstado.PanelOutlineColor = Color.Transparent;
            panelDistribucionPorEstado.Rounding = new Padding(0);
            panelDistribucionPorEstado.Size = new Size(412, 128);
            panelDistribucionPorEstado.TabIndex = 3;
            // 
            // cuiLabel1
            // 
            cuiLabel1.BackColor = Color.Transparent;
            cuiLabel1.Content = "Distrubución\\ por\\ estado";
            cuiLabel1.Font = new Font("Segoe UI", 13F);
            cuiLabel1.HorizontalAlignment = StringAlignment.Near;
            cuiLabel1.Location = new Point(10, 7);
            cuiLabel1.Margin = new Padding(4, 3, 4, 3);
            cuiLabel1.Name = "cuiLabel1";
            cuiLabel1.Size = new Size(205, 21);
            cuiLabel1.TabIndex = 1;
            cuiLabel1.VerticalAlignment = StringAlignment.Center;
            // 
            // cuiPanel20
            // 
            cuiPanel20.Controls.Add(panelTareasPorProyecto);
            cuiPanel20.Controls.Add(cuiLabel5);
            cuiPanel20.Location = new Point(50, 7);
            cuiPanel20.Name = "cuiPanel20";
            cuiPanel20.OutlineThickness = 1F;
            cuiPanel20.PanelColor = Color.White;
            cuiPanel20.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel20.Rounding = new Padding(8);
            cuiPanel20.Size = new Size(436, 165);
            cuiPanel20.TabIndex = 1;
            // 
            // panelTareasPorProyecto
            // 
            panelTareasPorProyecto.Location = new Point(10, 31);
            panelTareasPorProyecto.Name = "panelTareasPorProyecto";
            panelTareasPorProyecto.OutlineThickness = 0F;
            panelTareasPorProyecto.PanelColor = Color.White;
            panelTareasPorProyecto.PanelOutlineColor = Color.Transparent;
            panelTareasPorProyecto.Rounding = new Padding(0);
            panelTareasPorProyecto.Size = new Size(412, 128);
            panelTareasPorProyecto.TabIndex = 2;
            // 
            // cuiLabel5
            // 
            cuiLabel5.BackColor = Color.Transparent;
            cuiLabel5.Content = "Tareas\\ por\\ proyecto";
            cuiLabel5.Font = new Font("Segoe UI", 13F);
            cuiLabel5.HorizontalAlignment = StringAlignment.Near;
            cuiLabel5.Location = new Point(10, 7);
            cuiLabel5.Margin = new Padding(4, 3, 4, 3);
            cuiLabel5.Name = "cuiLabel5";
            cuiLabel5.Size = new Size(172, 21);
            cuiLabel5.TabIndex = 1;
            cuiLabel5.VerticalAlignment = StringAlignment.Center;
            // 
            // panel5
            // 
            panel5.Controls.Add(cuiPanel7);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(0, 389);
            panel5.Name = "panel5";
            panel5.Size = new Size(991, 222);
            panel5.TabIndex = 4;
            // 
            // cuiPanel7
            // 
            cuiPanel7.Controls.Add(panelProductividad);
            cuiPanel7.Controls.Add(cuiLabel2);
            cuiPanel7.Location = new Point(50, 7);
            cuiPanel7.Name = "cuiPanel7";
            cuiPanel7.OutlineThickness = 1F;
            cuiPanel7.PanelColor = Color.White;
            cuiPanel7.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel7.Rounding = new Padding(8);
            cuiPanel7.Size = new Size(878, 189);
            cuiPanel7.TabIndex = 2;
            // 
            // panelProductividad
            // 
            panelProductividad.BackColor = Color.WhiteSmoke;
            panelProductividad.Location = new Point(13, 32);
            panelProductividad.Name = "panelProductividad";
            panelProductividad.OutlineThickness = 0F;
            panelProductividad.PanelColor = Color.White;
            panelProductividad.PanelOutlineColor = Color.Transparent;
            panelProductividad.Rounding = new Padding(0);
            panelProductividad.Size = new Size(854, 143);
            panelProductividad.TabIndex = 4;
            // 
            // cuiLabel2
            // 
            cuiLabel2.BackColor = Color.Transparent;
            cuiLabel2.Content = "Productividad\\ \\(Últimos\\ 7\\ dias\\)";
            cuiLabel2.Font = new Font("Segoe UI", 13F);
            cuiLabel2.HorizontalAlignment = StringAlignment.Near;
            cuiLabel2.Location = new Point(10, 7);
            cuiLabel2.Margin = new Padding(4, 3, 4, 3);
            cuiLabel2.Name = "cuiLabel2";
            cuiLabel2.Size = new Size(255, 21);
            cuiLabel2.TabIndex = 1;
            cuiLabel2.VerticalAlignment = StringAlignment.Center;
            // 
            // UcReports
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Name = "UcReports";
            Size = new Size(991, 611);
            panel2.ResumeLayout(false);
            cuiPanel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            cuiPanel2.ResumeLayout(false);
            cuiPanel2.PerformLayout();
            cuiPanel3.ResumeLayout(false);
            cuiPanel3.PerformLayout();
            cuiPanel4.ResumeLayout(false);
            cuiPanel4.PerformLayout();
            cuiPanel5.ResumeLayout(false);
            cuiPanel5.PerformLayout();
            panel4.ResumeLayout(false);
            cuiPanel6.ResumeLayout(false);
            cuiPanel20.ResumeLayout(false);
            panel5.ResumeLayout(false);
            cuiPanel7.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private CuoreUI.Controls.cuiPanel cuiPanel2;
        private CuoreUI.Controls.cuiLabel lblDescripcionPendientes;
        private CuoreUI.Controls.cuiPanel cuiPanel3;
        private CuoreUI.Controls.cuiLabel lblDescripcionCompletadas;
        private CuoreUI.Controls.cuiPanel cuiPanel4;
        private CuoreUI.Controls.cuiLabel lblDescripcionVencer;
        private CuoreUI.Controls.cuiPanel cuiPanel5;
        private CuoreUI.Controls.cuiLabel lblDescripcionProyectos;
        private CuoreUI.Controls.cuiPanel cuiPanel20;
        private CuoreUI.Controls.cuiLabel cuiLabel5;
        private Panel panel5;
        private CuoreUI.Controls.cuiPanel cuiPanel6;
        private CuoreUI.Controls.cuiLabel cuiLabel1;
        private CuoreUI.Controls.cuiPanel cuiPanel1;
        private CuoreUI.Controls.cuiPanel cuiPanel7;
        private CuoreUI.Controls.cuiLabel cuiLabel2;
        private CuoreUI.Controls.cuiPanel panelDistribucionPorEstado;
        private CuoreUI.Controls.cuiPanel panelTareasPorProyecto;
        private CuoreUI.Controls.cuiPanel panelProductividad;
        private Label lblNumeroTotalCreadas;
        private Label lblNumeroCompletadas;
        private Label lblNumeroCompletud;
        private Label lblNumeroPromedioPorDia;
        private CuoreUI.Controls.cuiLabel cuiLabel3;
    }
}
