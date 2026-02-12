using InventarioProductos.BDContext;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventarioProductos
{
    public partial class Form1 : Form
    {
        InventarioProductosEntities Data = new InventarioProductosEntities();   
        public Form1()
        {
            InitializeComponent();
            Refrescar();
        }

        private void btncrear_Click(object sender, EventArgs e)
        {
            Productos pr = new Productos();
            pr.Producto = txtproducto.Text;
            pr.Precio = decimal.Parse(txtprecio.Text);
            pr.Stock = int.Parse(txtstock.Text);

            Data.Productos.Add(pr);
            Data.SaveChanges();

            MessageBox.Show("Felicidades, Producto agregado");
            Refrescar();
        }

        private void Refrescar()
        {
            dataGridView1.DataSource = Data.Productos.ToList();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);

            var producto = Data.Productos.Find(id);

            if (producto != null)
            {
                Data.Productos.Remove(producto);
                Data.SaveChanges();

                MessageBox.Show("Producto eliminado");
                Refrescar();
            }
            else
            {
                MessageBox.Show("Producto no encontrado");
            }
        }

        private void btnread_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);

            var producto = Data.Productos.Find(id);

            if (producto != null)
            {
                txtproducto.Text = producto.Producto;
                txtprecio.Text = producto.Precio.ToString();
                txtstock.Text = producto.Stock.ToString();
            }
            else
            {
                MessageBox.Show("Producto no encontrado");
            }
        }

        private void btnActualiza_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);

            var producto = Data.Productos.Find(id);

            if (producto != null)
            {
                producto.Precio = decimal.Parse(txtprecio.Text);
                producto.Stock = int.Parse(txtstock.Text);

                Data.SaveChanges();
                MessageBox.Show("Excelente!!!, Producto actualizado");
                Refrescar();
            }
            else
            {
                MessageBox.Show("Producto no encontrado");
            }
        }
    }
}
