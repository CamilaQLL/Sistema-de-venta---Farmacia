using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TiendaElectronica
{
    public partial class Ventas : Form
    {
        int contadorRecibos = 1000;

        public Ventas()
        {
            InitializeComponent();
            GenerarRecibo();
            GenerarInventario();
            GenerarLista();
            ProductosInventario();
            RefrescarInventario();
            CalculoTotal();
        }

        private void GenerarRecibo()
        {
            contadorRecibos++;
            string nuevoRecibo = $"S{contadorRecibos:D4}";
            cmbRecibo.Items.Clear();
            cmbRecibo.Items.Add(nuevoRecibo);
            cmbRecibo.SelectedIndex = 0;
        }

        private void GenerarInventario()
        {
            dgvInventario.Columns.Clear();
            dgvInventario.Columns.Add("StockID", "Stock ID");
            dgvInventario.Columns.Add("ConfigID", "Config ID");
            dgvInventario.Columns.Add("Nombre", "Nombre del producto");
            dgvInventario.Columns.Add("Caracteristicas", "Características");
            dgvInventario.Columns.Add("Categoria", "Categoría");
            dgvInventario.Columns.Add("Precio", "Precio");
            dgvInventario.Columns.Add("Stock", "Stock");
            dgvInventario.Columns.Add("Proveedor", "Proveedor");

            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.MultiSelect = false;
            dgvInventario.ReadOnly = true;
        }

        private void GenerarLista()
        {
            dgvLista.Columns.Clear();
            dgvLista.Columns.Add("Nombre", "Nombre del producto");
            dgvLista.Columns.Add("PrecioUnitario", "Precio unitario");
            dgvLista.Columns.Add("CantidadVendida", "Cantidad");
            dgvLista.Columns.Add("MontoTotal", "Monto total");

            dgvLista.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLista.MultiSelect = false;
            dgvLista.ReadOnly = true;
        }

        private void ProductosInventario()
        {
            dgvLista.Rows.Clear();

            foreach (var producto in Inventario.Productos)
            {
                dgvInventario.Rows.Add(
                    producto.StockID,
                    producto.ConfigID,
                    producto.Nombre,
                    producto.Caracteristicas,
                    producto.Categoria,
                    producto.Precio,
                    producto.Stock,
                    producto.Proveedor
                );
            }
        }

        private void CalculoTotal()
        {
            decimal subtotal = 0;

            foreach (DataGridViewRow row in dgvLista.Rows)
            {
                if (row.Cells[3].Value != null)
                {
                    if (decimal.TryParse(row.Cells[3].Value.ToString(), out decimal monto))
                    {
                        subtotal += monto;
                    }
                }
            }

            decimal igv = subtotal * 0.18m;
            decimal total = subtotal + igv;

            txtSubTotal.Text = subtotal.ToString("F2");
            txtIGV.Text = igv.ToString("F2");
            txtTotal.Text = total.ToString("F2");
        }

        private void RefrescarInventario()
        {
            dgvInventario.Rows.Clear();

            foreach (var producto in Inventario.Productos)
            {
                dgvInventario.Rows.Add(
                    producto.StockID,
                    producto.ConfigID,
                    producto.Nombre,
                    producto.Caracteristicas,
                    producto.Categoria,
                    producto.Precio,
                    producto.Stock,
                    producto.Proveedor
                );
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            dgvLista.Rows.Clear();

            txtNombreCliente.Clear();
            txtNombreCliente.Focus();
            txtProducto.Clear();
            txtPrecioU.Clear();
            txtCantidadVendida.Text = "";
            txtStock.Clear();
            txtMontoTotal.Text = "";

            txtSubTotal.Text = "0.00";
            txtIGV.Text = "0.00";
            txtTotal.Text = "0.00";
            txtObservaciones.Text = "";

            GenerarRecibo();
        }

        private void dgvInventario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvInventario.Rows[e.RowIndex];
                txtProducto.Text = fila.Cells["Nombre"].Value?.ToString() ?? "";
                txtPrecioU.Text = fila.Cells["Precio"].Value?.ToString() ?? "";
                txtStock.Text = fila.Cells["Stock"].Value?.ToString() ?? "";
                txtCantidadVendida.Text = "1";

                if (decimal.TryParse(txtPrecioU.Text, out decimal precio))
                {
                    int cantidad = 1;
                    decimal montoTotal = precio * cantidad;
                    txtMontoTotal.Text = montoTotal.ToString("F2");
                }
                else
                {
                    txtMontoTotal.Text = "0.00";
                }
            }
        }

        private void txtBuscador_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscador.Text.ToLower();
            var productosFiltrados = Inventario.Productos
                .Where(p => p.Nombre.ToLower().Contains(filtro))
                .ToList();

            dgvInventario.Rows.Clear();
            foreach (var producto in productosFiltrados)
            {
                dgvInventario.Rows.Add(
                    producto.StockID,
                    producto.ConfigID,
                    producto.Nombre,
                    producto.Caracteristicas,
                    producto.Categoria,
                    producto.Precio,
                    producto.Stock,
                    producto.Proveedor
                );
            }
        }

        private void txtCantidadVendida_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtCantidadVendida.Text, out int cantidad) && decimal.TryParse(txtPrecioU.Text, out decimal precio))
            {
                int stock = int.Parse(txtStock.Text);

                if (cantidad > stock)
                {
                    MessageBox.Show("La cantidad no debe ser mayor al stock disponible.");
                    txtCantidadVendida.Text = stock.ToString();
                    cantidad = stock;
                }
                else if (cantidad < 1)
                {
                    txtCantidadVendida.Text = "1";
                    cantidad = 1;
                }

                decimal montoTotal = precio * cantidad;
                txtMontoTotal.Text = montoTotal.ToString("F2");
            }
            else
            {
                txtMontoTotal.Text = "0.00";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                MessageBox.Show("Seleccione un producto primero.");
                return;
            }

            if (!decimal.TryParse(txtPrecioU.Text, out decimal precio) ||
                !int.TryParse(txtCantidadVendida.Text, out int cantidad))
            {
                MessageBox.Show("Datos inválidos.");
                return;
            }

            decimal montoTotal = precio * cantidad;

            dgvLista.Rows.Add(txtProducto.Text, precio.ToString("F2"), cantidad, montoTotal.ToString("F2"));


            var producto = Inventario.Productos.FirstOrDefault(p => p.Nombre == txtProducto.Text);
            if (producto != null)
            {
                producto.Stock -= cantidad;
                if (producto.Stock < 0) producto.Stock = 0;

            }

            txtCantidadVendida.Text = "1";
            txtMontoTotal.Text = "0.00";
            CalculoTotal();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvLista.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto para eliminar.");
                return;
            }

            var fila = dgvLista.SelectedRows[0];
            string nombreProducto = fila.Cells["Nombre"].Value?.ToString();
            int cantidad = int.Parse(fila.Cells["CantidadVendida"].Value?.ToString() ?? "0");

            var producto = Inventario.Productos.FirstOrDefault(p => p.Nombre == nombreProducto);
            if (producto != null)
            {
                producto.Stock += cantidad;
            }

            dgvLista.Rows.Remove(fila);

            CalculoTotal();
            RefrescarInventario();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            string codigoRecibo = cmbRecibo.SelectedItem?.ToString() ?? "N/A";
            string fecha = DateTime.Now.ToString("dd/MM/yyyy");

            StringBuilder recibo = new StringBuilder();
            recibo.AppendLine("+-------------------------------------+");
            recibo.AppendLine($"|              RECIBO: {codigoRecibo}              |");
            recibo.AppendLine("+-------------------------------------+");
            recibo.AppendLine($" Fecha: {fecha}");
            recibo.AppendLine();

            foreach (DataGridViewRow fila in dgvLista.Rows)
            {
                if (fila.IsNewRow) continue;

                string nombre = fila.Cells["Nombre"].Value?.ToString();
                string precio = fila.Cells["PrecioUnitario"].Value?.ToString();
                string cantidad = fila.Cells["CantidadVendida"].Value?.ToString();
                string monto = fila.Cells["MontoTotal"].Value?.ToString();

                recibo.AppendLine($"| {nombre}      {cantidad} x {precio} = {monto}");
            }

            recibo.AppendLine();
            recibo.AppendLine($" Subtotal: {txtSubTotal.Text}");
            recibo.AppendLine($" IGV: {txtIGV.Text}");
            recibo.AppendLine($" Total: {txtTotal.Text}");
            recibo.AppendLine();
            recibo.AppendLine(" Observaciones:");
            recibo.AppendLine(txtObservaciones.Text);

            MessageBox.Show(recibo.ToString(), "Boleta de Compra");
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            RefrescarInventario();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
