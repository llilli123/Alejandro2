using Alejandro2.Datos.Entities;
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
            var productos = _servicio.ObtenerProductos();
            dataGridView1.DataSource = productos;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var p = new producto
            {
                id_producto = txtId.Text,
                nombreProducto = txtNombre.Text,
                precioVenta = decimal.Parse(txtPrecio.Text),
                cantidad = int.Parse(txtCantidad.Text)
            };
            _servicio.AgregarProducto(p);
            CargarProductos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            _servicio.EliminarProducto(txtId.Text);
            CargarProductos();
        }
    }
}
