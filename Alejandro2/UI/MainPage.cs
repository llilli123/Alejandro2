using Alejandro2.Datos.Entities; // Asegúrate que el namespace es correcto
using Alejandro.Logic;
using System;
using System.Windows.Forms;

namespace Alejandro.UI
{
    public partial class Main : Form
    {
        private readonly ProductoService _servicio;

        public Main()
        {
            InitializeComponent();
            _servicio = new ProductoService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            try
            {
                // Asignar DataSource y luego limpiar la selección
                dataGridView1.DataSource = null; // Limpia el origen de datos temporalmente
                dataGridView1.DataSource = _servicio.ObtenerProductos();
                dataGridView1.ClearSelection(); // Deselecciona cualquier fila
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Método helper para limpiar los campos de texto después de agregar.
        /// </summary>
        private void LimpiarFormulario()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            txtId.Focus(); // Pone el cursor de nuevo en el primer campo
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El ID y el Nombre no pueden estar vacíos.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("El formato del Precio no es válido. Use solo números.", "Formato incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad))
            {
                MessageBox.Show("El formato de la Cantidad no es válido. Use solo números enteros.", "Formato incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // --- Fin Validación ---

            try
            {
                var p = new producto
                {
                    id_producto = txtId.Text,
                    nombreProducto = txtNombre.Text,
                    precioVenta = precio,
                    cantidad = cantidad
                };

                _servicio.AgregarProducto(p);
                CargarProductos(); // Recarga la grilla
                LimpiarFormulario(); // Limpia los campos de texto
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar el producto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione el producto que desea eliminar.", "Ningún producto seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Obtener el producto de la fila seleccionada
            // Usamos DataBoundItem para obtener el objeto 'producto' real
            producto productoSeleccionado = (producto)dataGridView1.SelectedRows[0].DataBoundItem;

            if (productoSeleccionado == null) return;

            // 3. Confirmar la eliminación
            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea eliminar el producto '{productoSeleccionado.nombreProducto}' (ID: {productoSeleccionado.id_producto})?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    // 4. Usar el ID del producto seleccionado para eliminar
                    _servicio.EliminarProducto(productoSeleccionado.id_producto);
                    CargarProductos(); // Recargar la grilla
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar el producto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
