using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace INTEGRADOR_NUMERO_4
{
    public partial class Form1 : Form
    {
        private ProductCollection lista = new ProductCollection();
        private bool ordenAscendente = true;

        public Form1()
        {
            InitializeComponent();
            ActualizarGrilla();
        }
        private void ActualizarGrilla()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = lista.ToList();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                var p = new Product(txtId.Text, txtDescripcion.Text, decimal.Parse(txtPrecio.Text), int.Parse(txtStock.Text));
                lista.Add(p);
                ActualizarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al agregar");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow?.DataBoundItem is Product p)
            {
                lista.Remove(p);
                ActualizarGrilla();
            }
        }

        private void btnOrdenarId_Click(object sender, EventArgs e)
        {
            lista.OrdenarPorId(ordenAscendente);
            ordenAscendente = !ordenAscendente;
            ActualizarGrilla();
        }

        private void btnOrdenarPrecio_Click(object sender, EventArgs e)
        {
            lista.OrdenarPorPrecio(ordenAscendente);
            ordenAscendente = !ordenAscendente;
            ActualizarGrilla();
        }

        private void btnClonar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow?.DataBoundItem is Product original)
            {
                Product clon = (Product)original.Clone();
                txtClonInfo.Text = $"Clon -> {clon.Id} - {clon.Descripcion} - ${clon.Precio} - Stock {clon.Stock}";

                // Demostración del foreach sobre el Id
                string partes = "";
                foreach (var parte in clon)
                    partes += parte + " | ";

                MessageBox.Show("Partes del ID:\n" + partes, "Iterando con IEnumerable");
            }
        }

        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow?.DataBoundItem is Product p)
            {
                txtId.Text = p.Id;
                txtDescripcion.Text = p.Descripcion;
                txtPrecio.Text = p.Precio.ToString();
                txtStock.Text = p.Stock.ToString();
            }
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow?.DataBoundItem is Product p)
            {
                p.Id = txtId.Text;
                p.Descripcion = txtDescripcion.Text;
                p.Precio = decimal.Parse(txtPrecio.Text);
                p.Stock = int.Parse(txtStock.Text);
                ActualizarGrilla();
            }
        }
    }
}
