using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace _3MLIDTS_AlexisDavid04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 🔹 Validar solo texto (nombre, apellidos)
        private bool EsTextoValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[a-zA-Z\s]+$");
        }

        // 🔹 Validar solo números
        private bool EsNumeroValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[0-9]+$");
        }

        // ✅ Evento guardar
        private void btnguardar_Click(object sender, EventArgs e)
        {
            string Nombre = txtNombre.Text.Trim();
            string Apellidos = txtApellidos.Text.Trim();
            string Edad = txtEdad.Text.Trim();
            string Estatura = txtEstatura.Text.Trim();
            string Telefono = txtTelefono.Text.Trim();

            string Genero = rbMasculino.Checked ? "Masculino" :
                            rbFemenino.Checked ? "Femenino" : "";

            // 🚨 Validaciones
            if (string.IsNullOrEmpty(Nombre) || !EsTextoValido(Nombre))
            {
                MessageBox.Show("Ingrese un nombre válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(Apellidos) || !EsTextoValido(Apellidos))
            {
                MessageBox.Show("Ingrese apellidos válidos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(Edad) || !EsNumeroValido(Edad))
            {
                MessageBox.Show("Ingrese una edad válida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(Estatura) || !EsNumeroValido(Estatura))
            {
                MessageBox.Show("Ingrese una estatura válida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(Telefono) || !EsNumeroValido(Telefono))
            {
                MessageBox.Show("Ingrese un teléfono válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(Genero))
            {
                MessageBox.Show("Seleccione un género", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 🔹 Preparar datos
            string datos = $"Nombre: {Nombre}\r\nApellidos: {Apellidos}\r\nEdad: {Edad}\r\nEstatura: {Estatura}\r\nTeléfono: {Telefono}\r\nGénero: {Genero}\r\n";

            // Mostrar confirmación
            MessageBox.Show(datos, "Registro Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Guardar en archivo
            string ruta = "C:/Users/alexi/Documents/3MDatosAgosto2025.txt";
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                writer.WriteLine(datos);
                writer.WriteLine(new string('-', 40));
            }

            // Limpiar campos
            LimpiarCampos();
        }

        // ✅ Evento cancelar
        private void btncancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // 🔹 Función limpiar
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
        }
    }
}
