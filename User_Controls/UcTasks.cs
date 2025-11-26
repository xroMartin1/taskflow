using System;
using System.Windows.Forms;
using TaskFlow.App_Code;
using System.Configuration;

namespace TaskFlow.User_Controls
{
    public partial class UcTasks : UserControl
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["TaskFlowDB"].ConnectionString;

        public UcTasks()
        {
            InitializeComponent();
            ConfigurarDataGridView();
        }

        private void ConfigurarDataGridView()
        {
            // Aplicar estilo moderno mejorado
            ModernDataGridView.AplicarEstiloModerno(dataGridViewTareas);

            // Configurar columnas
            ModernDataGridView.ConfigurarColumnasConEstilo(dataGridViewTareas);

            // Eventos para efectos visuales
            dataGridViewTareas.CellPainting += ModernDataGridView.OnCellPainting;
            dataGridViewTareas.CellMouseEnter += ModernDataGridView.OnCellMouseEnter;
            dataGridViewTareas.CellMouseLeave += ModernDataGridView.OnCellMouseLeave;

            // Evento para manejar clicks en acciones
            dataGridViewTareas.CellClick += DataGridViewTareas_CellClick;

            // Evento para manejar cambios en checkbox de estado
            dataGridViewTareas.CellContentClick += DataGridViewTareas_CellContentClick;

            // Cargar tareas del usuario
            CargarTareas();
        }

        public void CargarTareas()
        {
            // VALIDACIÓN: Verificar que haya usuario autenticado
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("No hay sesión activa. Por favor, inicia sesión nuevamente.",
                    "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridViewTareas.Rows.Clear();
                return;
            }

            // MODIFICADO: Pasar el IdUsuario al método de carga
            ModernDataGridView.CargarTareasDesdeDB(dataGridViewTareas, connectionString, UserSession.IdUsuario);
        }

        private void DataGridViewTareas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Click en columna de acciones
            if (dataGridViewTareas.Columns[e.ColumnIndex].Name == "Acciones")
            {
                int idTarea = (int)dataGridViewTareas.Rows[e.RowIndex].Tag;

                // Determinar si es editar o eliminar según la posición del click
                Rectangle cellRect = dataGridViewTareas.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                Point clickPoint = dataGridViewTareas.PointToClient(Cursor.Position);
                int relativeX = clickPoint.X - cellRect.X;

                if (relativeX < cellRect.Width / 2)
                {
                    // Click en la mitad izquierda - EDITAR
                    EditarTarea(idTarea);
                }
                else
                {
                    // Click en la mitad derecha - ELIMINAR
                    // ✅ SEGURIDAD: Verificar propiedad antes de eliminar
                    if (VerificarPropiedadTarea(idTarea))
                    {
                        ModernDataGridView.EliminarTarea(idTarea, connectionString);
                        CargarTareas(); // Recargar después de eliminar
                    }
                    else
                    {
                        MessageBox.Show("No tienes permisos para eliminar esta tarea.",
                            "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void EditarTarea(int idTarea)
        {
            if (!VerificarPropiedadTarea(idTarea))
            {
                MessageBox.Show("No tienes permisos para editar esta tarea.",
                    "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FormNuevaTarea form = new FormNuevaTarea(connectionString, idTarea);

            if (form.ShowDialog() == DialogResult.OK)
            {
                CargarTareas();
            }
        }

        // ✅ NUEVO MÉTODO: Verificar que la tarea pertenece al usuario
        private bool VerificarPropiedadTarea(int idTarea)
        {
            try
            {
                using (var conn = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT COUNT(*) 
                        FROM Tareas t
                        INNER JOIN Proyectos p ON t.IdProyecto = p.IdProyecto
                        WHERE t.IdTarea = @IdTarea AND p.IdUsuario = @IdUsuario";

                    using (var cmd = new System.Data.SqlClient.SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdTarea", idTarea);
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);

                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar permisos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void DataGridViewTareas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Verificar que es la columna de estado (checkbox)
            if (dataGridViewTareas.Columns[e.ColumnIndex].Name == "Estado")
            {
                // Commit el cambio del checkbox
                dataGridViewTareas.CommitEdit(DataGridViewDataErrorContexts.Commit);

                int idTarea = (int)dataGridViewTareas.Rows[e.RowIndex].Tag;

                // ✅ SEGURIDAD: Verificar propiedad antes de actualizar
                if (!VerificarPropiedadTarea(idTarea))
                {
                    MessageBox.Show("No tienes permisos para modificar esta tarea.",
                        "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CargarTareas(); // Recargar para revertir el cambio visual
                    return;
                }

                bool completada = Convert.ToBoolean(dataGridViewTareas.Rows[e.RowIndex].Cells["Estado"].Value);

                // Actualizar en la base de datos
                ModernDataGridView.ActualizarEstadoTarea(idTarea, completada, connectionString);
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnCrearTarea_Click(object sender, EventArgs e)
        {

        }

        private void btnCrearTarea_Click_1(object sender, EventArgs e)
        {
            // Verificar sesión activa
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("No hay sesión activa. Por favor, inicia sesión nuevamente.",
                    "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar que existan proyectos antes de abrir el formulario
            if (!ExistenProyectos())
            {
                DialogResult resultado = MessageBox.Show(
                    "No tienes proyectos creados. Las tareas deben pertenecer a un proyecto.\n\n¿Deseas crear un proyecto ahora?",
                    "Sin Proyectos",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    // Abrir formulario de crear proyecto
                    FormProyecto formProyecto = new FormProyecto();
                    if (formProyecto.ShowDialog() == DialogResult.OK)
                    {
                        // Proyecto creado, ahora abrir formulario de tarea
                        AbrirFormularioTarea();
                    }
                }
                return;
            }

            // Si hay proyectos, abrir el formulario normalmente
            AbrirFormularioTarea();
        }

        //Verificar si el usuario tiene proyectos
        private bool ExistenProyectos()
        {
            try
            {
                using (var conn = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Proyectos WHERE Activo = 1 AND IdUsuario = @IdUsuario";

                    using (var cmd = new System.Data.SqlClient.SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", UserSession.IdUsuario);
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar proyectos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Encapsular la apertura del formulario de tarea
        private void AbrirFormularioTarea()
        {
            FormNuevaTarea formNueva = new FormNuevaTarea(connectionString);

            if (formNueva.ShowDialog() == DialogResult.OK)
            {
                // Recargar las tareas después de agregar una nueva
                CargarTareas();
            }
        }
    }
}