using System.Configuration;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;

namespace TaskFlow
{
    public partial class Login : Form
    {

        private string connectionString = ConfigurationManager.ConnectionStrings["TaskFlowDB"].ConnectionString;

        private Panel barraTitulo;
        private Button btnCerrar;
        private Button btnMinimizar;


        public Login()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            
            CrearBarraTituloPersonalizada();

        }

        private void CrearBarraTituloPersonalizada()
        {
            barraTitulo = new Panel
            {
                Height = 45,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(59, 130, 246),
                Cursor = Cursors.Hand,
                Name = "barraTitulo"
            };

            // Gradiente
            barraTitulo.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    barraTitulo.ClientRectangle,
                    Color.FromArgb(59, 130, 246),
                    Color.FromArgb(37, 99, 235),
                    90f))
                {
                    e.Graphics.FillRectangle(brush, barraTitulo.ClientRectangle);
                }
            };

            

            // Título
            Label lblTitulo = new Label
            {
                Text = "TaskFlow",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(50, 12),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            PictureBox pbIcono = new PictureBox
            {
                Image = Properties.Resources.LogoTaskFlow__1_, // Nombre de tu recurso
                Size = new Size(30, 30),
                Location = new Point(10, 7),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            // Agregar eventos de arrastre
            pbIcono.MouseDown += BarraTitulo_MouseDown;
            pbIcono.MouseMove += BarraTitulo_MouseMove;
            pbIcono.MouseUp += BarraTitulo_MouseUp;

            // Cambiar en la línea donde agregas los controles:
            barraTitulo.Controls.AddRange(new Control[] { pbIcono, lblTitulo, btnMinimizar, btnCerrar });

            // Agregar la barra primero
            this.Controls.Add(barraTitulo);
            barraTitulo.BringToFront();

            // IMPORTANTE: Esperar a que se establezca el ancho correcto
            barraTitulo.ClientSizeChanged += (s, e) =>
            {
                AjustarPosicionBotones();
            };

            // Botón Cerrar con X dibujada
            btnCerrar = new Button
            {
                Text = "",
                Size = new Size(45, 45),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TabStop = false,
                Name = "btnCerrar"
            };
            btnCerrar.FlatAppearance.BorderSize = 0;

            // Dibujar X
            btnCerrar.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.White, 2))
                {
                    int padding = 14;
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawLine(pen, padding, padding, btnCerrar.Width - padding, btnCerrar.Height - padding);
                    e.Graphics.DrawLine(pen, btnCerrar.Width - padding, padding, padding, btnCerrar.Height - padding);
                }
            };

            btnCerrar.Click += (s, e) => Application.Exit();
            btnCerrar.MouseEnter += (s, e) =>
            {
                btnCerrar.BackColor = Color.FromArgb(220, 38, 38);
                btnCerrar.Invalidate();
            };
            btnCerrar.MouseLeave += (s, e) =>
            {
                btnCerrar.BackColor = Color.Transparent;
                btnCerrar.Invalidate();
            };

            // Botón Minimizar con línea dibujada
            btnMinimizar = new Button
            {
                Text = "",
                Size = new Size(45, 45),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TabStop = false,
                Name = "btnMinimizar"
            };
            btnMinimizar.FlatAppearance.BorderSize = 0;

            // Dibujar línea de minimizar
            btnMinimizar.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.White, 2))
                {
                    int y = btnMinimizar.Height / 2;
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawLine(pen, 12, y, btnMinimizar.Width - 12, y);
                }
            };

            btnMinimizar.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            btnMinimizar.MouseEnter += (s, e) =>
            {
                btnMinimizar.BackColor = Color.FromArgb(37, 99, 235);
                btnMinimizar.Invalidate();
            };
            btnMinimizar.MouseLeave += (s, e) =>
            {
                btnMinimizar.BackColor = Color.Transparent;
                btnMinimizar.Invalidate();
            };

            // Agregar botones a la barra
            barraTitulo.Controls.AddRange(new Control[] { pbIcono, lblTitulo, btnMinimizar, btnCerrar });

            // Ajustar posición inicial
            AjustarPosicionBotones();

            // Permitir arrastrar
            barraTitulo.MouseDown += BarraTitulo_MouseDown;
            barraTitulo.MouseMove += BarraTitulo_MouseMove;
            barraTitulo.MouseUp += BarraTitulo_MouseUp;

            lblTitulo.MouseDown += BarraTitulo_MouseDown;
            lblTitulo.MouseMove += BarraTitulo_MouseMove;
            lblTitulo.MouseUp += BarraTitulo_MouseUp;

            pbIcono.MouseDown += BarraTitulo_MouseDown;
            pbIcono.MouseMove += BarraTitulo_MouseMove;
            pbIcono.MouseUp += BarraTitulo_MouseUp;
        }

        // Método para ajustar posición de botones
        private void AjustarPosicionBotones()
        {
            if (barraTitulo != null && btnCerrar != null && btnMinimizar != null)
            {
                btnCerrar.Location = new Point(barraTitulo.Width - 45, 0);
                btnMinimizar.Location = new Point(barraTitulo.Width - 90, 0);
            }
        }

        // ====================================
        // Sistema para arrastrar la ventana
        // ====================================
        private bool arrastrando = false;
        private Point puntoInicio;

        private void BarraTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                arrastrando = true;
                puntoInicio = e.Location;
            }
        }

        private void BarraTitulo_MouseMove(object sender, MouseEventArgs e)
        {
            if (arrastrando)
            {
                Point nuevaPosicion = this.PointToScreen(e.Location);
                this.Location = new Point(
                    nuevaPosicion.X - puntoInicio.X,
                    nuevaPosicion.Y - puntoInicio.Y
                );
            }
        }

        private void BarraTitulo_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                arrastrando = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = TxtUsuario.Content.Trim();
            string password = TxtContraseña.Content.Trim();




            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Ingresa usuario y contraseña.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT IdUsuario, PasswordHash FROM Usuarios WHERE Username = @u";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string hash = reader["PasswordHash"].ToString();
                            int idUsuario = (int)reader["IdUsuario"];

                            if (hash == password)
                            {
                                // USA el método Login() de UserSession
                                UserSession.Login(idUsuario, username);

                                // Verificar que se guardó correctamente
                                MessageBox.Show($"DEBUG - Usuario autenticado:\nID: {UserSession.IdUsuario}\nUsername: {UserSession.Username}",
                                    "Debug Login", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                Manager formConfig = new Manager(idUsuario);
                                formConfig.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Contraseña incorrecta.");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Usuario no encontrado.");
                        }
                    }
                }
            }
        }

        private void TxtUsuario_ContentChanged(object sender, EventArgs e)
        {

        }

        private void TxtContraseña_ContentChanged(object sender, EventArgs e)
        {

        }

        private void cuiLabel6_Click(object sender, EventArgs e)
        {
            Register fr = new Register();
            fr.Show();
            this.Hide();
        }
    }
}
