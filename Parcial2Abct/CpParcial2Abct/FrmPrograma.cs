using CadParcial2Abct;
using ClnParcial2Abct;
using System;
using System.Windows.Forms;

namespace CpParcial2Abct
{
    public partial class FrmPrograma : Form
    {
        private bool esNuevo = false;

        public FrmPrograma()
        {
            InitializeComponent();
        }

        private void FrmPrograma_Load(object sender, EventArgs e)
        {
            Size = new System.Drawing.Size(885, 300);
            listar();
            cargarCanal();
            cargarCategorias();
        }

        private void listar()
        {
            var lista = ProgramaCln.listarConCanal(txtParametro.Text);
            dgvLista.DataSource = lista;

            if (dgvLista.Columns.Count == 0) return;

            // Ocultar columnas
            if (dgvLista.Columns.Contains("id")) dgvLista.Columns["id"].Visible = false;
            if (dgvLista.Columns.Contains("idCanal")) dgvLista.Columns["idCanal"].Visible = false;
            if (dgvLista.Columns.Contains("idCategoria")) dgvLista.Columns["idCategoria"].Visible = false;
            if (dgvLista.Columns.Contains("estado")) dgvLista.Columns["estado"].Visible = false;

            // Encabezados
            if (dgvLista.Columns.Contains("canal")) dgvLista.Columns["canal"].HeaderText = "Canal";
            if (dgvLista.Columns.Contains("categoria")) dgvLista.Columns["categoria"].HeaderText = "Categoría";
            if (dgvLista.Columns.Contains("titulo")) dgvLista.Columns["titulo"].HeaderText = "Título";
            if (dgvLista.Columns.Contains("descripcion")) dgvLista.Columns["descripcion"].HeaderText = "Descripción";
            if (dgvLista.Columns.Contains("duracion")) dgvLista.Columns["duracion"].HeaderText = "Duración (min)";
            if (dgvLista.Columns.Contains("productor")) dgvLista.Columns["productor"].HeaderText = "Productor";
            if (dgvLista.Columns.Contains("fechaEstreno")) dgvLista.Columns["fechaEstreno"].HeaderText = "Fecha Estreno";

            bool hayDatos = lista.Count > 0;
            if (hayDatos) dgvLista.CurrentCell = dgvLista.Rows[0].Cells["titulo"];
            btnEditar.Enabled = hayDatos;
            btnEliminar.Enabled = hayDatos;
        }

        private void cargarCanal()
        {
            cbxCanal.DataSource = CanalCln.listar();
            cbxCanal.ValueMember = "id";
            cbxCanal.DisplayMember = "nombre";
            cbxCanal.SelectedIndex = -1;
        }

        private void cargarCategorias()
        {
            cbxCategoria.DataSource = CategoriaProgramaCln.listar();
            cbxCategoria.ValueMember = "id";
            cbxCategoria.DisplayMember = "nombre";
            cbxCategoria.SelectedIndex = -1;
        }

        private void btnBuscar_Click(object sender, EventArgs e) => listar();

        private void txtParametro_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) listar();
        }

        private void mostrarFormulario()
        {
            pnlAcciones.Enabled = false;
            Size = new System.Drawing.Size(985, 560);
        }

        private void ocultarFormulario()
        {
            pnlAcciones.Enabled = true;
            Size = new System.Drawing.Size(985, 370);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            esNuevo = true;
            mostrarFormulario();
            limpiar();
            txtTitulo.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            esNuevo = false;
            mostrarFormulario();
            resetearErrores();

            int id = (int)dgvLista.CurrentRow.Cells["id"].Value;
            var programa = ProgramaCln.obtenerUno(id);

            cbxCanal.SelectedValue = programa.idCanal;
            cbxCategoria.SelectedValue = programa.idCategoriaPrograma;
            txtTitulo.Text = programa.titulo;
            txtDescripcion.Text = programa.descripcion;
            nudDuracion.Value = programa.duracion;
            txtProductor.Text = programa.productor;
            dtpFechaEstreno.Value = programa.fechaEstreno;

            txtTitulo.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e) => ocultarFormulario();

        private bool validar()
        {
            bool esValido = true;
            resetearErrores();

            if (cbxCanal.SelectedIndex == -1)
            {
                erpCanal.SetError(cbxCanal, "El Canal es obligatorio");
                esValido = false;
            }
            if (cbxCategoria.SelectedIndex == -1)
            {
                erpCategoria.SetError(cbxCategoria, "La Categoría es obligatoria");
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                erpTitulo.SetError(txtTitulo, "El Título es obligatorio");
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                erpDescripcion.SetError(txtDescripcion, "La Descripción es obligatoria");
                esValido = false;
            }
            if (nudDuracion.Value <= 0)
            {
                erpDuracion.SetError(nudDuracion, "La Duración debe ser mayor a cero");
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(txtProductor.Text))
            {
                erpProductor.SetError(txtProductor, "El Productor es obligatorio");
                esValido = false;
            }

            return esValido;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!validar()) return;

            var programa = new Programa
            {
                idCanal = (int)cbxCanal.SelectedValue,
                idCategoriaPrograma = (int)cbxCategoria.SelectedValue,
                titulo = txtTitulo.Text.Trim(),
                descripcion = txtDescripcion.Text.Trim(),
                duracion = (int)nudDuracion.Value,
                productor = txtProductor.Text.Trim(),
                fechaEstreno = dtpFechaEstreno.Value.Date
            };

            if (esNuevo)
            {
                programa.estado = 1;
                ProgramaCln.crear(programa);
            }
            else
            {
                programa.id = (int)dgvLista.CurrentRow.Cells["id"].Value;
                ProgramaCln.modificar(programa);
            }

            listar();
            ocultarFormulario();
            MessageBox.Show("Programa guardado correctamente",
                "::: Mensaje - Parcial2Abct :::",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = (int)dgvLista.CurrentRow.Cells["id"].Value;
            string titulo = dgvLista.CurrentRow.Cells["titulo"].Value.ToString();

            var resultado = MessageBox.Show(
                $"¿Está seguro que desea eliminar el programa \"{titulo}\"?",
                "::: Mensaje - Parcial2Abct :::",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes) return;

            ProgramaCln.eliminar(id);
            listar();
            MessageBox.Show("Programa dado de baja correctamente",
                "::: Mensaje - Parcial2Abct :::",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        private void limpiar()
        {
            cbxCanal.SelectedIndex = -1;
            cbxCategoria.SelectedIndex = -1;
            txtTitulo.Clear();
            txtDescripcion.Clear();
            nudDuracion.Value = 0;
            txtProductor.Clear();
            dtpFechaEstreno.Value = DateTime.Today;
            resetearErrores();
        }

        private void resetearErrores()
        {
            erpCanal.Clear();
            erpCategoria.Clear();
            erpTitulo.Clear();
            erpDescripcion.Clear();
            erpDuracion.Clear();
            erpProductor.Clear();
        }
    }
}