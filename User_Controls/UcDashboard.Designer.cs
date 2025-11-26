namespace TaskFlow.User_Controls
{
    partial class UcDashboard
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
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            cuiPanel1 = new CuoreUI.Controls.cuiPanel();
            lblNumeroPendientes = new Label();
            lblDescripcionPendientes = new CuoreUI.Controls.cuiLabel();
            cuiPanel2 = new CuoreUI.Controls.cuiPanel();
            lblNumeroCompletadas = new Label();
            lblDescripcionCompletadas = new CuoreUI.Controls.cuiLabel();
            cuiPanel3 = new CuoreUI.Controls.cuiPanel();
            lblNumeroVencer = new Label();
            lblDescripcionVencer = new CuoreUI.Controls.cuiLabel();
            cuiPanel4 = new CuoreUI.Controls.cuiPanel();
            lblNumeroProyectos = new Label();
            lblDescripcionProyectos = new CuoreUI.Controls.cuiLabel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            cuiPanel10 = new CuoreUI.Controls.cuiPanel();
            panelTareasPendientes = new CuoreUI.Controls.cuiPanel();
            cuiPictureBox1 = new CuoreUI.Controls.cuiPictureBox();
            cuiLabel5 = new CuoreUI.Controls.cuiLabel();
            cuiPanel11 = new CuoreUI.Controls.cuiPanel();
            panelProximasVencer = new CuoreUI.Controls.cuiPanel();
            cuiPictureBox2 = new CuoreUI.Controls.cuiPictureBox();
            cuiLabel6 = new CuoreUI.Controls.cuiLabel();
            flowLayoutPanel3 = new FlowLayoutPanel();
            cuiPanel13 = new CuoreUI.Controls.cuiPanel();
            panelProgresoPorProyecto = new CuoreUI.Controls.cuiPanel();
            cuiLabel7 = new CuoreUI.Controls.cuiLabel();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            cuiPanel1.SuspendLayout();
            cuiPanel2.SuspendLayout();
            cuiPanel3.SuspendLayout();
            cuiPanel4.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            cuiPanel10.SuspendLayout();
            cuiPanel11.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
            cuiPanel13.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel2, 0, 1);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel3, 0, 2);
            tableLayoutPanel1.Location = new Point(38, 14);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 31.68044F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 68.31956F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 221F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(905, 585);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(cuiPanel1);
            flowLayoutPanel1.Controls.Add(cuiPanel2);
            flowLayoutPanel1.Controls.Add(cuiPanel3);
            flowLayoutPanel1.Controls.Add(cuiPanel4);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(5, 6);
            flowLayoutPanel1.Margin = new Padding(5, 6, 5, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(4, 0, 0, 0);
            flowLayoutPanel1.Size = new Size(895, 106);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // cuiPanel1
            // 
            cuiPanel1.Controls.Add(lblNumeroPendientes);
            cuiPanel1.Controls.Add(lblDescripcionPendientes);
            cuiPanel1.Location = new Point(7, 3);
            cuiPanel1.Name = "cuiPanel1";
            cuiPanel1.OutlineThickness = 1F;
            cuiPanel1.PanelColor = Color.White;
            cuiPanel1.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel1.Rounding = new Padding(12);
            cuiPanel1.Size = new Size(215, 103);
            cuiPanel1.TabIndex = 1;
            // 
            // lblNumeroPendientes
            // 
            lblNumeroPendientes.AutoSize = true;
            lblNumeroPendientes.BackColor = Color.Transparent;
            lblNumeroPendientes.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroPendientes.ForeColor = Color.RoyalBlue;
            lblNumeroPendientes.Location = new Point(11, 21);
            lblNumeroPendientes.Name = "lblNumeroPendientes";
            lblNumeroPendientes.Size = new Size(40, 47);
            lblNumeroPendientes.TabIndex = 7;
            lblNumeroPendientes.Text = "5";
            // 
            // lblDescripcionPendientes
            // 
            lblDescripcionPendientes.BackColor = Color.Transparent;
            lblDescripcionPendientes.Content = "Tareas\\ Pendientes";
            lblDescripcionPendientes.Font = new Font("Segoe UI", 10F);
            lblDescripcionPendientes.HorizontalAlignment = StringAlignment.Center;
            lblDescripcionPendientes.Location = new Point(18, 63);
            lblDescripcionPendientes.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionPendientes.Name = "lblDescripcionPendientes";
            lblDescripcionPendientes.Size = new Size(112, 21);
            lblDescripcionPendientes.TabIndex = 0;
            lblDescripcionPendientes.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiPanel2
            // 
            cuiPanel2.Controls.Add(lblNumeroCompletadas);
            cuiPanel2.Controls.Add(lblDescripcionCompletadas);
            cuiPanel2.Location = new Point(228, 3);
            cuiPanel2.Name = "cuiPanel2";
            cuiPanel2.OutlineThickness = 1F;
            cuiPanel2.PanelColor = Color.White;
            cuiPanel2.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel2.Rounding = new Padding(12);
            cuiPanel2.Size = new Size(215, 103);
            cuiPanel2.TabIndex = 2;
            // 
            // lblNumeroCompletadas
            // 
            lblNumeroCompletadas.AutoSize = true;
            lblNumeroCompletadas.BackColor = Color.Transparent;
            lblNumeroCompletadas.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroCompletadas.ForeColor = Color.Green;
            lblNumeroCompletadas.Location = new Point(10, 21);
            lblNumeroCompletadas.Name = "lblNumeroCompletadas";
            lblNumeroCompletadas.Size = new Size(40, 47);
            lblNumeroCompletadas.TabIndex = 6;
            lblNumeroCompletadas.Text = "5";
            // 
            // lblDescripcionCompletadas
            // 
            lblDescripcionCompletadas.BackColor = Color.Transparent;
            lblDescripcionCompletadas.Content = "Completadas\\ Hoy";
            lblDescripcionCompletadas.Font = new Font("Segoe UI", 10F);
            lblDescripcionCompletadas.HorizontalAlignment = StringAlignment.Center;
            lblDescripcionCompletadas.Location = new Point(14, 63);
            lblDescripcionCompletadas.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionCompletadas.Name = "lblDescripcionCompletadas";
            lblDescripcionCompletadas.Size = new Size(121, 21);
            lblDescripcionCompletadas.TabIndex = 1;
            lblDescripcionCompletadas.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiPanel3
            // 
            cuiPanel3.Controls.Add(lblNumeroVencer);
            cuiPanel3.Controls.Add(lblDescripcionVencer);
            cuiPanel3.Location = new Point(449, 3);
            cuiPanel3.Name = "cuiPanel3";
            cuiPanel3.OutlineThickness = 1F;
            cuiPanel3.PanelColor = Color.White;
            cuiPanel3.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel3.Rounding = new Padding(12);
            cuiPanel3.Size = new Size(215, 103);
            cuiPanel3.TabIndex = 2;
            // 
            // lblNumeroVencer
            // 
            lblNumeroVencer.AutoSize = true;
            lblNumeroVencer.BackColor = Color.Transparent;
            lblNumeroVencer.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroVencer.ForeColor = Color.FromArgb(255, 128, 0);
            lblNumeroVencer.Location = new Point(12, 21);
            lblNumeroVencer.Name = "lblNumeroVencer";
            lblNumeroVencer.Size = new Size(40, 47);
            lblNumeroVencer.TabIndex = 5;
            lblNumeroVencer.Text = "5";
            // 
            // lblDescripcionVencer
            // 
            lblDescripcionVencer.BackColor = Color.Transparent;
            lblDescripcionVencer.Content = "Por\\ Vencer";
            lblDescripcionVencer.Font = new Font("Segoe UI", 10F);
            lblDescripcionVencer.HorizontalAlignment = StringAlignment.Center;
            lblDescripcionVencer.Location = new Point(13, 63);
            lblDescripcionVencer.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionVencer.Name = "lblDescripcionVencer";
            lblDescripcionVencer.Size = new Size(82, 21);
            lblDescripcionVencer.TabIndex = 2;
            lblDescripcionVencer.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiPanel4
            // 
            cuiPanel4.Controls.Add(lblNumeroProyectos);
            cuiPanel4.Controls.Add(lblDescripcionProyectos);
            cuiPanel4.Location = new Point(670, 3);
            cuiPanel4.Name = "cuiPanel4";
            cuiPanel4.OutlineThickness = 1F;
            cuiPanel4.PanelColor = Color.White;
            cuiPanel4.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel4.Rounding = new Padding(12);
            cuiPanel4.Size = new Size(215, 103);
            cuiPanel4.TabIndex = 2;
            // 
            // lblNumeroProyectos
            // 
            lblNumeroProyectos.AutoSize = true;
            lblNumeroProyectos.BackColor = Color.Transparent;
            lblNumeroProyectos.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNumeroProyectos.ForeColor = Color.FromArgb(192, 0, 192);
            lblNumeroProyectos.Location = new Point(10, 21);
            lblNumeroProyectos.Name = "lblNumeroProyectos";
            lblNumeroProyectos.Size = new Size(40, 47);
            lblNumeroProyectos.TabIndex = 4;
            lblNumeroProyectos.Text = "5";
            // 
            // lblDescripcionProyectos
            // 
            lblDescripcionProyectos.BackColor = Color.Transparent;
            lblDescripcionProyectos.Content = "Proyectos\\ Activos";
            lblDescripcionProyectos.Font = new Font("Segoe UI", 10F);
            lblDescripcionProyectos.HorizontalAlignment = StringAlignment.Center;
            lblDescripcionProyectos.Location = new Point(16, 63);
            lblDescripcionProyectos.Margin = new Padding(4, 3, 4, 3);
            lblDescripcionProyectos.Name = "lblDescripcionProyectos";
            lblDescripcionProyectos.Size = new Size(115, 21);
            lblDescripcionProyectos.TabIndex = 3;
            lblDescripcionProyectos.VerticalAlignment = StringAlignment.Near;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(cuiPanel10);
            flowLayoutPanel2.Controls.Add(cuiPanel11);
            flowLayoutPanel2.Location = new Point(5, 121);
            flowLayoutPanel2.Margin = new Padding(5, 6, 5, 6);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(895, 236);
            flowLayoutPanel2.TabIndex = 1;
            // 
            // cuiPanel10
            // 
            cuiPanel10.Controls.Add(panelTareasPendientes);
            cuiPanel10.Controls.Add(cuiPictureBox1);
            cuiPanel10.Controls.Add(cuiLabel5);
            cuiPanel10.Location = new Point(3, 3);
            cuiPanel10.Name = "cuiPanel10";
            cuiPanel10.OutlineThickness = 1F;
            cuiPanel10.PanelColor = Color.White;
            cuiPanel10.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel10.Rounding = new Padding(8);
            cuiPanel10.Size = new Size(440, 233);
            cuiPanel10.TabIndex = 0;
            // 
            // panelTareasPendientes
            // 
            panelTareasPendientes.AutoScroll = true;
            panelTareasPendientes.Location = new Point(15, 41);
            panelTareasPendientes.Name = "panelTareasPendientes";
            panelTareasPendientes.OutlineThickness = 0F;
            panelTareasPendientes.PanelColor = Color.White;
            panelTareasPendientes.PanelOutlineColor = Color.Transparent;
            panelTareasPendientes.Rounding = new Padding(0);
            panelTareasPendientes.Size = new Size(411, 181);
            panelTareasPendientes.TabIndex = 3;
            // 
            // cuiPictureBox1
            // 
            cuiPictureBox1.BackColor = Color.Transparent;
            cuiPictureBox1.BackgroundImage = Properties.Resources.calendar__1_;
            cuiPictureBox1.BackgroundImageLayout = ImageLayout.Center;
            cuiPictureBox1.Content = null;
            cuiPictureBox1.ImageTint = Color.White;
            cuiPictureBox1.Location = new Point(15, 10);
            cuiPictureBox1.Margin = new Padding(4, 3, 4, 3);
            cuiPictureBox1.Name = "cuiPictureBox1";
            cuiPictureBox1.OutlineThickness = 1F;
            cuiPictureBox1.PanelOutlineColor = Color.Empty;
            cuiPictureBox1.Rotation = 0;
            cuiPictureBox1.Rounding = new Padding(8);
            cuiPictureBox1.Size = new Size(24, 24);
            cuiPictureBox1.TabIndex = 2;
            // 
            // cuiLabel5
            // 
            cuiLabel5.BackColor = Color.Transparent;
            cuiLabel5.Content = "Tareas\\ Pendientes";
            cuiLabel5.Font = new Font("Segoe UI", 13F);
            cuiLabel5.HorizontalAlignment = StringAlignment.Center;
            cuiLabel5.Location = new Point(39, 10);
            cuiLabel5.Margin = new Padding(4, 3, 4, 3);
            cuiLabel5.Name = "cuiLabel5";
            cuiLabel5.Size = new Size(153, 21);
            cuiLabel5.TabIndex = 1;
            cuiLabel5.VerticalAlignment = StringAlignment.Near;
            // 
            // cuiPanel11
            // 
            cuiPanel11.Controls.Add(panelProximasVencer);
            cuiPanel11.Controls.Add(cuiPictureBox2);
            cuiPanel11.Controls.Add(cuiLabel6);
            cuiPanel11.Location = new Point(449, 3);
            cuiPanel11.Name = "cuiPanel11";
            cuiPanel11.OutlineThickness = 1F;
            cuiPanel11.PanelColor = Color.White;
            cuiPanel11.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel11.Rounding = new Padding(8);
            cuiPanel11.Size = new Size(440, 233);
            cuiPanel11.TabIndex = 1;
            // 
            // panelProximasVencer
            // 
            panelProximasVencer.AutoScroll = true;
            panelProximasVencer.Location = new Point(14, 41);
            panelProximasVencer.Name = "panelProximasVencer";
            panelProximasVencer.OutlineThickness = 0F;
            panelProximasVencer.PanelColor = Color.White;
            panelProximasVencer.PanelOutlineColor = Color.Transparent;
            panelProximasVencer.Rounding = new Padding(0);
            panelProximasVencer.Size = new Size(410, 181);
            panelProximasVencer.TabIndex = 4;
            // 
            // cuiPictureBox2
            // 
            cuiPictureBox2.BackColor = Color.Transparent;
            cuiPictureBox2.BackgroundImage = Properties.Resources.circle_alert;
            cuiPictureBox2.BackgroundImageLayout = ImageLayout.Center;
            cuiPictureBox2.Content = null;
            cuiPictureBox2.ImageTint = Color.White;
            cuiPictureBox2.Location = new Point(18, 10);
            cuiPictureBox2.Margin = new Padding(4, 3, 4, 3);
            cuiPictureBox2.Name = "cuiPictureBox2";
            cuiPictureBox2.OutlineThickness = 1F;
            cuiPictureBox2.PanelOutlineColor = Color.Empty;
            cuiPictureBox2.Rotation = 0;
            cuiPictureBox2.Rounding = new Padding(8);
            cuiPictureBox2.Size = new Size(24, 24);
            cuiPictureBox2.TabIndex = 3;
            // 
            // cuiLabel6
            // 
            cuiLabel6.BackColor = Color.Transparent;
            cuiLabel6.Content = "Tareas\\ por\\ vencer";
            cuiLabel6.Font = new Font("Segoe UI", 13F);
            cuiLabel6.HorizontalAlignment = StringAlignment.Center;
            cuiLabel6.Location = new Point(43, 10);
            cuiLabel6.Margin = new Padding(4, 3, 4, 3);
            cuiLabel6.Name = "cuiLabel6";
            cuiLabel6.Size = new Size(153, 21);
            cuiLabel6.TabIndex = 3;
            cuiLabel6.VerticalAlignment = StringAlignment.Near;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.Controls.Add(cuiPanel13);
            flowLayoutPanel3.Location = new Point(5, 369);
            flowLayoutPanel3.Margin = new Padding(5, 6, 5, 6);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new Size(895, 210);
            flowLayoutPanel3.TabIndex = 2;
            // 
            // cuiPanel13
            // 
            cuiPanel13.Controls.Add(panelProgresoPorProyecto);
            cuiPanel13.Controls.Add(cuiLabel7);
            cuiPanel13.Location = new Point(3, 3);
            cuiPanel13.Name = "cuiPanel13";
            cuiPanel13.OutlineThickness = 1F;
            cuiPanel13.PanelColor = Color.White;
            cuiPanel13.PanelOutlineColor = Color.FromArgb(64, 128, 128, 128);
            cuiPanel13.Rounding = new Padding(8);
            cuiPanel13.Size = new Size(886, 207);
            cuiPanel13.TabIndex = 0;
            // 
            // panelProgresoPorProyecto
            // 
            panelProgresoPorProyecto.AutoScroll = true;
            panelProgresoPorProyecto.Location = new Point(15, 32);
            panelProgresoPorProyecto.Name = "panelProgresoPorProyecto";
            panelProgresoPorProyecto.OutlineThickness = 0F;
            panelProgresoPorProyecto.PanelColor = Color.White;
            panelProgresoPorProyecto.PanelOutlineColor = Color.Transparent;
            panelProgresoPorProyecto.Rounding = new Padding(0);
            panelProgresoPorProyecto.Size = new Size(855, 164);
            panelProgresoPorProyecto.TabIndex = 4;
            // 
            // cuiLabel7
            // 
            cuiLabel7.BackColor = Color.Transparent;
            cuiLabel7.Content = "Progreso\\ por\\ Proyecto";
            cuiLabel7.Font = new Font("Segoe UI", 13F);
            cuiLabel7.HorizontalAlignment = StringAlignment.Center;
            cuiLabel7.Location = new Point(4, 4);
            cuiLabel7.Margin = new Padding(4, 3, 4, 3);
            cuiLabel7.Name = "cuiLabel7";
            cuiLabel7.Size = new Size(196, 26);
            cuiLabel7.TabIndex = 4;
            cuiLabel7.VerticalAlignment = StringAlignment.Near;
            // 
            // UcDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(tableLayoutPanel1);
            Name = "UcDashboard";
            Size = new Size(991, 611);
            tableLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            cuiPanel1.ResumeLayout(false);
            cuiPanel1.PerformLayout();
            cuiPanel2.ResumeLayout(false);
            cuiPanel2.PerformLayout();
            cuiPanel3.ResumeLayout(false);
            cuiPanel3.PerformLayout();
            cuiPanel4.ResumeLayout(false);
            cuiPanel4.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            cuiPanel10.ResumeLayout(false);
            cuiPanel11.ResumeLayout(false);
            flowLayoutPanel3.ResumeLayout(false);
            cuiPanel13.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private CuoreUI.Controls.cuiPanel cuiPanel1;
        private CuoreUI.Controls.cuiPanel cuiPanel2;
        private CuoreUI.Controls.cuiPanel cuiPanel3;
        private CuoreUI.Controls.cuiPanel cuiPanel4;
        private FlowLayoutPanel flowLayoutPanel2;
        private CuoreUI.Controls.cuiLabel lblDescripcionPendientes;
        private CuoreUI.Controls.cuiPanel cuiPanel11;
        private CuoreUI.Controls.cuiLabel lblDescripcionCompletadas;
        private CuoreUI.Controls.cuiLabel lblDescripcionVencer;
        private CuoreUI.Controls.cuiLabel lblDescripcionProyectos;
        private CuoreUI.Controls.cuiPictureBox cuiPictureBox2;
        private CuoreUI.Controls.cuiLabel cuiLabel6;
        private CuoreUI.Controls.cuiPanel cuiPanel10;
        private CuoreUI.Controls.cuiPictureBox cuiPictureBox1;
        private CuoreUI.Controls.cuiLabel cuiLabel5;
        private CuoreUI.Controls.cuiPanel panelTareasPendientes;
        private FlowLayoutPanel flowLayoutPanel3;
        private CuoreUI.Controls.cuiPanel cuiPanel13;
        private CuoreUI.Controls.cuiLabel cuiLabel7;
        private CuoreUI.Controls.cuiPanel panelProximasVencer;
        private CuoreUI.Controls.cuiPanel panelProgresoPorProyecto;
        private Label lblNumeroProyectos;
        private Label lblNumeroPendientes;
        private Label lblNumeroCompletadas;
        private Label lblNumeroVencer;
    }
}
