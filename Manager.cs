using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskFlow.User_Controls;

namespace TaskFlow
{
    public partial class Manager : Form
    {
        private int IdUsuario;

        // Lista de todos los botones del navbar
        private List<CuoreUI.Controls.cuiButton> navButtons = new List<CuoreUI.Controls.cuiButton>();

        // Colores para el navbar
        private Color colorActivo = Color.FromArgb(59, 130, 246); // Azul
        private Color colorInactivo = Color.Transparent; // Transparente
        private Color colorHover = Color.FromArgb(243, 244, 246); // Gris muy claro para hover

        private Color textoActivo = Color.White;
        private Color textoInactivo = Color.FromArgb(75, 85, 99); // Gris oscuro
        private Color textoHover = Color.FromArgb(55, 65, 81); // Gris más oscuro para hover

        // Diccionario para guardar los iconos originales de cada botón
        private Dictionary<CuoreUI.Controls.cuiButton, Image> iconosOriginales = new Dictionary<CuoreUI.Controls.cuiButton, Image>();

        // ⭐ CAMPOS PARA LA BARRA DE TÍTULO PERSONALIZADA
        private Panel barraTitulo;
        private Button btnCerrar;
        private Button btnMinimizar;

        public Manager(int Usuario)
        {
            InitializeComponent();

            // Guardar el IdUsuario del parámetro
            IdUsuario = Usuario;

            lblUsuario.Content = $"Bienvenido, {UserSession.Username}";

            // Agregar todos los botones del navbar a la lista
            navButtons.Add(btnDashboard);
            navButtons.Add(btnTask);
            navButtons.Add(btnProjects);
            navButtons.Add(btnReports);

            // Guardar los iconos originales
            GuardarIconosOriginales();

            // Configurar estilo inicial de los botones
            ConfigurarEstiloNavbar();

            // ⭐ CONFIGURAR BARRA DE TÍTULO PERSONALIZADA
            this.FormBorderStyle = FormBorderStyle.None;
            CrearBarraTituloPersonalizada();

            // Cargar Dashboard por defecto y marcarlo como activo
            UcDashboard uc = new UcDashboard();
            addUserControl(uc);
            SeleccionarBoton(btnDashboard);
        }

        #region Barra de Título Personalizada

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

                using (LinearGradientBrush shadow = new LinearGradientBrush(
                    new Rectangle(0, barraTitulo.Height - 3, barraTitulo.Width, 3),
                    Color.FromArgb(30, 0, 0, 0),
                    Color.Transparent,
                    90f))
                {
                    e.Graphics.FillRectangle(shadow, 0, barraTitulo.Height - 3, barraTitulo.Width, 3);
                }
            };

