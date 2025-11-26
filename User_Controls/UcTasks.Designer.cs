namespace TaskFlow.User_Controls
{
    partial class UcTasks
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            dataGridViewTareas = new DataGridView();
            btnCrearTarea = new CuoreUI.Controls.cuiButton();
            cuiLabel1 = new CuoreUI.Controls.cuiLabel();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTareas).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(dataGridViewTareas);
            flowLayoutPanel1.Location = new Point(10, 61);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(970, 547);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // dataGridViewTareas
            // 
            dataGridViewTareas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTareas.Location = new Point(3, 3);
            dataGridViewTareas.Name = "dataGridViewTareas";
            dataGridViewTareas.Size = new Size(967, 544);
            dataGridViewTareas.TabIndex = 3;
            // 
            // btnCrearTarea
            // 
            btnCrearTarea.CheckButton = false;
            btnCrearTarea.Checked = false;
            btnCrearTarea.CheckedBackground = Color.FromArgb(255, 106, 0);
            btnCrearTarea.CheckedForeColor = Color.LightCyan;
            btnCrearTarea.CheckedImageTint = Color.Wheat;
            btnCrearTarea.CheckedOutline = Color.FromArgb(255, 106, 0);
            btnCrearTarea.Content = "Nueva Tarea";
            btnCrearTarea.DialogResult = DialogResult.None;
            btnCrearTarea.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btnCrearTarea.ForeColor = Color.White;
            btnCrearTarea.HoverBackground = Color.White;
            btnCrearTarea.HoverForeColor = Color.Black;
            btnCrearTarea.HoverImageTint = Color.White;
            btnCrearTarea.HoverOutline = Color.FromArgb(32, 128, 128, 128);
            btnCrearTarea.Image = Properties.Resources.plus;
            btnCrearTarea.ImageAutoCenter = true;
            btnCrearTarea.ImageExpand = new Point(2, 2);
            btnCrearTarea.ImageOffset = new Point(0, 0);
            btnCrearTarea.Location = new Point(827, 14);
            btnCrearTarea.Name = "btnCrearTarea";
            btnCrearTarea.NormalBackground = Color.FromArgb(37, 99, 235);
            btnCrearTarea.NormalForeColor = Color.White;
            btnCrearTarea.NormalImageTint = Color.White;
            btnCrearTarea.NormalOutline = Color.FromArgb(64, 128, 128, 128);
            btnCrearTarea.OutlineThickness = 1F;
            btnCrearTarea.PressedBackground = Color.WhiteSmoke;
            btnCrearTarea.PressedForeColor = Color.FromArgb(32, 32, 32);
            btnCrearTarea.PressedImageTint = Color.White;
            btnCrearTarea.PressedOutline = Color.FromArgb(64, 128, 128, 128);
            btnCrearTarea.Rounding = new Padding(8);
            btnCrearTarea.Size = new Size(153, 41);
            btnCrearTarea.TabIndex = 4;
            btnCrearTarea.TextAlignment = StringAlignment.Center;
            btnCrearTarea.TextOffset = new Point(0, 0);
            btnCrearTarea.Click += btnCrearTarea_Click_1;
            // 
            // cuiLabel1
            // 
            cuiLabel1.Content = "Mis\\ Tareas";
            cuiLabel1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            cuiLabel1.HorizontalAlignment = StringAlignment.Center;
            cuiLabel1.Location = new Point(12, 15);
            cuiLabel1.Margin = new Padding(4, 3, 4, 3);
            cuiLabel1.Name = "cuiLabel1";
            cuiLabel1.Size = new Size(138, 33);
            cuiLabel1.TabIndex = 5;
            cuiLabel1.VerticalAlignment = StringAlignment.Near;
            // 
            // UcTasks
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(cuiLabel1);
            Controls.Add(btnCrearTarea);
            Controls.Add(flowLayoutPanel1);
            Name = "UcTasks";
            Size = new Size(991, 611);
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewTareas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private DataGridView dataGridViewTareas;
        private CuoreUI.Controls.cuiButton btnCrearTarea;
        private CuoreUI.Controls.cuiLabel cuiLabel1;
    }
}
