namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtDias;
        private System.Windows.Forms.RadioButton rbMaestro;
        private System.Windows.Forms.RadioButton rbOperario;
        private System.Windows.Forms.RadioButton rbPeon;
        private System.Windows.Forms.RadioButton rbEstable;
        private System.Windows.Forms.RadioButton rbContratado;
        private System.Windows.Forms.TextBox txtIngresos;
        private System.Windows.Forms.TextBox txtBonificacion;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblDias;
        private System.Windows.Forms.GroupBox gbCategoria;
        private System.Windows.Forms.GroupBox gbCondicion;
        private System.Windows.Forms.Label lblIngresos;
        private System.Windows.Forms.Label lblBonificacion;
        private System.Windows.Forms.Label lblTotal;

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
            txtNombre = new TextBox();
            txtDias = new TextBox();
            rbMaestro = new RadioButton();
            rbOperario = new RadioButton();
            rbPeon = new RadioButton();
            rbEstable = new RadioButton();
            rbContratado = new RadioButton();
            txtIngresos = new TextBox();
            txtBonificacion = new TextBox();
            txtTotal = new TextBox();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            lblNombre = new Label();
            lblDias = new Label();
            gbCategoria = new GroupBox();
            gbCondicion = new GroupBox();
            lblIngresos = new Label();
            lblBonificacion = new Label();
            lblTotal = new Label();
            gbCategoria.SuspendLayout();
            gbCondicion.SuspendLayout();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(150, 20);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 23);
            txtNombre.TabIndex = 1;
            // 
            // txtDias
            // 
            txtDias.Location = new Point(150, 60);
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(100, 23);
            txtDias.TabIndex = 3;
            // 
            // rbMaestro
            // 
            rbMaestro.Location = new Point(10, 20);
            rbMaestro.Name = "rbMaestro";
            rbMaestro.Size = new Size(104, 24);
            rbMaestro.TabIndex = 0;
            rbMaestro.Text = "Maestro";
            // 
            // rbOperario
            // 
            rbOperario.Location = new Point(10, 50);
            rbOperario.Name = "rbOperario";
            rbOperario.Size = new Size(104, 24);
            rbOperario.TabIndex = 1;
            rbOperario.Text = "Operario";
            // 
            // rbPeon
            // 
            rbPeon.Location = new Point(10, 80);
            rbPeon.Name = "rbPeon";
            rbPeon.Size = new Size(104, 24);
            rbPeon.TabIndex = 2;
            rbPeon.Text = "Peón";
            // 
            // rbEstable
            // 
            rbEstable.Location = new Point(10, 30);
            rbEstable.Name = "rbEstable";
            rbEstable.Size = new Size(104, 24);
            rbEstable.TabIndex = 0;
            rbEstable.Text = "Estable";
            // 
            // rbContratado
            // 
            rbContratado.Location = new Point(10, 60);
            rbContratado.Name = "rbContratado";
            rbContratado.Size = new Size(104, 24);
            rbContratado.TabIndex = 1;
            rbContratado.Text = "Contratado";
            // 
            // txtIngresos
            // 
            txtIngresos.Location = new Point(100, 240);
            txtIngresos.Name = "txtIngresos";
            txtIngresos.ReadOnly = true;
            txtIngresos.Size = new Size(100, 23);
            txtIngresos.TabIndex = 7;
            // 
            // txtBonificacion
            // 
            txtBonificacion.Location = new Point(100, 280);
            txtBonificacion.Name = "txtBonificacion";
            txtBonificacion.ReadOnly = true;
            txtBonificacion.Size = new Size(100, 23);
            txtBonificacion.TabIndex = 9;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(100, 320);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(100, 23);
            txtTotal.TabIndex = 11;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(350, 240);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(75, 23);
            btnCalcular.TabIndex = 12;
            btnCalcular.Text = "Calcular";
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(350, 280);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(350, 320);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "Salir";
            btnSalir.Click += btnSalir_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 20);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(110, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre y Apellido:";
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new Point(20, 60);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(90, 15);
            lblDias.TabIndex = 2;
            lblDias.Text = "Días trabajados:";
            // 
            // gbCategoria
            // 
            gbCategoria.Controls.Add(rbMaestro);
            gbCategoria.Controls.Add(rbOperario);
            gbCategoria.Controls.Add(rbPeon);
            gbCategoria.Location = new Point(20, 100);
            gbCategoria.Name = "gbCategoria";
            gbCategoria.Size = new Size(200, 120);
            gbCategoria.TabIndex = 4;
            gbCategoria.TabStop = false;
            gbCategoria.Text = "Categoría";
            // 
            // gbCondicion
            // 
            gbCondicion.Controls.Add(rbEstable);
            gbCondicion.Controls.Add(rbContratado);
            gbCondicion.Location = new Point(240, 100);
            gbCondicion.Name = "gbCondicion";
            gbCondicion.Size = new Size(200, 120);
            gbCondicion.TabIndex = 5;
            gbCondicion.TabStop = false;
            gbCondicion.Text = "Condición";
            // 
            // lblIngresos
            // 
            lblIngresos.AutoSize = true;
            lblIngresos.Location = new Point(20, 240);
            lblIngresos.Name = "lblIngresos";
            lblIngresos.Size = new Size(54, 15);
            lblIngresos.TabIndex = 6;
            lblIngresos.Text = "Ingresos:";
            // 
            // lblBonificacion
            // 
            lblBonificacion.AutoSize = true;
            lblBonificacion.Location = new Point(20, 280);
            lblBonificacion.Name = "lblBonificacion";
            lblBonificacion.Size = new Size(76, 15);
            lblBonificacion.TabIndex = 8;
            lblBonificacion.Text = "Bonificación:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(20, 320);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(35, 15);
            lblTotal.TabIndex = 10;
            lblTotal.Text = "Total:";
            // 
            // Form1
            // 
            ClientSize = new Size(480, 380);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblDias);
            Controls.Add(txtDias);
            Controls.Add(gbCategoria);
            Controls.Add(gbCondicion);
            Controls.Add(lblIngresos);
            Controls.Add(txtIngresos);
            Controls.Add(lblBonificacion);
            Controls.Add(txtBonificacion);
            Controls.Add(lblTotal);
            Controls.Add(txtTotal);
            Controls.Add(btnCalcular);
            Controls.Add(btnLimpiar);
            Controls.Add(btnSalir);
            Name = "Form1";
            Text = "FrmIngresos";
            gbCategoria.ResumeLayout(false);
            gbCondicion.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
