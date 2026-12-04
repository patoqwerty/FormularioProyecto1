using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Proyecto1
{
    public partial class Form3 : Form
    {
        private readonly string cadena =
            "Server=localhost;Database=Farmacia2;Integrated Security=True;TrustServerCertificate=True;";

        private string operacion = "";

        public Form3()
        {
            InitializeComponent();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;

            CargarLaboratorios();
            InhabilitarControles();
        }

        // ---------- Carga de datos ----------
        private void CargarLaboratorios()
        {
            string sql = "SELECT ID_Lab, Nombre, Contacto, Telefono FROM Laboratorio ORDER BY ID_Lab";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ha ocurrido un error: " + ex.Message, "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Control de estados ----------
        private void LimpiarControles()
        {
            textID.Clear();
            textNombre.Clear();
            textContacto.Clear();
            textTelefono.Clear();
        }

        private void HabilitarControles()
        {
            textID.ReadOnly = true; // es Identity, lo genera SQL Server
            textNombre.ReadOnly = false;
            textContacto.ReadOnly = false;
            textTelefono.ReadOnly = false;

            textNombre.Focus();
        }

        private void InhabilitarControles()
        {
            textID.ReadOnly = true;
            textNombre.ReadOnly = true;
            textContacto.ReadOnly = true;
            textTelefono.ReadOnly = true;

            BNuevo.Enabled = true;
            BGuardar.Enabled = false;
            BModificar.Enabled = false;
            BEliminar.Enabled = false;
            BCancelar.Enabled = false;

            operacion = "";
            LimpiarControles();
            dataGridView1.ClearSelection();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(textNombre.Text) ||
                string.IsNullOrWhiteSpace(textContacto.Text) ||
                string.IsNullOrWhiteSpace(textTelefono.Text))
            {
                MessageBox.Show("Completa todos los campos.");
                return false;
            }

            if (textNombre.Text.Trim().Length > 50 || textContacto.Text.Trim().Length > 50)
            {
                MessageBox.Show("Nombre y Contacto admiten máximo 50 caracteres.");
                return false;
            }

            if (textTelefono.Text.Trim().Length > 15)
            {
                MessageBox.Show("Teléfono admite máximo 15 caracteres.");
                return false;
            }

            return true;
        }

        // ---------- Tabla: doble clic para cargar el registro ----------
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];
            textID.Text = fila.Cells["ID_Lab"].Value.ToString();
            textNombre.Text = fila.Cells["Nombre"].Value.ToString();
            textContacto.Text = fila.Cells["Contacto"].Value.ToString();
            textTelefono.Text = fila.Cells["Telefono"].Value.ToString();

            BNuevo.Enabled = false;
            BGuardar.Enabled = false;
            BModificar.Enabled = true;
            BEliminar.Enabled = true;
            BCancelar.Enabled = true;
        }

        // ---------- Botones ----------
        private void BNuevo_Click(object sender, EventArgs e)
        {
            operacion = "Nuevo";

            BNuevo.Enabled = false;
            BGuardar.Enabled = true;
            BModificar.Enabled = false;
            BEliminar.Enabled = false;
            BCancelar.Enabled = true;

            LimpiarControles();
            HabilitarControles();
        }

        private void BModificar_Click(object sender, EventArgs e)
        {
            operacion = "Modificar";

            HabilitarControles();

            BNuevo.Enabled = false;
            BGuardar.Enabled = true;
            BModificar.Enabled = false;
            BEliminar.Enabled = false;
            BCancelar.Enabled = true;
        }

        private void BGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            string sql;
            if (operacion == "Nuevo")
            {
                sql = @"INSERT INTO Laboratorio (Nombre, Contacto, Telefono)
                        VALUES (@nom, @con, @tel)";
            }
            else
            {
                sql = @"UPDATE Laboratorio SET
                        Nombre = @nom, Contacto = @con, Telefono = @tel
                        WHERE ID_Lab = @id";
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@nom", textNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@con", textContacto.Text.Trim());
                    cmd.Parameters.AddWithValue("@tel", textTelefono.Text.Trim());

                    if (operacion != "Nuevo")
                        cmd.Parameters.AddWithValue("@id", int.Parse(textID.Text));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Operación exitosa");
                InhabilitarControles();
                CargarLaboratorios();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Realmente desea eliminar el registro?", "ELIMINAR",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Laboratorio WHERE ID_Lab = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", int.Parse(textID.Text));
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Eliminación exitosa");
                InhabilitarControles();
                CargarLaboratorios();
            }
            catch (SqlException ex)
            {
                // 547 = violación de llave foránea
                if (ex.Number == 547)
                    MessageBox.Show("No se puede eliminar: este laboratorio tiene medicamentos asociados.",
                        "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(ex.Message);
            }
        }

        private void BCancelar_Click(object sender, EventArgs e)
        {
            InhabilitarControles();
        }

        // ---------- Eventos del diseñador (se dejan vacíos) ----------
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textID_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
    }
}