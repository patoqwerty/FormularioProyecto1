using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Proyecto1
{
    public partial class Form1 : Form
    {
        private readonly string cadena =
            "Server=localhost;Database=Farmacia2;Integrated Security=True;TrustServerCertificate=True;";

        private string operacion = "";

        public Form1()
        {
            InitializeComponent();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;

            CargarLaboratorios();
            CargarMedicamentos();
            InhabilitarControles();
        }

        // ---------- Carga de datos ----------
        private void CargarLaboratorios()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT ID_Lab, Nombre FROM Laboratorio", cn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    comboLab.DataSource = dt;
                    comboLab.DisplayMember = "Nombre";
                    comboLab.ValueMember = "ID_Lab";
                    comboLab.DropDownStyle = ComboBoxStyle.DropDownList;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ha ocurrido un error: " + ex.Message, "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarMedicamentos()
        {
            string sql = @"SELECT m.ID_MD, m.Nombre, m.UnidadMedida, m.Contenido,
                                  m.Presentacion, m.PrecioUnitario, m.ID_Lab,
                                  l.Nombre AS Laboratorio
                           FROM Medicamento m
                           INNER JOIN Laboratorio l ON m.ID_Lab = l.ID_Lab
                           ORDER BY m.ID_MD";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns["ID_Lab"].Visible = false;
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
            textNom.Clear();
            textUniM.Clear();
            textCon.Clear();
            textPre.Clear();
            textCosUni.Clear();
            if (comboLab.Items.Count > 0) comboLab.SelectedIndex = 0;
        }

        private void HabilitarControles()
        {
            textID.ReadOnly = true; // es Identity, lo genera SQL Server
            textNom.ReadOnly = false;
            textUniM.ReadOnly = false;
            textCon.ReadOnly = false;
            textPre.ReadOnly = false;
            textCosUni.ReadOnly = false;
            comboLab.Enabled = true;

            textNom.Focus();
        }

        private void InhabilitarControles()
        {
            textID.ReadOnly = true;
            textNom.ReadOnly = true;
            textUniM.ReadOnly = true;
            textCon.ReadOnly = true;
            textPre.ReadOnly = true;
            textCosUni.ReadOnly = true;
            comboLab.Enabled = false;

            BNuevo.Enabled = true;
            BGuardar.Enabled = false;
            BModificar.Enabled = false;
            BEliminar.Enabled = false;
            BCancelar.Enabled = false;

            operacion = "";
            LimpiarControles();
            dataGridView1.ClearSelection();
        }

        private bool ValidarCampos(out int contenido, out double precio)
        {
            contenido = 0;
            precio = 0;

            if (string.IsNullOrWhiteSpace(textNom.Text) ||
                string.IsNullOrWhiteSpace(textUniM.Text) ||
                string.IsNullOrWhiteSpace(textPre.Text) ||
                comboLab.SelectedValue == null)
            {
                MessageBox.Show("Completa todos los campos.");
                return false;
            }

            if (!int.TryParse(textCon.Text, out contenido))
            {
                MessageBox.Show("Contenido debe ser un número entero.");
                return false;
            }

            if (!double.TryParse(textCosUni.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out precio))
            {
                MessageBox.Show("Costo unitario debe ser un número.");
                return false;
            }

            return true;
        }

        // ---------- Tabla: doble clic para cargar el registro ----------
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];
            textID.Text = fila.Cells["ID_MD"].Value.ToString();
            textNom.Text = fila.Cells["Nombre"].Value.ToString();
            textUniM.Text = fila.Cells["UnidadMedida"].Value.ToString();
            textCon.Text = fila.Cells["Contenido"].Value.ToString();
            textPre.Text = fila.Cells["Presentacion"].Value.ToString();
            textCosUni.Text = fila.Cells["PrecioUnitario"].Value.ToString();
            comboLab.SelectedValue = Convert.ToInt32(fila.Cells["ID_Lab"].Value);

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
            if (!ValidarCampos(out int contenido, out double precio)) return;

            string sql;
            if (operacion == "Nuevo")
            {
                sql = @"INSERT INTO Medicamento
                        (Nombre, UnidadMedida, Contenido, Presentacion, ID_Lab, PrecioUnitario)
                        VALUES (@nom, @uni, @con, @pre, @lab, @precio)";
            }
            else
            {
                sql = @"UPDATE Medicamento SET
                        Nombre = @nom, UnidadMedida = @uni, Contenido = @con,
                        Presentacion = @pre, ID_Lab = @lab, PrecioUnitario = @precio
                        WHERE ID_MD = @id";
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@nom", textNom.Text.Trim());
                    cmd.Parameters.AddWithValue("@uni", textUniM.Text.Trim());
                    cmd.Parameters.AddWithValue("@con", contenido);
                    cmd.Parameters.AddWithValue("@pre", textPre.Text.Trim());
                    cmd.Parameters.AddWithValue("@lab", comboLab.SelectedValue);
                    cmd.Parameters.AddWithValue("@precio", precio);

                    if (operacion != "Nuevo")
                        cmd.Parameters.AddWithValue("@id", int.Parse(textID.Text));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Operación exitosa");
                InhabilitarControles();
                CargarMedicamentos();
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
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Medicamento WHERE ID_MD = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", int.Parse(textID.Text));
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Eliminación exitosa");
                InhabilitarControles();
                CargarMedicamentos();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BCancelar_Click(object sender, EventArgs e)
        {
            InhabilitarControles();
        }

        // ---------- Eventos del diseñador (se dejan vacíos) ----------
        private void textID_TextChanged(object sender, EventArgs e) { }
        private void textNom_TextChanged(object sender, EventArgs e) { }
        private void textCon_TextChanged(object sender, EventArgs e) { }
        private void textCosUni_TextChanged(object sender, EventArgs e) { }
        private void textUniM_TextChanged(object sender, EventArgs e) { }
        private void textPre_TextChanged(object sender, EventArgs e) { }
        private void comboLab_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {

        }
    }
}