            // Logo
            PictureBox pbIcono = new PictureBox
            {
                Image = Properties.Resources.LogoTaskFlow__1_,
                Size = new Size(30, 30),
                Location = new Point(10, 7),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            pbIcono.MouseEnter += (s, e) =>
            {
                pbIcono.Size = new Size(34, 34);
                pbIcono.Location = new Point(8, 5);
            };
            pbIcono.MouseLeave += (s, e) =>
            {
                pbIcono.Size = new Size(30, 30);
                pbIcono.Location = new Point(10, 7);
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

            // Botón Cerrar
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

            // Botón Minimizar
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

            barraTitulo.ClientSizeChanged += (s, e) =>
            {
                AjustarPosicionBotones();
            };

            barraTitulo.Controls.AddRange(new Control[] { pbIcono, lblTitulo, btnMinimizar, btnCerrar });

            this.Controls.Add(barraTitulo);
            this.Controls.SetChildIndex(barraTitulo, 0);

            AjustarPosicionBotones();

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

        private void AjustarPosicionBotones()
        {
            if (barraTitulo != null && btnCerrar != null && btnMinimizar != null)
            {
                btnCerrar.Location = new Point(barraTitulo.Width - 45, 0);
                btnMinimizar.Location = new Point(barraTitulo.Width - 90, 0);
            }
        }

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

        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x20000;
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        #endregion

        private void GuardarIconosOriginales()
        {
            foreach (CuoreUI.Controls.cuiButton btn in navButtons)
            {
                if (btn.Image != null)
                {
                    iconosOriginales[btn] = (Image)btn.Image.Clone();
                }
            }
        }

        private void ConfigurarEstiloNavbar()
        {
            foreach (CuoreUI.Controls.cuiButton btn in navButtons)
            {
                btn.BackColor = colorInactivo;
                btn.ForeColor = textoInactivo;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                btn.Cursor = Cursors.Hand;
                btn.Padding = new Padding(20, 0, 0, 0);

                btn.MouseEnter += Btn_MouseEnter;
                btn.MouseLeave += Btn_MouseLeave;
            }
        }

        private void Btn_MouseEnter(object sender, EventArgs e)
        {
            var btn = sender as CuoreUI.Controls.cuiButton;

            if (btn.BackColor != colorActivo)
            {
                btn.BackColor = colorHover;
                btn.ForeColor = textoHover;

                if (iconosOriginales.ContainsKey(btn))
                {
                    btn.Image = CambiarColorIcono(iconosOriginales[btn], textoHover);
                }
            }
        }

        private void Btn_MouseLeave(object sender, EventArgs e)
        {
            var btn = sender as CuoreUI.Controls.cuiButton;

            if (btn.BackColor != colorActivo)
            {
                btn.BackColor = colorInactivo;
                btn.ForeColor = textoInactivo;

                if (iconosOriginales.ContainsKey(btn))
                {
                    btn.Image = CambiarColorIcono(iconosOriginales[btn], textoInactivo);
                }
            }
        }

        private void SeleccionarBoton(CuoreUI.Controls.cuiButton botonSeleccionado)
        {
            foreach (CuoreUI.Controls.cuiButton btn in navButtons)
            {
                btn.BackColor = colorInactivo;
                btn.ForeColor = textoInactivo;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

                if (iconosOriginales.ContainsKey(btn))
                {
                    btn.Image = CambiarColorIcono(iconosOriginales[btn], textoInactivo);
                }
            }

            botonSeleccionado.BackColor = colorActivo;
            botonSeleccionado.ForeColor = textoActivo;
            botonSeleccionado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            if (iconosOriginales.ContainsKey(botonSeleccionado))
            {
                botonSeleccionado.Image = CambiarColorIcono(iconosOriginales[botonSeleccionado], textoActivo);
            }
        }

        private Image CambiarColorIcono(Image imagenOriginal, Color nuevoColor)
        {
            if (imagenOriginal == null) return null;

            Bitmap bmp = new Bitmap(imagenOriginal.Width, imagenOriginal.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                ColorMatrix colorMatrix = new ColorMatrix(new float[][]
                {
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 1, 0},
                    new float[] {nuevoColor.R / 255f, nuevoColor.G / 255f, nuevoColor.B / 255f, 0, 1}
                });

                ImageAttributes attributes = new ImageAttributes();
                attributes.SetColorMatrix(colorMatrix);

                g.DrawImage(imagenOriginal,
                    new Rectangle(0, 0, bmp.Width, bmp.Height),
                    0, 0, imagenOriginal.Width, imagenOriginal.Height,
                    GraphicsUnit.Pixel, attributes);
            }

            return bmp;
        }

        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panelContent.Controls.Clear();
            panelContent.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            UcDashboard uc = new UcDashboard();
            addUserControl(uc);
            SeleccionarBoton(btnDashboard);
        }

        private void btnTask_Click(object sender, EventArgs e)
        {
            UcTasks uc = new UcTasks();
            addUserControl(uc);
            SeleccionarBoton(btnTask);
        }

        private void btnProjects_Click(object sender, EventArgs e)
        {
            UcProyects uc = new UcProyects();
            addUserControl(uc);
            SeleccionarBoton(btnProjects);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            UcReports uc = new UcReports();
            addUserControl(uc);
            SeleccionarBoton(btnReports);
        }

        private void cuiLabel3_Load(object sender, EventArgs e)
        {
        }

        private void cuiLabel1_Load(object sender, EventArgs e)
        {
        }

        public int ObtenerIdUsuario()
        {
            return IdUsuario;
        }

        private void BtnCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "¿Estás seguro de que deseas cerrar sesión?",
                "Cerrar Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                CerrarSesion();
            }
        }

        private void CerrarSesion()
        {
            try
            {
                UserSession.Logout();

                MessageBox.Show(
                    "Has cerrado sesión correctamente.",
                    "TaskFlow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Hide();

                Login loginForm = new Login();
                loginForm.ShowDialog();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cerrar sesión: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}