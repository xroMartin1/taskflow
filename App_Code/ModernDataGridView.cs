using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace TaskFlow.App_Code
{
    public class ModernDataGridView
    {
        // Método principal para aplicar estilo moderno y elegante
        public static void AplicarEstiloModerno(DataGridView dgv)
        {
            // ===== CONFIGURACIÓN BÁSICA =====
            dgv.BorderStyle = BorderStyle.None;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254); // Azul claro
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138); // Azul oscuro
            dgv.BackgroundColor = Color.White;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(107, 114, 128);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(15, 12, 15, 12);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White; // Sin cambio al seleccionar
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(107, 114, 128); // Sin cambio
            dgv.ColumnHeadersHeight = 45;

            // ===== ESTILO DE CELDAS =====
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55); // Texto más oscuro
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.Padding = new Padding(15, 12, 15, 12);
            dgv.RowTemplate.Height = 70;

            // ===== CONFIGURACIÓN DE FILAS =====
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = false;

            // ===== GRID LINES =====
            dgv.GridColor = Color.FromArgb(229, 231, 235);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // ===== SCROLL BARS =====
            dgv.ScrollBars = ScrollBars.Both;

            // Auto size columns
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Estilo alternativo más minimalista
        public static void AplicarEstiloMinimalista(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.FromArgb(250, 250, 250);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;

            // Header
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 100, 100);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 12, 10, 12);
            dgv.ColumnHeadersHeight = 45;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Cells
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 250);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(50, 50, 50);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.Padding = new Padding(10, 10, 10, 10);
            dgv.RowTemplate.Height = 65;

            // Alternating rows
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 252);

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.GridColor = Color.FromArgb(235, 235, 235);
        }

        // Configurar columnas con iconos y estilos personalizados
        public static void ConfigurarColumnasConEstilo(DataGridView dgv)
        {
            dgv.Columns.Clear();
            dgv.AutoGenerateColumns = false;

            // COLUMNA ESTADO (Checkbox personalizado)
            DataGridViewCheckBoxColumn colEstado = new DataGridViewCheckBoxColumn
            {
                Name = "Estado",
                HeaderText = "ESTADO",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    NullValue = false,
                    Padding = new Padding(5)
                }
            };
            dgv.Columns.Add(colEstado);

            // COLUMNA TÍTULO (con texto enriquecido)
            DataGridViewTextBoxColumn colTitulo = new DataGridViewTextBoxColumn
            {
                Name = "Titulo",
                HeaderText = "TÍTULO",
                Width = 300,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                    WrapMode = DataGridViewTriState.True
                }
            };
            dgv.Columns.Add(colTitulo);

            // COLUMNA PROYECTO
            DataGridViewTextBoxColumn colProyecto = new DataGridViewTextBoxColumn
            {
                Name = "Proyecto",
                HeaderText = "PROYECTO",
                Width = 180,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(75, 85, 99) // Texto más oscuro
                }
            };
            dgv.Columns.Add(colProyecto);

            // COLUMNA PRIORIDAD (con colores)
            DataGridViewTextBoxColumn colPrioridad = new DataGridViewTextBoxColumn
            {
                Name = "Prioridad",
                HeaderText = "PRIORIDAD",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI Semibold", 9F),
                    Padding = new Padding(8, 4, 8, 4)
                }
            };
            dgv.Columns.Add(colPrioridad);

            // COLUMNA FECHA LÍMITE
            DataGridViewTextBoxColumn colFecha = new DataGridViewTextBoxColumn
            {
                Name = "FechaLimite",
                HeaderText = "FECHA LÍMITE",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(75, 85, 99) // Texto más oscuro
                }
            };
            dgv.Columns.Add(colFecha);

            // COLUMNA ACCIONES (botones personalizados)
            DataGridViewTextBoxColumn colAcciones = new DataGridViewTextBoxColumn
            {
                Name = "Acciones",
                HeaderText = "ACCIONES",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgv.Columns.Add(colAcciones);
        }

        // Event handler para pintar celdas personalizadas
        public static void OnCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;

            // Pintar prioridades con badges
            if (e.ColumnIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "Prioridad" && e.RowIndex >= 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

                string prioridad = e.Value?.ToString() ?? "";
                Color bgColor = Color.LightGray;
                Color textColor = Color.Black;

                switch (prioridad)
                {
                    case "Alta":
                        bgColor = Color.FromArgb(254, 226, 226);
                        textColor = Color.FromArgb(220, 38, 38);
                        break;
                    case "Media":
                        bgColor = Color.FromArgb(254, 243, 199);
                        textColor = Color.FromArgb(217, 119, 6);
                        break;
                    case "Baja":
                        bgColor = Color.FromArgb(220, 252, 231);
                        textColor = Color.FromArgb(22, 163, 74);
                        break;
                }

                // Dibujar badge redondeado
                Rectangle badgeRect = new Rectangle(
                    e.CellBounds.X + 15,
                    e.CellBounds.Y + (e.CellBounds.Height - 28) / 2,
                    e.CellBounds.Width - 30,
                    28
                );

                using (SolidBrush bgBrush = new SolidBrush(bgColor))
                using (SolidBrush textBrush = new SolidBrush(textColor))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;

                    // Dibujar rectángulo redondeado
                    System.Drawing.Drawing2D.GraphicsPath path = GetRoundedRect(badgeRect, 14);
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(bgBrush, path);
                    e.Graphics.DrawString(prioridad, new Font("Segoe UI Semibold", 9F), textBrush, badgeRect, sf);
                }

                e.Handled = true;
            }

            // Pintar columna de acciones con iconos
            if (e.ColumnIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "Acciones" && e.RowIndex >= 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Dimensiones de los botones
                int buttonSize = 32;
                int spacing = 8;
                int startX = e.CellBounds.X + (e.CellBounds.Width - (buttonSize * 2 + spacing)) / 2;
                int y = e.CellBounds.Y + (e.CellBounds.Height - buttonSize) / 2;

                // === BOTÓN EDITAR ===
                Rectangle editRect = new Rectangle(startX, y, buttonSize, buttonSize);

                // Fondo circular del botón editar
                using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(239, 246, 255)))
                {
                    e.Graphics.FillEllipse(bgBrush, editRect);
                }

                // Icono de lápiz mejorado
                using (Pen pen = new Pen(Color.FromArgb(59, 130, 246), 2))
                {
                    // Cuerpo del lápiz
                    int pencilX = editRect.X + 10;
                    int pencilY = editRect.Y + 10;
                    e.Graphics.DrawLine(pen, pencilX + 3, pencilY + 9, pencilX + 9, pencilY + 3);

                    // Punta del lápiz
                    Point[] triangle = new Point[]
                    {
                        new Point(pencilX + 2, pencilY + 10),
                        new Point(pencilX + 3, pencilY + 9),
                        new Point(pencilX, pencilY + 12)
                    };
                    e.Graphics.FillPolygon(new SolidBrush(Color.FromArgb(59, 130, 246)), triangle);

                    // Detalle superior del lápiz
                    e.Graphics.DrawLine(pen, pencilX + 9, pencilY + 3, pencilX + 11, pencilY + 1);
                    e.Graphics.DrawRectangle(new Pen(Color.FromArgb(59, 130, 246), 1),
                        pencilX + 10, pencilY, 2, 2);
                }

                // === BOTÓN ELIMINAR ===
                Rectangle deleteRect = new Rectangle(startX + buttonSize + spacing, y, buttonSize, buttonSize);

                // Fondo circular del botón eliminar
                using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(254, 242, 242)))
                {
                    e.Graphics.FillEllipse(bgBrush, deleteRect);
                }

                // Icono de papelera mejorado
                using (Pen pen = new Pen(Color.FromArgb(239, 68, 68), 2))
                {
                    int trashX = deleteRect.X + 10;
                    int trashY = deleteRect.Y + 8;

                    // Tapa de la papelera
                    e.Graphics.DrawLine(pen, trashX + 1, trashY + 2, trashX + 11, trashY + 2);
                    e.Graphics.DrawLine(new Pen(Color.FromArgb(239, 68, 68), 1),
                        trashX + 3, trashY, trashX + 9, trashY);

                    // Cuerpo de la papelera (trapecio)
                    Point[] trapezoid = new Point[]
                    {
                        new Point(trashX + 2, trashY + 3),
                        new Point(trashX + 10, trashY + 3),
                        new Point(trashX + 11, trashY + 13),
                        new Point(trashX + 1, trashY + 13)
                    };
                    e.Graphics.DrawPolygon(pen, trapezoid);

                    // Líneas internas
                    using (Pen thinPen = new Pen(Color.FromArgb(239, 68, 68), 1))
                    {
                        e.Graphics.DrawLine(thinPen, trashX + 6, trashY + 5, trashX + 6, trashY + 11);
                        e.Graphics.DrawLine(thinPen, trashX + 4, trashY + 5, trashX + 4, trashY + 11);
                        e.Graphics.DrawLine(thinPen, trashX + 8, trashY + 5, trashX + 8, trashY + 11);
                    }
                }

                e.Handled = true;
            }
        }

        // Método auxiliar para crear rectángulos redondeados
        private static System.Drawing.Drawing2D.GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        // Event handler para el hover de mouse
        public static void OnCellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridView dgv = sender as DataGridView;
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            }
        }

        public static void OnCellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridView dgv = sender as DataGridView;
                if (e.RowIndex % 2 == 0)
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                else
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            }
        }

        // ===== MÉTODOS PARA CONECTAR CON BASE DE DATOS =====

        // ✅ MODIFICADO: Cargar tareas desde SQL Server filtradas por usuario
        public static void CargarTareasDesdeDB(DataGridView dgv, string connectionString, int idUsuario)
        {
            // ✅ AGREGADO: Filtro WHERE p.IdUsuario = @IdUsuario
            string query = @"
            SELECT 
                t.IdTarea,
                t.Titulo,
                t.Descripcion,
                t.Completada,
                p.Nombre as NombreProyecto,
                t.Prioridad,
                t.FechaLimite
            FROM Tareas t
            INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
            WHERE p.IdUsuario = @IdUsuario
            ORDER BY 
                t.Completada,
                CASE t.Prioridad 
                    WHEN 'Alta' THEN 1 
                    WHEN 'Media' THEN 2 
                    WHEN 'Baja' THEN 3 
                END,
                t.FechaLimite";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    // ✅ AGREGADO: Parámetro del usuario autenticado
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    dgv.Rows.Clear();

                    while (reader.Read())
                    {
                        int index = dgv.Rows.Add();
                        DataGridViewRow row = dgv.Rows[index];

                        row.Cells["Estado"].Value = Convert.ToBoolean(reader["Completada"]);

                        // Combinar título y descripción
                        string titulo = reader["Titulo"].ToString();
                        string descripcion = reader["Descripcion"].ToString();
                        row.Cells["Titulo"].Value = !string.IsNullOrEmpty(descripcion)
                            ? $"{titulo}\n{descripcion}"
                            : titulo;

                        row.Cells["Proyecto"].Value = reader["NombreProyecto"].ToString();
                        row.Cells["Prioridad"].Value = reader["Prioridad"].ToString();
                        row.Cells["FechaLimite"].Value = Convert.ToDateTime(reader["FechaLimite"]).ToString("yyyy-MM-dd");

                        // Guardar el ID en la fila para operaciones futuras
                        row.Tag = Convert.ToInt32(reader["IdTarea"]);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tareas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Actualizar estado de tarea (completada/pendiente)
        public static void ActualizarEstadoTarea(int idTarea, bool completada, string connectionString)
        {
            string query = "UPDATE Tareas SET Completada = @Completada WHERE IdTarea = @IdTarea";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Completada", completada);
                    cmd.Parameters.AddWithValue("@IdTarea", idTarea);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar estado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Eliminar tarea
        public static void EliminarTarea(int idTarea, string connectionString)
        {
            DialogResult result = MessageBox.Show(
                "¿Está seguro de eliminar esta tarea?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM Tareas WHERE IdTarea = @IdTarea";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@IdTarea", idTarea);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Tarea eliminada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar tarea: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}