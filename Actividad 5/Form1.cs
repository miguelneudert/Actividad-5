using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
       

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void tbnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellidos = txtApellidos.Text;
            string edad = txtEdad.Text;
            string estatura = txtEstatura.Text;
            string telefono = txtTelefono.Text;
            string genero = "";

            if (rbHombre.Checked)
                genero = "Masculino";
            else if (rbMujer.Checked)
                genero = "Femenino";

            string datos = $"Nombres: {nombre}\r\n" +
                           $"Apellidos: {apellidos}\r\n" +
                           $"Edad: {edad}\r\n" +
                           $"Estatura: {estatura}\r\n" +
                           $"Telefono: {telefono}\r\n" +
                           $"Genero: {genero}";

            string rutaArchivo = @"C:\Users\ygbal\Documents\3M_DAtos_20261102.txt";

            bool archivoExiste = File.Exists(rutaArchivo);

            using (StreamWriter escritor = new StreamWriter(rutaArchivo, true))
            {
                if (archivoExiste)
                {
                    escritor.WriteLine();
                }

                escritor.WriteLine(datos);
            }

            MessageBox.Show("Datos Guardados Correctamente:\r\n" + datos,
                "Información - Actividad 04 Vr. 0002",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            TextBox cajaNombre = (TextBox)sender;

            if (!EsTextoValido(cajaNombre.Text))
            {
                MessageBox.Show("Ingrese valores correctos para el Nombre",
                    "Error Nombre",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                cajaNombre.Clear();
            }
        }

        private void txtEdad_TextChanged(object sender, EventArgs e)
        {
            if (!EsEnteroValido(txtEdad.Text))
            {
                MessageBox.Show("Ingrese valores correctos para la edad",
                    "Error Edad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtEdad.Clear();
            }
        }

        private bool EsEnteroValido(string valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
        
        }

        private void txtApellidos_TextChanged(object sender, EventArgs e)
        {
            TextBox cajaApellidos = (TextBox)sender;

            if (!EsTextoValido(cajaApellidos.Text))
            {
                MessageBox.Show("Ingrese valores correctos para el apellido",
                    "Error Apellido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                cajaApellidos.Clear();
            }
        }

        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        private void txtEstatura_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefono_Leave(object sender, EventArgs e)
        {

            TextBox textBox = (TextBox)sender;
            string input = textBox.Text;

            if (input.Length > 10)
            {
                if (!EsEnteroValidoDe10Digitos(input))
                {
                    textBox.BackColor = Color.Red;
                }
            }
            else if (!EsEnteroValidoDe10Digitos(input))
            {
                textBox.BackColor = Color.Yellow;
            }
            else
            {
                textBox.BackColor = Color.SeaGreen;
            }
        }

        private bool EsEnteroValidoDe10Digitos(string valor)
        {
            long resultado;
            return long.TryParse(valor, out resultado) && valor.Length == 10;
        
    }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtApellidos.Clear();
            txtNombre.Clear();
            txtEstatura.Clear();
            txtEdad.Clear();
            txtTelefono.Clear();

            rbMujer.Checked = false;
            rbHombre.Checked = false;
        }
    }
    }

