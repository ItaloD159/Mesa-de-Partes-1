
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Mesa_de_Partes_1
{
    public partial class Form1 : Form
    {
        private int correlativo = 1;

        public Form1()
        {
            InitializeComponent();

            dgvPersonas.Columns.Clear();

            dgvPersonas.Columns.Add("colExpediente", "N° Expediente");
            dgvPersonas.Columns.Add("colFecha", "Fecha de registro");
            dgvPersonas.Columns.Add("colTipoDocumento", "Tipo documento");
            dgvPersonas.Columns.Add("colNumeroDocumento", "N° Documento");
            dgvPersonas.Columns.Add("colNombres", "Nombres");
            dgvPersonas.Columns.Add("colApellidoPaterno", "Apellido paterno");
            dgvPersonas.Columns.Add("colApellidoMaterno", "Apellido materno");
            dgvPersonas.Columns.Add("colCorreo", "Correo electrónico");
            dgvPersonas.Columns.Add("colTelefono", "Teléfono");
            dgvPersonas.Columns.Add("colTipoExpediente", "Tipo de expediente");
            dgvPersonas.Columns.Add("colAsunto", "Asunto");
            dgvPersonas.Columns.Add("colEstado", "Estado");

            //Carga los registros guardados
            CargarArchivo();

            //Continua con el siguiente correlativo
            CalcularCorrelativo();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Valida el tipo de documento
            if (CBTipoDocumento.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un tipo de documento.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                CBTipoDocumento.Focus();
                return;
            }

            //Valida el tipo de expediente
            if (CBTipoExpediente.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un tipo de expediente.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                CBTipoExpediente.Focus();
                return;
            }

            //Obtiene los datos ingresados
            string TipoDocumento = CBTipoDocumento.SelectedItem.ToString();
            string NumeroDocumento = Validaciones.LimpiarTexto(txtNumeroDocumento.Text);
            string Nombres = Validaciones.LimpiarTexto(txtNombres.Text);
            string ApellidoPaterno = Validaciones.LimpiarTexto(txtApellidoPaterno.Text);
            string ApellidoMaterno = Validaciones.LimpiarTexto(txtApellidoMaterno.Text);
            string CorreoElectronico = Validaciones.LimpiarTexto(txtCorreo.Text);
            string Telefono = Validaciones.LimpiarTexto(txtTelefono.Text);
            string TipoExpediente = CBTipoExpediente.SelectedItem.ToString();
            string Asunto = Validaciones.LimpiarTexto(txtAsunto.Text);

            //Valida los datos los datos con la clase Validaciones
            string error = Validaciones.ValidarRegistro(
                TipoDocumento,
                NumeroDocumento,
                Nombres,
                ApellidoPaterno,
                ApellidoMaterno,
                Telefono
            );

            if (error != "")
            {
                MessageBox.Show(error, "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Genera el código del expediente
            string codigoExpediente =
                "EXP-" + DateTime.Now.Year + "-" +
                correlativo.ToString("D4");

            //Obtiene la fecha y hora
            string fechaRegistro = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            //Estado inicial
            string estado = "PENDIENTE";

            //Agrega registro a la tabla
            dgvPersonas.Rows.Add(
                codigoExpediente,
                fechaRegistro,
                TipoDocumento,
                NumeroDocumento,
                Nombres,
                ApellidoPaterno,
                ApellidoMaterno,
                CorreoElectronico,
                Telefono,
                TipoExpediente,
                Asunto,
                estado
            );

            //Incrementar correlativo
            correlativo++;

            //Guarda automáticamente
            GuardarArchivo();

            MessageBox.Show(
                "Expediente registrado correctamente: " + codigoExpediente,
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            limpiarCampos();
        }

        //Limpia los campos
        private void limpiarCampos()
        {
            txtNumeroDocumento.Clear();
            txtNombres.Clear();
            txtApellidoPaterno.Clear();
            txtApellidoMaterno.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();

            CBTipoExpediente.SelectedIndex = -1;
            CBTipoDocumento.SelectedIndex = -1;

            txtAsunto.Clear();
            txtNumeroDocumento.Focus();
        }

        //Convierte las filas de la tabla en una lista de arreglos de texto
        private List<string[]> ObtenerFilas()
        {
            List<string[]> filas = new List<string[]>();

            foreach (DataGridViewRow fila in dgvPersonas.Rows)
            {
                if (fila.IsNewRow)
                    continue;

                string[] celdas = new string[fila.Cells.Count];

                for (int i = 0; i < fila.Cells.Count; i++)
                {
                    celdas[i] = Convert.ToString(fila.Cells[i].Value);
                }

                filas.Add(celdas);
            }

            return filas;
        }

        //Guarda los registros en el archivo
        private void GuardarArchivo()
        {
            try
            {
                RepositorioExpedientes.Guardar(ObtenerFilas());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar el archivo: " + ex.Message,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        //Carga los registros desde el archivo
        private void CargarArchivo()
        {
            try
            {
                foreach (string[] datos in
                    RepositorioExpedientes.Cargar(dgvPersonas.Columns.Count))
                {
                    dgvPersonas.Rows.Add(datos);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo leer el archivo: " + ex.Message,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        //Calcula el siguiente número de expediente
        private void CalcularCorrelativo()
        {
            correlativo = 1;

            string prefijo = "EXP-" + DateTime.Now.Year + "-";

            foreach (DataGridViewRow fila in dgvPersonas.Rows)
            {
                if (fila.IsNewRow)
                    continue;

                string codigo = Convert.ToString(fila.Cells[0].Value);

                int numero;

                if (codigo != null &&
                    codigo.StartsWith(prefijo) &&
                    int.TryParse(
                        codigo.Substring(prefijo.Length),
                        out numero
                    ) &&
                    numero >= correlativo)
                {
                    correlativo = numero + 1;
                }
            }
        }

        //Botón limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarCampos();
        }

        //Botón exportar
        //Se genera un archivo .txt con todos los registros
        private void btnExportarRegistro_Click(object sender, EventArgs e)
        {
            List<string[]> filas = ObtenerFilas();

            if (filas.Count == 0)
            {
                MessageBox.Show(
                    "No hay expedientes para exportar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            //Los títulos de cada dato son los encabezados de la tabla
            string[] encabezados = new string[dgvPersonas.Columns.Count];
            for (int i = 0; i < encabezados.Length; i++)
            {
                encabezados[i] = dgvPersonas.Columns[i].HeaderText;
            }

            //Ventana para elegir dónde guardar el archivo
            SaveFileDialog dialogo = new SaveFileDialog();
            dialogo.Filter = "Archivo de texto (*.txt)|*.txt";
            dialogo.FileName = "Expedientes_" + DateTime.Now.ToString("yyyyMMdd");

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    RepositorioExpedientes.Exportar(dialogo.FileName, filas, encabezados);

                    MessageBox.Show(
                        "Expedientes exportados correctamente.",
                        "Exportar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo exportar el archivo: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        //Busca por número de documento
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string DocumentoBuscado =
                Validaciones.LimpiarTexto(txtBuscarDocumento.Text);

            if (DocumentoBuscado == "")
            {
                MessageBox.Show(
                    "Ingrese un número de documento para buscar.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            bool encontrado = false;

            foreach (DataGridViewRow fila in dgvPersonas.Rows)
            {
                if (fila.IsNewRow || fila.Cells[3].Value == null)
                    continue;

                string documentoEnTabla =
                    fila.Cells[3].Value.ToString();

                if (documentoEnTabla == DocumentoBuscado)
                {
                    fila.Selected = true;
                    dgvPersonas.CurrentCell = fila.Cells[3];

                    MessageBox.Show(
                        "¡Registro encontrado!",
                        "Búsqueda",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                MessageBox.Show(
                    "No se encontró ningún registro con ese número de documento.",
                    "Sin resultados",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void txtDni_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblDni_Click(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {
        }

        private void txtNumeroDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }
    }
}
