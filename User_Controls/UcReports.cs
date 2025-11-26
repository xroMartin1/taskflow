using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace TaskFlow.User_Controls
{
    public partial class UcReports : UserControl
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["TaskFlowDB"].ConnectionString;

        public UcReports()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CargarReportes();
        }

        private void CargarReportes()
        {
            // ✅ Verificar sesión activa
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("No hay sesión activa. Por favor, inicia sesión nuevamente.",
                    "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CargarEstadisticasGenerales();
            CargarTareasPorProyecto();
            CargarDistribucionPorEstado();
            CargarProductividad();
        }

        #region Estadísticas Generales

        private void CargarEstadisticasGenerales()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Total de tareas creadas
                    string queryTotal = @"
                        SELECT COUNT(*) 
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE p.IdUsuario = @IdUsuario 
                        AND p.Activo = 1";

                    using (SqlCommand cmd = new SqlCommand(queryTotal, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);
                        int total = (int)cmd.ExecuteScalar();

                        if (lblNumeroTotalCreadas != null)
                        {
                            lblNumeroTotalCreadas.Text = total.ToString();
                            lblNumeroTotalCreadas.Refresh();
                        }
                    }

                    // Tareas completadas
                    string queryCompletadas = @"
                        SELECT COUNT(*) 
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE t.Completada = 1 
                        AND p.IdUsuario = @IdUsuario 
                        AND p.Activo = 1";

                    using (SqlCommand cmd = new SqlCommand(queryCompletadas, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);
                        int completadas = (int)cmd.ExecuteScalar();

                        if (lblNumeroCompletadas != null)
                        {
                            lblNumeroCompletadas.Text = completadas.ToString();
                            lblNumeroCompletadas.Refresh();
                        }

                        // Calcular % de completitud
                        int total = Convert.ToInt32(lblNumeroTotalCreadas.Text);
                        double porcentaje = total > 0 ? ((double)completadas / total) * 100 : 0;

                        if (lblNumeroCompletud != null)
                        {
                            lblNumeroCompletud.Text = $"{porcentaje:F0}%";
                            lblNumeroCompletud.Refresh();
                        }
                    }

                    // Promedio de tareas por día (últimos 30 días)
                    string queryPromedio = @"
                        SELECT COUNT(*) 
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE t.Completada = 1 
                        AND t.FechaCreacion >= DATEADD(DAY, -30, GETDATE())
                        AND p.IdUsuario = @IdUsuario 
                        AND p.Activo = 1";

                    using (SqlCommand cmd = new SqlCommand(queryPromedio, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);
                        int tareasUltimos30Dias = (int)cmd.ExecuteScalar();
                        double promedio = tareasUltimos30Dias / 30.0;

                        if (lblNumeroPromedioPorDia != null)
                        {
                            lblNumeroPromedioPorDia.Text = promedio.ToString("F1");
                            lblNumeroPromedioPorDia.Refresh();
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

        #region Tareas por Proyecto (Gráfico de Barras)

        private void CargarTareasPorProyecto()
        {
            if (panelTareasPorProyecto == null) return;

            panelTareasPorProyecto.Controls.Clear();
            panelTareasPorProyecto.SuspendLayout();
            panelTareasPorProyecto.AutoScroll = true;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            p.Nombre,
                            p.Color,
                            COUNT(t.IdTarea) as TotalTareas
                        FROM Proyectos p
                        LEFT JOIN Tareas t ON p.IdProyecto = t.IdProyecto
                        WHERE p.Activo = 1 
                        AND p.IdUsuario = @IdUsuario
                        GROUP BY p.IdProyecto, p.Nombre, p.Color
                        HAVING COUNT(t.IdTarea) > 0
                        ORDER BY TotalTareas DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            var datos = new System.Collections.Generic.List<(string nombre, Color color, int total)>();
                            int maxTareas = 0;

                            while (reader.Read())
                            {
                                string nombre = reader["Nombre"].ToString();
                                string colorHex = reader["Color"].ToString();
                                int total = Convert.ToInt32(reader["TotalTareas"]);

                                Color color = ObtenerColorDesdeHex(colorHex);
                                datos.Add((nombre, color, total));

                                if (total > maxTareas)
                                    maxTareas = total;
                            }

                            if (datos.Count > 0)
                            {
                                int posicionY = 20;

                                foreach (var dato in datos)
                                {
                                    Panel barraPanel = CrearBarraProyecto(
                                        dato.nombre,
                                        dato.total,
                                        maxTareas,
                                        dato.color
                                    );

                                    barraPanel.Location = new Point(20, posicionY);
                                    barraPanel.Width = panelTareasPorProyecto.ClientSize.Width - 50;
                                    posicionY += barraPanel.Height + 15;

                                    panelTareasPorProyecto.Controls.Add(barraPanel);
                                }
                            }
                            else
                            {
                                MostrarMensajeVacio(panelTareasPorProyecto, "No hay datos de proyectos");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tareas por proyecto: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            panelTareasPorProyecto.ResumeLayout();
        }

        private Panel CrearBarraProyecto(string nombre, int cantidad, int maximo, Color colorBarra)
        {
            Panel contenedor = new Panel
            {
                Height = 55,
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Padding = new Padding(0, 8, 0, 8)
            };

            // Nombre del proyecto con mejor estilo
            Label lblNombre = new Label
            {
                Text = nombre,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(0, 15),
                Width = 120,
                Height = 20,
                ForeColor = Color.FromArgb(31, 41, 55),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Contenedor de la barra con sombra
            Panel panelBarraFondo = new Panel
            {
                Height = 26,
                Location = new Point(130, 12),
                BackColor = Color.White,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            // Calcular ancho después de agregar al contenedor
            contenedor.Resize += (s, e) =>
            {
                panelBarraFondo.Width = contenedor.Width - 190;
            };

            // Dibujar fondo con sombra y borde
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

                        // Sombra interior sutil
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

            // Barra de progreso (proporcional al máximo)
            double porcentaje = maximo > 0 ? (double)cantidad / maximo : 0;
            Panel panelBarra = new Panel
            {
                Height = 26,
                BackColor = Color.Transparent,
                Location = new Point(0, 0)
            };

            // Actualizar ancho de la barra cuando cambie el fondo
            panelBarraFondo.Resize += (s, e) =>
            {
                panelBarra.Width = Math.Max(26, (int)(panelBarraFondo.Width * porcentaje));
            };

            // Dibujar barra con gradiente hermoso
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

                        // Gradiente vertical suave
                        using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                            new Rectangle(0, 0, panelBarra.Width, panelBarra.Height),
                            AclararColor(colorBarra, 20),
                            OscurecerColor(colorBarra, 15),
                            90f))
                        {
                            e.Graphics.FillPath(gradientBrush, path);
                        }

                        // Brillo superior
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

            // Número de tareas con mejor estilo
            Label lblCantidad = new Label
            {
                Text = cantidad.ToString(),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = colorBarra,
                Width = 50,
                Height = 26,
                Location = new Point(0, 12),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };

            contenedor.Resize += (s, e) =>
            {
                lblCantidad.Location = new Point(contenedor.Width - 60, 12);
            };

            panelBarraFondo.Controls.Add(panelBarra);
            contenedor.Controls.AddRange(new Control[] { lblNombre, panelBarraFondo, lblCantidad });

            return contenedor;
        }

        #endregion

        #region Distribución por Estado (Gráfico de Barras)

        private void CargarDistribucionPorEstado()
        {
            if (panelDistribucionPorEstado == null) return;

            panelDistribucionPorEstado.Controls.Clear();
            panelDistribucionPorEstado.SuspendLayout();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            CASE 
                                WHEN t.Completada = 1 THEN 'Completadas'
                                WHEN t.FechaLimite IS NOT NULL AND t.FechaLimite < CAST(GETDATE() AS DATE) THEN 'Vencidas'
                                ELSE 'Pendientes'
                            END as Estado,
                            COUNT(*) as Cantidad
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE p.IdUsuario = @IdUsuario 
                        AND p.Activo = 1
                        GROUP BY 
                            CASE 
                                WHEN t.Completada = 1 THEN 'Completadas'
                                WHEN t.FechaLimite IS NOT NULL AND t.FechaLimite < CAST(GETDATE() AS DATE) THEN 'Vencidas'
                                ELSE 'Pendientes'
                            END";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            var datos = new System.Collections.Generic.Dictionary<string, int>
                            {
                                { "Pendientes", 0 },
                                { "Completadas", 0 },
                                { "Vencidas", 0 }
                            };

                            int maxCantidad = 0;

                            while (reader.Read())
                            {
                                string estado = reader["Estado"].ToString();
                                int cantidad = Convert.ToInt32(reader["Cantidad"]);
                                datos[estado] = cantidad;

                                if (cantidad > maxCantidad)
                                    maxCantidad = cantidad;
                            }

                            int posicionY = 20;

                            // Pendientes
                            if (datos["Pendientes"] > 0 || maxCantidad > 0)
                            {
                                Panel barraPendientes = CrearBarraEstado(
                                    "Pendientes",
                                    datos["Pendientes"],
                                    maxCantidad,
                                    Color.FromArgb(59, 130, 246) // Azul
                                );
                                panelDistribucionPorEstado.Controls.Add(barraPendientes);
                            }

                            // Completadas
                            if (datos["Completadas"] > 0 || maxCantidad > 0)
                            {
                                Panel barraCompletadas = CrearBarraEstado(
                                    "Completadas",
                                    datos["Completadas"],
                                    maxCantidad,
                                    Color.FromArgb(34, 197, 94) // Verde
                                );
                                panelDistribucionPorEstado.Controls.Add(barraCompletadas);
                            }

                            // Vencidas
                            if (datos["Vencidas"] > 0 || maxCantidad > 0)
                            {
                                Panel barraVencidas = CrearBarraEstado(
                                    "Vencidas",
                                    datos["Vencidas"],
                                    maxCantidad,
                                    Color.FromArgb(239, 68, 68) // Rojo
                                );
                                panelDistribucionPorEstado.Controls.Add(barraVencidas);
                            }

                            if (maxCantidad == 0)
                            {
                                MostrarMensajeVacio(panelDistribucionPorEstado, "No hay tareas registradas");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar distribución por estado: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            panelDistribucionPorEstado.ResumeLayout();
        }

        private Panel CrearBarraEstado(string estado, int cantidad, int maximo, Color colorBarra)
        {
            Panel contenedor = new Panel
            {
                Height = 55,
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Padding = new Padding(0, 8, 0, 8)
            };

            // Etiqueta del estado con mejor estilo
            Label lblEstado = new Label
            {
                Text = estado,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(0, 15),
                Width = 100,
                Height = 20,
                ForeColor = Color.FromArgb(31, 41, 55),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Fondo de la barra con sombra
            Panel panelBarraFondo = new Panel
            {
                Height = 26,
                Location = new Point(110, 12),
                BackColor = Color.White,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };

            // Calcular ancho después de agregar al contenedor
            contenedor.Resize += (s, e) =>
            {
                panelBarraFondo.Width = contenedor.Width - 170;
            };

            // Dibujar fondo con sombra y borde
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

                        // Sombra interior sutil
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

            // Barra de progreso con gradiente
            double porcentaje = maximo > 0 ? (double)cantidad / maximo : 0;
            Panel panelBarra = new Panel
            {
                Height = 26,
                BackColor = Color.Transparent,
                Location = new Point(0, 0)
            };

            // Actualizar ancho de la barra cuando cambie el fondo
            panelBarraFondo.Resize += (s, e) =>
            {
                panelBarra.Width = Math.Max(26, (int)(panelBarraFondo.Width * porcentaje));
            };

            // Dibujar barra con gradiente hermoso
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

                        // Gradiente vertical suave
                        using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                            new Rectangle(0, 0, panelBarra.Width, panelBarra.Height),
                            AclararColor(colorBarra, 20),
                            OscurecerColor(colorBarra, 15),
                            90f))
                        {
                            e.Graphics.FillPath(gradientBrush, path);
                        }

                        // Brillo superior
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

            // Cantidad con mejor estilo
            Label lblCantidad = new Label
            {
                Text = cantidad.ToString(),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = colorBarra,
                Width = 50,
                Height = 26,
                Location = new Point(0, 12),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };

            contenedor.Resize += (s, e) =>
            {
                lblCantidad.Location = new Point(contenedor.Width - 60, 12);
            };

            panelBarraFondo.Controls.Add(panelBarra);
            contenedor.Controls.AddRange(new Control[] { lblEstado, panelBarraFondo, lblCantidad });

            return contenedor;
        }

        #endregion

        #region Productividad (Últimos 7 días)

        private void CargarProductividad()
        {
            if (panelProductividad == null) return;

            panelProductividad.Paint -= PanelProductividad_Paint;
            panelProductividad.Paint += PanelProductividad_Paint;
            panelProductividad.Invalidate();
        }

        private void PanelProductividad_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            CAST(t.FechaCreacion AS DATE) as Fecha,
                            COUNT(CASE WHEN t.Completada = 1 THEN 1 END) as Completadas
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE t.FechaCreacion >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
                        AND p.IdUsuario = @IdUsuario 
                        AND p.Activo = 1
                        GROUP BY CAST(t.FechaCreacion AS DATE)
                        ORDER BY Fecha";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);

                        var datos = new System.Collections.Generic.Dictionary<DateTime, int>();

                        // Inicializar últimos 7 días con 0
                        for (int i = 6; i >= 0; i--)
                        {
                            datos[DateTime.Today.AddDays(-i)] = 0;
                        }

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime fecha = Convert.ToDateTime(reader["Fecha"]);
                                int completadas = Convert.ToInt32(reader["Completadas"]);
                                datos[fecha] = completadas;
                            }
                        }

                        DibujarGraficoLineas(e.Graphics, datos);
                    }
                }
            }
            catch (Exception ex)
            {
                // Dibujar mensaje de error en el panel
                e.Graphics.DrawString($"Error: {ex.Message}",
                    new Font("Segoe UI", 9),
                    Brushes.Red,
                    new PointF(20, 20));
            }
        }

        private void DibujarGraficoLineas(Graphics g, System.Collections.Generic.Dictionary<DateTime, int> datos)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int padding = 40;
            int width = panelProductividad.Width - (padding * 2);
            int height = panelProductividad.Height - (padding * 2);

            // Encontrar valor máximo
            int maxValor = datos.Values.Max();
            if (maxValor == 0) maxValor = 5; // Escala mínima

            // Dibujar ejes
            using (Pen penEje = new Pen(Color.FromArgb(209, 213, 219), 2))
            {
                // Eje Y
                g.DrawLine(penEje, padding, padding, padding, padding + height);
                // Eje X
                g.DrawLine(penEje, padding, padding + height, padding + width, padding + height);
            }

            // Dibujar datos
            var datosOrdenados = datos.OrderBy(d => d.Key).ToList();
            int puntos = datosOrdenados.Count;

            if (puntos > 1)
            {
                float espaciado = (float)width / (puntos - 1);

                // Crear puntos para la línea
                PointF[] puntosLinea = new PointF[puntos];

                for (int i = 0; i < puntos; i++)
                {
                    float x = padding + (i * espaciado);
                    float y = padding + height - ((float)datosOrdenados[i].Value / maxValor * height);

                    puntosLinea[i] = new PointF(x, y);

                    // Dibujar punto
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(59, 130, 246)))
                    {
                        g.FillEllipse(brush, x - 4, y - 4, 8, 8);
                    }

                    // Dibujar etiqueta del día
                    string dia = datosOrdenados[i].Key.ToString("dd/MM");
                    using (Font font = new Font("Segoe UI", 8))
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(107, 114, 128)))
                    {
                        SizeF tamaño = g.MeasureString(dia, font);
                        g.DrawString(dia, font, brush, x - (tamaño.Width / 2), padding + height + 10);
                    }

                    // Dibujar valor
                    using (Font font = new Font("Segoe UI", 8, FontStyle.Bold))
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(59, 130, 246)))
                    {
                        string valor = datosOrdenados[i].Value.ToString();
                        SizeF tamaño = g.MeasureString(valor, font);
                        g.DrawString(valor, font, brush, x - (tamaño.Width / 2), y - 20);
                    }
                }

                // Dibujar línea conectando puntos
                using (Pen penLinea = new Pen(Color.FromArgb(59, 130, 246), 2))
                {
                    g.DrawLines(penLinea, puntosLinea);
                }

                // Dibujar área bajo la línea (opcional, semi-transparente)
                if (puntosLinea.Length >= 2)
                {
                    PointF[] puntosArea = new PointF[puntos + 2];
                    Array.Copy(puntosLinea, puntosArea, puntos);
                    puntosArea[puntos] = new PointF(puntosLinea[puntos - 1].X, padding + height);
                    puntosArea[puntos + 1] = new PointF(puntosLinea[0].X, padding + height);

                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(50, 59, 130, 246)))
                    {
                        g.FillPolygon(brush, puntosArea);
                    }
                }
            }

            // Dibujar título
            using (Font font = new Font("Segoe UI", 10, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(55, 65, 81)))
            {
                g.DrawString("Tareas completadas por día", font, brush, padding, 10);
            }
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

        // Métodos auxiliares para efectos de color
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
    }
}