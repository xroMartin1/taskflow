using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class FormProyecto : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["TaskFlowDB"].ConnectionString;
        private int? idProyecto = null; // null = nuevo, con valor = editar
        private Color colorSeleccionado = Color.FromArgb(59, 130, 246); // Azul por defecto

        private TextBox txtNombre;
        private Panel panelColorSeleccionado;
        private FlowLayoutPanel panelColores;
        private Button btnGuardar;
        private Button btnCancelar;

        // Paleta de colores predefinidos
        private Color[] coloresPaleta = new Color[]
        {
            Color.FromArgb(59, 130, 246),   // Azul
            Color.FromArgb(34, 197, 94),    // Verde
            Color.FromArgb(249, 115, 22),   // Naranja
            Color.FromArgb(239, 68, 68),    // Rojo
            Color.FromArgb(168, 85, 247),   // Púrpura
            Color.FromArgb(236, 72, 153),   // Rosa
            Color.FromArgb(14, 165, 233),   // Cyan
            Color.FromArgb(234, 179, 8),    // Amarillo
            Color.FromArgb(99, 102, 241),   // Índigo
            Color.FromArgb(20, 184, 166),   // Teal
            Color.FromArgb(132, 204, 22),   // Lima
            Color.FromArgb(251, 146, 60)    // Naranja claro
        };

        public FormProyecto()
        {
            InitializeComponent();
            InicializarFormulario();
        }

        public FormProyecto(int idProyectoEditar) : this()
        {
            this.idProyecto = idProyectoEditar;
            this.Text = "Editar Proyecto";
            CargarDatosProyecto();
        }

        private void InicializarFormulario()
        {
            // Configuración del formulario
            this.Text = "Nuevo Proyecto";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            // Label título
            Label lblTitulo = new Label
            {
                Text = idProyecto == null ? "Crear Nuevo Proyecto" : "Editar Proyecto",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(30, 30),
                AutoSize = true
            };

            // Label Nombre
            Label lblNombre = new Label
            {
                Text = "Nombre del Proyecto",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(55, 65, 81),
                Location = new Point(30, 80),
                AutoSize = true
            };

            // TextBox Nombre
            txtNombre = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(30, 105),
                Width = 420,
                Height = 35
            };

            // Label Color
            Label lblColor = new Label
            {
                Text = "Color del Proyecto",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(55, 65, 81),
                Location = new Point(30, 160),
                AutoSize = true
            };

            // Panel para mostrar el color seleccionado
            panelColorSeleccionado = new Panel
            {
                Width = 60,
                Height = 60,
                Location = new Point(30, 190),
                BackColor = colorSeleccionado,
                BorderStyle = BorderStyle.FixedSingle
            };

            // FlowLayoutPanel para los colores
            panelColores = new FlowLayoutPanel
            {
                Location = new Point(110, 190),
                Width = 340,
                Height = 120,
                AutoScroll = false,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };

            // Agregar botones de color
            foreach (Color color in coloresPaleta)
            {
                Panel btnColor = new Panel
                {
                    Width = 40,
                    Height = 40,
                    BackColor = color,
                    Margin = new Padding(5),
                    Cursor = Cursors.Hand,
                    Tag = color
                };

                btnColor.Click += BtnColor_Click;
                btnColor.MouseEnter += (s, e) =>
                {
                    Panel p = s as Panel;
                    p.BorderStyle = BorderStyle.FixedSingle;
                };
                btnColor.MouseLeave += (s, e) =>
                {
                    Panel p = s as Panel;
                    if ((Color)p.Tag != colorSeleccionado)
                        p.BorderStyle = BorderStyle.None;
                };

                panelColores.Controls.Add(btnColor);
            }

            // Botón Cancelar
            btnCancelar = new Button
            {
                Text = "Cancelar",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Width = 120,
                Height = 40,
                Location = new Point(210, 350),
                BackColor = Color.FromArgb(243, 244, 246),
                ForeColor = Color.FromArgb(55, 65, 81),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += BtnCancelar_Click;

            // Botón Guardar
            btnGuardar = new Button
            {
                Text = "Guardar",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Width = 120,
                Height = 40,
                Location = new Point(340, 350),
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            // Agregar controles al formulario
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblColor);
            this.Controls.Add(panelColorSeleccionado);
            this.Controls.Add(panelColores);
            this.Controls.Add(btnCancelar);
            this.Controls.Add(btnGuardar);
        }

        private void BtnColor_Click(object sender, EventArgs e)
        {
            Panel panelColor = sender as Panel;
            colorSeleccionado = (Color)panelColor.Tag;
            panelColorSeleccionado.BackColor = colorSeleccionado;

            // Actualizar bordes de todos los paneles
            foreach (Panel p in panelColores.Controls)
            {
                p.BorderStyle = ((Color)p.Tag == colorSeleccionado) ?
                    BorderStyle.FixedSingle : BorderStyle.None;
            }
        }

        private void CargarDatosProyecto()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Nombre, Color FROM Proyectos WHERE IdProyecto = @IdProyecto";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdProyecto", idProyecto);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtNombre.Text = reader["Nombre"].ToString();
                                string colorHex = reader["Color"].ToString();
                                colorSeleccionado = ObtenerColorDesdeHex(colorHex);
                                panelColorSeleccionado.BackColor = colorSeleccionado;

                                // Marcar el color seleccionado
                                foreach (Panel p in panelColores.Controls)
                                {
                                    if ((Color)p.Tag == colorSeleccionado)
                                        p.BorderStyle = BorderStyle.FixedSingle;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar proyecto: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validar
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor ingresa un nombre para el proyecto",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query;

                    if (idProyecto == null)
                    {
                        // Crear nuevo proyecto
                        query = @"INSERT INTO Proyectos (Nombre, Color, Activo, FechaCreacion, IdUsuario) 
                                 VALUES (@Nombre, @Color, 1, GETDATE(), @IdUsuario)";
                    }
                    else
                    {
                        // Actualizar proyecto existente
                        query = @"UPDATE Proyectos 
                                 SET Nombre = @Nombre, Color = @Color 
                                 WHERE IdProyecto = @IdProyecto";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Color", ColorToHex(colorSeleccionado));

                        if (idProyecto == null)
                            cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);
                        else
                            cmd.Parameters.AddWithValue("@IdProyecto", idProyecto);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    idProyecto == null ? "Proyecto creado exitosamente" : "Proyecto actualizado exitosamente",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar proyecto: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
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

        private string ColorToHex(Color color)
        {
            return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }

        private void FormProyecto_Load(object sender, EventArgs e)
        {

        }
    }
}