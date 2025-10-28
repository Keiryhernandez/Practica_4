using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practica_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //Diccionario de categorias y peliculas
        Dictionary<string, List<string>> peliculas = new Dictionary<string, List<string>>()
    {
    { "Acción", new List<string>{ "Rápidos y Furiosos", "John Wick", "Avengers" } },
    { "Comedia", new List<string>{ "Son como niños", "¿Qué pasó ayer?", "Mi villano favorito" } },
    { "Terror", new List<string>{ "El Conjuro", "It", "La Monja" } },
    { "Animación", new List<string>{ "Toy Story", "Coco", "Intensamente" } }
     };

        private void frmReservas_Load(object sender, EventArgs e)
        {
            // Cargar categorias en el ComboBox
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.AddRange(new object[] { "Acción", "Comedia", "Terror", "Animación" });

            // Limpiar controles
            txtNombre.Clear();
            txtDUI.Clear();
            cmbCategoria.SelectedIndex = -1;
            cmPelicula.Items.Clear();

            // Configuración del DataGridView
            dgvReservas.Columns.Clear();
            dgvReservas.Columns.Add("Nombre", "Nombre");
            dgvReservas.Columns.Add("DUI", "DUI");
            dgvReservas.Columns.Add("Categoría", "Categoría");
            dgvReservas.Columns.Add("Película", "Película");

            btnAgregar.Enabled = false; // bonus: botón deshabilitado
        }

    

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmPelicula.Items.Clear();
            if (cmbCategoria.SelectedIndex != -1)
            {
                string categoria = cmbCategoria.SelectedItem.ToString();
                cmPelicula.Items.AddRange(peliculas[categoria].ToArray());
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDUI.Text) ||
                cmbCategoria.SelectedIndex == -1 ||
                cmPelicula.SelectedIndex == -1)
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Agregar fila al DataGridView
            dgvReservas.Rows.Add(txtNombre.Text, txtDUI.Text, cmbCategoria.Text, cmPelicula.Text);

            // Limpiar controles
            txtNombre.Clear();
            txtDUI.Clear();
            cmbCategoria.SelectedIndex = -1;
            cmPelicula.Items.Clear();
            btnAgregar.Enabled = false;

        }

        // Bonus: habilitar el botón solo si todos los campos están llenos
        private void ValidarCampos(object sender, EventArgs e)
        {
            btnAgregar.Enabled = !(
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDUI.Text) ||
                cmbCategoria.SelectedIndex == -1 ||
                cmPelicula.SelectedIndex == -1
            );
        }

        //Validar solo entrada de numeros
        private void TxtDUI_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        //Validar solo entrada de texto
        private void TxtNombre_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // bloquea el carácter
            }
        }


    }
}
