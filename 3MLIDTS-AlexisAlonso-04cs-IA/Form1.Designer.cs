namespace _3MLIDTS_AlexisDavid04
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.Label lblEstatura;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblGenero;

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.TextBox txtEstatura;
        private System.Windows.Forms.TextBox txtTelefono;

        private System.Windows.Forms.RadioButton rbMasculino;
        private System.Windows.Forms.RadioButton rbFemenino;
        private System.Windows.Forms.GroupBox gbGenero;

        private System.Windows.Forms.Button btnguardar;
        private System.Windows.Forms.Button btncancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.lblEstatura = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblGenero = new System.Windows.Forms.Label();

            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.txtEstatura = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();

            this.rbMasculino = new System.Windows.Forms.RadioButton();
            this.rbFemenino = new System.Windows.Forms.RadioButton();
            this.gbGenero = new System.Windows.Forms.GroupBox();

            this.btnguardar = new System.Windows.Forms.Button();
            this.btncancelar = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(520, 570);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Text = "Formulario de Registro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // 
            // lblTitulo
            // 
            this.lblTitulo.Text = "Formulario de Registro";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(95, 20);

            // 
            // Labels
            // 
            int lblX = 50, txtX = 190, startY = 90, spacing = 55;

            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblNombre.Location = new System.Drawing.Point(lblX, startY);

            this.lblApellidos.Text = "Apellidos:";
            this.lblApellidos.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblApellidos.Location = new System.Drawing.Point(lblX, startY + spacing);

            this.lblEdad.Text = "Edad:";
            this.lblEdad.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblEdad.Location = new System.Drawing.Point(lblX, startY + spacing * 2);

            this.lblEstatura.Text = "Estatura:";
            this.lblEstatura.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblEstatura.Location = new System.Drawing.Point(lblX, startY + spacing * 3);

            this.lblTelefono.Text = "Teléfono:";
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTelefono.Location = new System.Drawing.Point(lblX, startY + spacing * 4);

            this.lblGenero.Text = "Género:";
            this.lblGenero.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblGenero.Location = new System.Drawing.Point(lblX, startY + spacing * 5);

            // 
            // TextBox comunes
            // 
            int boxWidth = 230, boxHeight = 30;

            this.txtNombre.Location = new System.Drawing.Point(txtX, startY);
            this.txtNombre.Size = new System.Drawing.Size(boxWidth, boxHeight);
            this.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtApellidos.Location = new System.Drawing.Point(txtX, startY + spacing);
            this.txtApellidos.Size = new System.Drawing.Size(boxWidth, boxHeight);
            this.txtApellidos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtEdad.Location = new System.Drawing.Point(txtX, startY + spacing * 2);
            this.txtEdad.Size = new System.Drawing.Size(boxWidth, boxHeight);
            this.txtEdad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtEstatura.Location = new System.Drawing.Point(txtX, startY + spacing * 3);
            this.txtEstatura.Size = new System.Drawing.Size(boxWidth, boxHeight);
            this.txtEstatura.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtTelefono.Location = new System.Drawing.Point(txtX, startY + spacing * 4);
            this.txtTelefono.Size = new System.Drawing.Size(boxWidth, boxHeight);
            this.txtTelefono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // GroupBox Genero
            // 
            this.gbGenero.Text = "";
            this.gbGenero.Location = new System.Drawing.Point(txtX, startY + spacing * 5 - 10);
            this.gbGenero.Size = new System.Drawing.Size(230, 55);

            this.rbMasculino.Text = "Masculino";
            this.rbMasculino.Location = new System.Drawing.Point(15, 20);
            this.rbMasculino.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.rbFemenino.Text = "Femenino";
            this.rbFemenino.Location = new System.Drawing.Point(120, 20);
            this.rbFemenino.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.gbGenero.Controls.Add(this.rbMasculino);
            this.gbGenero.Controls.Add(this.rbFemenino);

            // 
            // Botones
            // 
            this.btnguardar.Text = "Guardar";
            this.btnguardar.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnguardar.ForeColor = System.Drawing.Color.White;
            this.btnguardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnguardar.FlatAppearance.BorderSize = 0;
            this.btnguardar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnguardar.Size = new System.Drawing.Size(130, 45);
            this.btnguardar.Location = new System.Drawing.Point(100, 480);
            this.btnguardar.Click += new System.EventHandler(this.btnguardar_Click);

            this.btncancelar.Text = "Cancelar";
            this.btncancelar.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btncancelar.ForeColor = System.Drawing.Color.White;
            this.btncancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btncancelar.FlatAppearance.BorderSize = 0;
            this.btncancelar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btncancelar.Size = new System.Drawing.Size(130, 45);
            this.btncancelar.Location = new System.Drawing.Point(260, 480);
            this.btncancelar.Click += new System.EventHandler(this.btncancelar_Click);

            // 
            // Form1 Controls
            // 
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblApellidos);
            this.Controls.Add(this.lblEdad);
            this.Controls.Add(this.lblEstatura);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.lblGenero);

            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtApellidos);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.txtEstatura);
            this.Controls.Add(this.txtTelefono);

            this.Controls.Add(this.gbGenero);

            this.Controls.Add(this.btnguardar);
            this.Controls.Add(this.btncancelar);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
