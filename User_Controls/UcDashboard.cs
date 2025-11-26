using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TaskFlow.User_Controls
{
    public partial class UcDashboard : UserControl
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["TaskFlowDB"].ConnectionString;

        public UcDashboard()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CargarDatosDashboard();
        }

        private void CargarDatosDashboard()
        {
            // ✅ Verificar sesión activa
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("No hay sesión activa. Por favor, inicia sesión nuevamente.",
                    "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CargarEstadisticas();
            CargarTareasPendientes();
            CargarTareasProximas();
            CargarProgresoProyectos();
        }

        #region Estadísticas (Números superiores)

        private void CargarEstadisticas()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Tareas Pendientes
                    string queryPendientes = @"
                        SELECT COUNT(*) 
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE t.Completada = 0 
                        AND p.IdUsuario = @IdUsuario 
                        AND p.Activo = 1";

                    using (SqlCommand cmd = new SqlCommand(queryPendientes, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);
                        int pendientes = (int)cmd.ExecuteScalar();

                        if (lblNumeroPendientes != null)
                        {
                            lblNumeroPendientes.Text = pendientes.ToString();
                            lblNumeroPendientes.Refresh();
                        }
                    }

                    // Completadas Hoy
                    string queryCompletadasHoy = @"
                        SELECT COUNT(*) 
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE t.Completada = 1 
                        AND p.IdUsuario = @IdUsuario 
                        AND p.Activo = 1";

                    using (SqlCommand cmd = new SqlCommand(queryCompletadasHoy, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);
                        int completadasHoy = (int)cmd.ExecuteScalar();

                        if (lblNumeroCompletadas != null)
                        {
                            lblNumeroCompletadas.Text = completadasHoy.ToString();
                            lblNumeroCompletadas.Refresh();
                        }
                    }

                    // Por Vencer (próximos 7 días)
                    string queryPorVencer = @"
                        SELECT COUNT(*) 
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE t.Completada = 0 
                        AND t.FechaLimite IS NOT NULL
                        AND t.FechaLimite BETWEEN CAST(GETDATE() AS DATE) AND DATEADD(DAY, 7, CAST(GETDATE() AS DATE))
                        AND p.IdUsuario = @IdUsuario 
                        AND p.Activo = 1";

                    using (SqlCommand cmd = new SqlCommand(queryPorVencer, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);
                        int porVencer = (int)cmd.ExecuteScalar();

                        if (lblNumeroVencer != null)
                        {
                            lblNumeroVencer.Text = porVencer.ToString();
                            lblNumeroVencer.Refresh();
                        }
                    }

                    // Proyectos Activos
                    string queryProyectos = @"
                        SELECT COUNT(*) 
                        FROM Proyectos 
                        WHERE IdUsuario = @IdUsuario 
                        AND Activo = 1";

                    using (SqlCommand cmd = new SqlCommand(queryProyectos, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);
                        int proyectos = (int)cmd.ExecuteScalar();

                        if (lblNumeroProyectos != null)
                        {
                            lblNumeroProyectos.Text = proyectos.ToString();
                            lblNumeroProyectos.Refresh();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar estadísticas: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Tareas Pendientes Hoy

        private void CargarTareasPendientes()
        {
            if (panelTareasPendientes == null) return;

            panelTareasPendientes.Controls.Clear();
            panelTareasPendientes.SuspendLayout();
            panelTareasPendientes.AutoScroll = true;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT TOP 5
                            t.IdTarea,
                            t.Titulo,
                            p.Nombre AS NombreProyecto,
                            t.Prioridad
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE t.Completada = 0 
                        AND p.IdUsuario = @IdUsuario 
                        AND p.Activo = 1
                        AND (t.FechaLimite IS NULL OR CAST(t.FechaLimite AS DATE) = CAST(GETDATE() AS DATE))
                        ORDER BY 
                            CASE t.Prioridad 
                                WHEN 'Alta' THEN 1 
                                WHEN 'Media' THEN 2 
                                WHEN 'Baja' THEN 3 
                            END,
                            t.FechaCreacion";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool hayTareas = false;
                            int posicionY = 10;

                            while (reader.Read())
                            {
                                hayTareas = true;

                                int idTarea = Convert.ToInt32(reader["IdTarea"]);
                                string titulo = reader["Titulo"].ToString();
                                string proyecto = reader["NombreProyecto"].ToString();
                                string prioridad = reader["Prioridad"].ToString();

                                Panel tareaPanel = CrearTareaPendiente(
                                    idTarea,
                                    titulo,
                                    proyecto,
                                    prioridad
                                );

                                tareaPanel.Location = new Point(10, posicionY);
                                tareaPanel.Width = panelTareasPendientes.ClientSize.Width - 30;
                                posicionY += tareaPanel.Height + 10;

                                panelTareasPendientes.Controls.Add(tareaPanel);
                            }

                            if (!hayTareas)
                            {
                                MostrarMensajeVacio(panelTareasPendientes, "No hay tareas pendientes para hoy 🎉");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tareas pendientes: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            panelTareasPendientes.ResumeLayout();
        }

        private Panel CrearTareaPendiente(int idTarea, string titulo, string proyecto, string prioridad)
        {
            int anchoDisponible = panelTareasPendientes.ClientSize.Width - 50;

            Panel panelTarea = new Panel
            {
                Width = anchoDisponible,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(12),
                BorderStyle = BorderStyle.None
            };

            panelTarea.Paint += (s, e) =>
            {
                using (Pen borderPen = new Pen(Color.FromArgb(229, 231, 235), 1))
                {
                    e.Graphics.DrawRectangle(borderPen,
                        0, 0,
                        panelTarea.Width - 1,
                        panelTarea.Height - 1);
                }
            };

            // Círculo (checkbox)
            Panel circulo = new Panel
            {
                Width = 18,
                Height = 18,
                Location = new Point(12, 26),
                BackColor = Color.FromArgb(209, 213, 219),
                Cursor = Cursors.Hand,
                Tag = idTarea
            };
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, 18, 18);
            circulo.Region = new Region(path);
            circulo.Click += Circulo_Click;

            // Título
            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(42, 15),
                AutoSize = true,
                MaximumSize = new Size(anchoDisponible - 180, 0)
            };

            // Proyecto
            Label lblProyecto = new Label
            {
                Text = proyecto,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(42, 38),
                AutoSize = true
            };

            // Prioridad
            Label lblPrioridad = new Label
            {
                Text = prioridad,
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(8, 4, 8, 4)
            };

            switch (prioridad)
            {
                case "Alta":
                    lblPrioridad.BackColor = Color.FromArgb(254, 226, 226);
                    lblPrioridad.ForeColor = Color.FromArgb(220, 38, 38);
                    break;
                case "Media":
                    lblPrioridad.BackColor = Color.FromArgb(254, 243, 199);
                    lblPrioridad.ForeColor = Color.FromArgb(217, 119, 6);
                    break;
                case "Baja":
                    lblPrioridad.BackColor = Color.FromArgb(220, 252, 231);
                    lblPrioridad.ForeColor = Color.FromArgb(22, 163, 74);
                    break;
            }

            lblPrioridad.Location = new Point(anchoDisponible - lblPrioridad.Width - 20, 25);

            panelTarea.Controls.AddRange(new Control[] { circulo, lblTitulo, lblProyecto, lblPrioridad });

            panelTarea.MouseEnter += (s, e) => panelTarea.BackColor = Color.FromArgb(249, 250, 251);
            panelTarea.MouseLeave += (s, e) => panelTarea.BackColor = Color.White;
            panelTarea.Cursor = Cursors.Hand;

            return panelTarea;
        }

        private void Circulo_Click(object sender, EventArgs e)
        {
            Panel circulo = sender as Panel;
            int idTarea = (int)circulo.Tag;

            DialogResult result = MessageBox.Show(
                "¿Marcar esta tarea como completada?",
                "Completar Tarea",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                CompletarTarea(idTarea);
            }
        }

        private void CompletarTarea(int idTarea)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        UPDATE Tareas 
                        SET Completada = 1 
                        WHERE IdTarea = @IdTarea";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdTarea", idTarea);
                        cmd.ExecuteNonQuery();
                    }
                }

                CargarDatosDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al completar tarea: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Tareas Próximas a Vencer

        private void CargarTareasProximas()
        {
            if (panelProximasVencer == null) return;

            panelProximasVencer.Controls.Clear();
            panelProximasVencer.SuspendLayout();
            panelProximasVencer.AutoScroll = true;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT TOP 5
                            t.IdTarea,
                            t.Titulo,
                            t.FechaLimite
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE t.Completada = 0 
                        AND t.FechaLimite IS NOT NULL
                        AND t.FechaLimite >= CAST(GETDATE() AS DATE)
                        AND p.IdUsuario = @IdUsuario 
                        AND p.Activo = 1
                        ORDER BY t.FechaLimite ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool hayTareas = false;
                            int posicionY = 10;

                            while (reader.Read())
                            {
                                hayTareas = true;

                                int idTarea = Convert.ToInt32(reader["IdTarea"]);
                                string titulo = reader["Titulo"].ToString();
                                DateTime fechaLimite = Convert.ToDateTime(reader["FechaLimite"]);
                                string fechaTexto = fechaLimite.ToString("dd/MM/yyyy");

                                int diasRestantes = (fechaLimite.Date - DateTime.Now.Date).Days;
                                if (diasRestantes == 0)
                                    fechaTexto = "Hoy";
                                else if (diasRestantes == 1)
                                    fechaTexto = "Mañana";
                                else if (diasRestantes > 1)
                                    fechaTexto = $"En {diasRestantes} días";

                                Panel tareaPanel = CrearTareaProxima(
                                    idTarea,
                                    titulo,
                                    fechaTexto
                                );

                                tareaPanel.Location = new Point(10, posicionY);
                                tareaPanel.Width = panelProximasVencer.ClientSize.Width - 30;
                                posicionY += tareaPanel.Height + 10;

                                panelProximasVencer.Controls.Add(tareaPanel);
                            }

                            if (!hayTareas)
                            {
                                MostrarMensajeVacio(panelProximasVencer, "No hay tareas próximas a vencer");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tareas próximas: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            panelProximasVencer.ResumeLayout();
        }

        private Panel CrearTareaProxima(int idTarea, string titulo, string fecha)
        {
            int anchoDisponible = panelProximasVencer.ClientSize.Width - 50;

            Panel panelTarea = new Panel
            {
                Width = anchoDisponible,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(12),
                Tag = idTarea,
                BorderStyle = BorderStyle.None
            };

            panelTarea.Paint += (s, e) =>
            {
                using (Pen borderPen = new Pen(Color.FromArgb(229, 231, 235), 1))
                {
                    e.Graphics.DrawRectangle(borderPen,
                        0, 0,
                        panelTarea.Width - 1,
                        panelTarea.Height - 1);
                }
            };

            Label lblIcono = new Label
            {
                Text = "📅",
                Font = new Font("Segoe UI", 13),
                Location = new Point(12, 20),
                AutoSize = true
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(50, 12),
                AutoSize = true,
                MaximumSize = new Size(anchoDisponible - 110, 0)
            };

            Label lblFecha = new Label
            {
                Text = fecha,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(50, 35),
                AutoSize = true
            };

            panelTarea.Controls.AddRange(new Control[] { lblIcono, lblTitulo, lblFecha });

            panelTarea.MouseEnter += (s, e) => panelTarea.BackColor = Color.FromArgb(249, 250, 251);
            panelTarea.MouseLeave += (s, e) => panelTarea.BackColor = Color.White;
            panelTarea.Cursor = Cursors.Hand;

            return panelTarea;
        }

        #endregion

        #region Progreso por Proyecto (⭐ BARRAS MEJORADAS)

        private void CargarProgresoProyectos()
        {
            if (panelProgresoPorProyecto == null) return;

            panelProgresoPorProyecto.Controls.Clear();
            panelProgresoPorProyecto.SuspendLayout();
            panelProgresoPorProyecto.AutoScroll = true;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            p.IdProyecto,
                            p.Nombre,
                            p.Color,
                            COUNT(t.IdTarea) as TotalTareas,
                            SUM(CASE WHEN t.Completada = 1 THEN 1 ELSE 0 END) as TareasCompletadas
                        FROM Proyectos p
                        LEFT JOIN Tareas t ON p.IdProyecto = t.IdProyecto
                        WHERE p.Activo = 1 
                        AND p.IdUsuario = @IdUsuario
                        GROUP BY p.IdProyecto, p.Nombre, p.Color
                        HAVING COUNT(t.IdTarea) > 0
                        ORDER BY p.Nombre";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool hayProyectos = false;
                            int posicionY = 10;

                            while (reader.Read())
                            {
                                hayProyectos = true;

                                string nombre = reader["Nombre"].ToString();
                                string colorHex = reader["Color"].ToString();
                                int total = Convert.ToInt32(reader["TotalTareas"]);
                                int completadas = reader["TareasCompletadas"] != DBNull.Value ?
                                    Convert.ToInt32(reader["TareasCompletadas"]) : 0;

                                Color color = ObtenerColorDesdeHex(colorHex);

                                Panel progresoPanel = CrearBarraProgresoMejorada(
                                    nombre,
                                    completadas,
                                    total,
                                    color
                                );

                                progresoPanel.Location = new Point(10, posicionY);
                                progresoPanel.Width = panelProgresoPorProyecto.ClientSize.Width - 30;
                                posicionY += progresoPanel.Height + 10;

                                panelProgresoPorProyecto.Controls.Add(progresoPanel);
                            }

                            if (!hayProyectos)
                            {
                                MostrarMensajeVacio(panelProgresoPorProyecto, "No hay proyectos con tareas");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar progreso: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            panelProgresoPorProyecto.ResumeLayout();
        }

        private Panel CrearBarraProgresoMejorada(string nombreProyecto, int completadas, int total, Color colorBarra)
        {
            int anchoDisponible = panelProgresoPorProyecto.ClientSize.Width - 50;

            Panel contenedor = new Panel
            {
                Width = anchoDisponible,
                Height = 65,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 8)
            };

            // Nombre del proyecto
            Label lblNombre = new Label
            {
                Text = nombreProyecto,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(0, 8),
                Width = 120,
                Height = 20,
                ForeColor = Color.FromArgb(31, 41, 55),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Contador
            Label lblContador = new Label
            {
                Text = $"{completadas}/{total}",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = colorBarra,
                Width = 50,
                Height = 26,
                Location = new Point(0, 8),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };

            contenedor.Resize += (s, e) =>
            {
                lblContador.Location = new Point(contenedor.Width - 55, 8);
            };

            // Fondo de la barra con efecto de sombra
            Panel panelBarraFondo = new Panel
            {
                Height = 26,
                Location = new Point(130, 5),
                BackColor = Color.White,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            contenedor.Resize += (s, e) =>
            {
                panelBarraFondo.Width = contenedor.Width - 195;
            };

            // Dibujar fondo con gradiente sutil
            panelBarraFondo.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (GraphicsPath path = new GraphicsPath())
                {
                    int radius = 13;
                    if (panelBarraFondo.Width > radius * 2 && panelBarraFondo.Height > radius * 2)
                    {
                        path.AddArc(0, 0, radius, radius, 180, 90);
                        path.AddArc(panelBarraFondo.Width - radius, 0, radius, radius, 270, 90);
                        path.AddArc(panelBarraFondo.Width - radius, panelBarraFondo.Height - radius, radius, radius, 0, 90);
                        path.AddArc(0, panelBarraFondo.Height - radius, radius, radius, 90, 90);
                        path.CloseFigure();

                        // Gradiente de fondo
                        using (PathGradientBrush shadowBrush = new PathGradientBrush(path))
                        {
                            shadowBrush.CenterColor = Color.FromArgb(249, 250, 251);
                            shadowBrush.SurroundColors = new[] { Color.FromArgb(243, 244, 246) };
                            e.Graphics.FillPath(shadowBrush, path);
                        }

                        // Borde sutil
                        using (Pen borderPen = new Pen(Color.FromArgb(229, 231, 235), 1))
                        {
                            e.Graphics.DrawPath(borderPen, path);
                        }

                        panelBarraFondo.Region = new Region(path);
                    }
                }
            };

            // Barra de progreso con gradiente y brillo
            double porcentaje = total > 0 ? (double)completadas / total : 0;
            Panel panelBarra = new Panel
            {
                Height = 26,
                BackColor = Color.Transparent,
                Location = new Point(0, 0)
            };

            panelBarraFondo.Resize += (s, e) =>
            {
                panelBarra.Width = Math.Max(26, (int)(panelBarraFondo.Width * porcentaje));
            };

            // ⭐ AQUÍ ESTÁ LA MAGIA: Gradiente vertical + brillo superior
            panelBarra.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                if (panelBarra.Width > 10 && panelBarra.Height > 10)
                {
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        int radius = 13;
                        path.AddArc(0, 0, radius, radius, 180, 90);

                        if (porcentaje >= 0.99)
                        {
                            path.AddArc(panelBarra.Width - radius, 0, radius, radius, 270, 90);
                            path.AddArc(panelBarra.Width - radius, panelBarra.Height - radius, radius, radius, 0, 90);
                        }
                        else
                        {
                            path.AddLine(panelBarra.Width, 0, panelBarra.Width, panelBarra.Height);
                        }

                        path.AddArc(0, panelBarra.Height - radius, radius, radius, 90, 90);
                        path.CloseFigure();

                        // ⭐ Gradiente vertical (claro arriba, oscuro abajo)
                        using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                            new Rectangle(0, 0, panelBarra.Width, panelBarra.Height),
                            AclararColor(colorBarra, 20),
                            OscurecerColor(colorBarra, 15),
                            90f))
                        {
                            e.Graphics.FillPath(gradientBrush, path);
                        }

                        // ⭐ Brillo superior semi-transparente
                        using (GraphicsPath topShine = new GraphicsPath())
                        {
                            topShine.AddArc(0, 0, radius, radius, 180, 90);
                            if (porcentaje >= 0.99)
                            {
                                topShine.AddArc(panelBarra.Width - radius, 0, radius, radius, 270, 90);
                                topShine.AddLine(panelBarra.Width, 0, panelBarra.Width, panelBarra.Height / 2);
                            }
                            else
                            {
                                topShine.AddLine(panelBarra.Width, 0, panelBarra.Width, panelBarra.Height / 2);
                            }
                            topShine.AddLine(0, panelBarra.Height / 2, 0, radius);

                            using (LinearGradientBrush shineBrush = new LinearGradientBrush(
                                new Rectangle(0, 0, panelBarra.Width, panelBarra.Height / 2),
                                Color.FromArgb(40, 255, 255, 255),
                                Color.FromArgb(0, 255, 255, 255),
                                90f))
                            {
                                e.Graphics.FillPath(shineBrush, topShine);
                            }
                        }

                        panelBarra.Region = new Region(path);
                    }
                }
            };

            panelBarraFondo.Controls.Add(panelBarra);
            contenedor.Controls.AddRange(new Control[] { lblNombre, panelBarraFondo, lblContador });

            return contenedor;
        }

        #endregion

        #region Utilidades

        private void MostrarMensajeVacio(Panel panel, string mensaje)
        {
            Label lblMensaje = new Label
            {
                Text = mensaje,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(156, 163, 175),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Width = panel.Width - 40,
                Height = 50,
                Location = new Point(20, 20)
            };

            panel.Controls.Add(lblMensaje);
        }

        private Color ObtenerColorDesdeHex(string hex)
        {
            try
            {
                hex = hex.Replace("#", "");
                int r = Convert.ToInt32(hex.Substring(0, 2), 16);
                int g = Convert.ToInt32(hex.Substring(2, 2), 16);
                int b = Convert.ToInt32(hex.Substring(4, 2), 16);
                return Color.FromArgb(r, g, b);
            }
            catch
            {
                return Color.FromArgb(59, 130, 246);
            }
        }

        // ⭐ MÉTODOS AUXILIARES PARA EFECTOS DE COLOR (De UcReports)
        private Color AclararColor(Color color, int cantidad)
        {
            return Color.FromArgb(
                Math.Min(255, color.R + cantidad),
                Math.Min(255, color.G + cantidad),
                Math.Min(255, color.B + cantidad)
            );
        }

        private Color OscurecerColor(Color color, int cantidad)
        {
            return Color.FromArgb(
                Math.Max(0, color.R - cantidad),
                Math.Max(0, color.G - cantidad),
                Math.Max(0, color.B - cantidad)
            );
        }

        #endregion

        #region Eventos de los Labels

        private void lblNumeroPendientes_Load(object sender, EventArgs e) { }
        private void lblNumeroCompletadas_Load(object sender, EventArgs e) { }
        private void lblNumeroVencer_Load(object sender, EventArgs e) { }
        private void lblNumeroProyectos_Load(object sender, EventArgs e) { }

        #endregion
    }
}