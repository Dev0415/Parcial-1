using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parcial_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {

            cmbCategoria.SelectedItem = "Seleccione una categoria";
            cmbPelicula.SelectedItem = "Seleccione una pelicula";
            txtResultado.Clear();   
            txtNombre.Clear();
            txtDUI.Clear();
        }
        

        private void btnAgegar_Click(object sender, EventArgs e)
        {
            ///Declaracion de variables
            int Cantidad;
            double precio = 0,subtotal =0,descuento =0,total =0; 
            //Entrada de datos
           String Categoria, Pelicula;
            Cantidad = int.Parse(txtResultado.Text);
            Categoria= cmbCategoria.SelectedItem.ToString();
            Pelicula =cmbPelicula.SelectedItem.ToString();



            switch
                (Categoria)
                {
                    case "Accion":
                        precio = 200;
                        break;
                    case "Romanticas":
                        precio = 350;
                        break;
                    case "Drama":
                        precio = 500;
                        break;
                    case "Infantiles":
                        precio = 250;
                        break;
                default:
                        MessageBox.Show("Categoria no valida");
                        break;
            }
            subtotal = Cantidad * precio;
            if (Cantidad >= 3)
            {
                descuento = subtotal * 0.10;
            }
            else
            {
                descuento = 0;
                total = subtotal - descuento;

                txtResultado.Text = Convert.ToString
                (
                   "***Datos de la compra***" +
                   "\r\n Nombre : " + Categoria +
                   "\r\n Nombre de la Pelicula : " + Pelicula +
                   "\r\n Cantidad de entrada: " + Cantidad +
                     "\r\n Precio de la entrada: " + precio +
                     "\r\n Subtotal: " + subtotal +
                        "\r\n Descuento: " + descuento +
                        "\r\n Total a pagar: " + total

               );
            }
        }
    }
}
