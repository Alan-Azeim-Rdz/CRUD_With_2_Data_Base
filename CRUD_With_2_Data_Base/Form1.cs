using System.Data;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace CRUD_With_2_Data_Base
{
    public partial class Form1 : Form
    {

        string sqlConnStr = "Server=localhost,1435;Database=pubs;User Id=Alan_lim;Password=Nintendo64*;TrustServerCertificate=True;";
        string mariaConnStr = "Server=localhost;Port=1436;Database=pubs;Uid=Alan_lim;Pwd=Nintendo64*;";

        DataTable dtCurrent;
        SqlDataAdapter sqlAdapter;
        MySqlDataAdapter mariaAdapter;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            string motor = cmbMotorDB.Text;
            string tabla = cmbTablas.Text;
            if (string.IsNullOrEmpty(tabla)) return;

            string query = $"SELECT * FROM {tabla} WHERE is_active = 1";
            dtCurrent = new DataTable();

            try
            {
                if (motor == "SQL Server")
                {
                    sqlAdapter = new SqlDataAdapter(query, sqlConnStr);
                    sqlAdapter.Fill(dtCurrent);
                }
                else
                {
                    mariaAdapter = new MySqlDataAdapter(query, mariaConnStr);
                    mariaAdapter.Fill(dtCurrent);
                }

                if (dtCurrent.Columns.Contains("is_active")) dtCurrent.Columns["is_active"].DefaultValue = 1;
                if (dtCurrent.Columns.Contains("created_by")) dtCurrent.Columns["created_by"].DefaultValue = "AppWinForms";
                if (dtCurrent.Columns.Contains("created_at")) dtCurrent.Columns["created_at"].DefaultValue = DateTime.Now;

                dgvData.DataSource = dtCurrent;

                // Ocultar columnas de auditoría
                string[] colOcultas = { "created_by", "created_at", "updated_by", "updated_at", "deleted_by", "deleted_at", "is_active" };
                foreach (string col in colOcultas)
                {
                    if (dgvData.Columns[col] != null) dgvData.Columns[col].Visible = false;
                }

                if (tabla == "jobs" && dgvData.Columns["job_id"] != null) dgvData.Columns["job_id"].ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dtCurrent == null) return;
            dgvData.EndEdit(); // Asegurar que la celda actual termine de editarse

            try
            {
                // ✨ MAGIA: Revisar si hay que revivir a algún muerto antes de guardar
                ReactivarBorradosLogicos();

                if (cmbMotorDB.Text == "SQL Server")
                {
                    using (SqlCommandBuilder builder = new SqlCommandBuilder(sqlAdapter))
                    {
                        sqlAdapter.Update(dtCurrent);
                    }
                }
                else
                {
                    using (MySqlCommandBuilder builder = new MySqlCommandBuilder(mariaAdapter))
                    {
                        mariaAdapter.Update(dtCurrent);
                    }
                }
                MessageBox.Show("¡Todos los cambios se guardaron exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnLoad_Click(null, null); // Recargar
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Violación de Llave Foránea
                    MessageBox.Show("⛔ ¡ALTO AHÍ! No puedes inventar datos.\nEl ID externo que intentas usar NO EXISTE en su tabla original.", "Datos Falsos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else if (sqlEx.Number == 2627 || sqlEx.Number == 2601) // Violación de Llave Primaria (Duplicado)
                    MessageBox.Show("⛔ ¡El ID que intentas crear ya existe y está activo!\nNo puedes duplicar el registro.", "ID Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error SQL: " + sqlEx.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (MySqlException myEx)
            {
                if (myEx.Number == 1452) // Violación de Llave Foránea
                    MessageBox.Show("⛔ ¡ALTO AHÍ! No puedes inventar datos.\nEl ID externo que intentas usar NO EXISTE en su tabla original.", "Datos Falsos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else if (myEx.Number == 1062) // Violación de Llave Primaria (Duplicado)
                    MessageBox.Show("⛔ ¡El ID que intentas crear ya existe y está activo!\nNo puedes duplicar el registro.", "ID Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error MariaDB: " + myEx.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSoftDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0) return;

            string tabla = cmbTablas.Text;
            bool isSQL = cmbMotorDB.Text == "SQL Server";
            string fechaSql = isSQL ? "GETDATE()" : "NOW()";
            string pkName = ObtenerLlavePrimaria(tabla);

            try
            {
                string query = "";
                DataGridViewRow row = dgvData.SelectedRows[0];

                if (pkName == "COMPUESTA_TA")
                    query = $"UPDATE {tabla} SET is_active = 0, deleted_at = {fechaSql} WHERE au_id = '{row.Cells["au_id"].Value}' AND title_id = '{row.Cells["title_id"].Value}'";
                else if (pkName == "COMPUESTA_SALES")
                    query = $"UPDATE {tabla} SET is_active = 0, deleted_at = {fechaSql} WHERE stor_id = '{row.Cells["stor_id"].Value}' AND ord_num = '{row.Cells["ord_num"].Value}' AND title_id = '{row.Cells["title_id"].Value}'";
                else
                    query = $"UPDATE {tabla} SET is_active = 0, deleted_at = {fechaSql} WHERE {pkName} = '{row.Cells[pkName].Value}'";

                if (isSQL)
                {
                    using (SqlConnection conn = new SqlConnection(sqlConnStr))
                    using (SqlCommand cmd = new SqlCommand(query, conn)) { conn.Open(); cmd.ExecuteNonQuery(); }
                }
                else
                {
                    using (MySqlConnection conn = new MySqlConnection(mariaConnStr))
                    using (MySqlCommand cmd = new MySqlCommand(query, conn)) { conn.Open(); cmd.ExecuteNonQuery(); }
                }

                MessageBox.Show("¡Registro enviado a la papelera (Soft Delete)!", "Borrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnLoad_Click(null, null);
            }
            catch (Exception ex) { MessageBox.Show("Error al borrar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void ReactivarBorradosLogicos()
        {
            string tabla = cmbTablas.Text;
            bool isSQL = cmbMotorDB.Text == "SQL Server";
            string pkName = ObtenerLlavePrimaria(tabla);

            if (pkName == "job_id" || pkName == "") return; // El ID de jobs es automático, no se puede "reescribir"

            foreach (DataRow row in dtCurrent.Rows)
            {
                // Solo revisamos las filas que el usuario acaba de agregar como "Nuevas"
                if (row.RowState == DataRowState.Added)
                {
                    string pkQuery = "";
                    if (pkName == "COMPUESTA_TA")
                        pkQuery = $"au_id = '{row["au_id"]}' AND title_id = '{row["title_id"]}'";
                    else if (pkName == "COMPUESTA_SALES")
                        pkQuery = $"stor_id = '{row["stor_id"]}' AND ord_num = '{row["ord_num"]}' AND title_id = '{row["title_id"]}'";
                    else
                        pkQuery = $"{pkName} = '{row[pkName]}'";

                    // Preguntamos a la BD si ese ID ya existe físicamente
                    string checkQuery = $"SELECT is_active FROM {tabla} WHERE {pkQuery}";
                    object result = null;

                    if (isSQL)
                    {
                        using (SqlConnection conn = new SqlConnection(sqlConnStr))
                        using (SqlCommand cmd = new SqlCommand(checkQuery, conn)) { conn.Open(); result = cmd.ExecuteScalar(); }
                    }
                    else
                    {
                        using (MySqlConnection conn = new MySqlConnection(mariaConnStr))
                        using (MySqlCommand cmd = new MySqlCommand(checkQuery, conn)) { conn.Open(); result = cmd.ExecuteScalar(); }
                    }

                    // Si result NO es nulo, significa que el ID existe (ya sea activo o borrado)
                    if (result != null && result != DBNull.Value)
                    {
                        bool isActive = Convert.ToBoolean(result);

                        if (!isActive) // is_active = 0 (ESTABA EN LA PAPELERA)
                        {
                            // TRUCO: Transformamos la fila de estado "INSERT" a estado "UPDATE"
                            object[] valoresNuevos = row.ItemArray; // Guardamos lo que escribió el usuario
                            row.AcceptChanges(); // Le decimos a C# "esta fila ya existía"

                            // Rescribimos los valores para marcar la fila como "Editada"
                            for (int i = 0; i < valoresNuevos.Length; i++) { row[i] = valoresNuevos[i]; }

                            row["is_active"] = 1; // ¡Lo revivimos!
                            row["deleted_at"] = DBNull.Value; // Limpiamos la fecha de muerte
                            row["deleted_by"] = DBNull.Value;
                        }
                    }
                }
            }
        }
        private string ObtenerLlavePrimaria(string tabla)
        {
            switch (tabla)
            {
                case "authors": return "au_id";
                case "publishers": return "pub_id";
                case "titles": return "title_id";
                case "stores": return "stor_id";
                case "jobs": return "job_id";
                case "pub_info": return "pub_id";
                case "employee": return "emp_id";
                case "titleauthor": return "COMPUESTA_TA";
                case "sales": return "COMPUESTA_SALES";
                default: return "";
            }
        }

        private void DgvData_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show($"Has escrito un tipo de dato incorrecto en la columna '{dgvData.Columns[e.ColumnIndex].HeaderText}'.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.ThrowException = false;
        }
    }
}
