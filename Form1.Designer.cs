namespace PELICULAS5069722
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtCodigo = new TextBox();
            txtTitulo = new TextBox();
            txtDuracion = new TextBox();
            butConsulta = new Button();
            butAlta = new Button();
            butBaja = new Button();
            ButModificacion = new Button();
            butSalir = new Button();
            butAceptar = new Button();
            butCancelar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.InactiveCaption;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(316, 25);
            label1.Name = "label1";
            label1.Size = new Size(120, 30);
            label1.TabIndex = 0;
            label1.Text = "Peliculas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Narrow", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(56, 109);
            label2.Name = "label2";
            label2.Size = new Size(61, 24);
            label2.TabIndex = 1;
            label2.Text = "Codigo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Narrow", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(56, 162);
            label3.Name = "label3";
            label3.Size = new Size(49, 24);
            label3.TabIndex = 2;
            label3.Text = "Titulo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(56, 215);
            label4.Name = "label4";
            label4.Size = new Size(83, 25);
            label4.TabIndex = 3;
            label4.Text = "Duración";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(359, 215);
            label5.Name = "label5";
            label5.Size = new Size(77, 25);
            label5.TabIndex = 4;
            label5.Text = "Minutos";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(184, 109);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(150, 31);
            txtCodigo.TabIndex = 5;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(184, 162);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(458, 31);
            txtTitulo.TabIndex = 6;
            // 
            // txtDuracion
            // 
            txtDuracion.Location = new Point(184, 215);
            txtDuracion.Name = "txtDuracion";
            txtDuracion.Size = new Size(150, 31);
            txtDuracion.TabIndex = 7;
            // 
            // butConsulta
            // 
            butConsulta.Location = new Point(95, 317);
            butConsulta.Name = "butConsulta";
            butConsulta.Size = new Size(112, 34);
            butConsulta.TabIndex = 8;
            butConsulta.Text = "Consulta";
            butConsulta.UseVisualStyleBackColor = true;
            butConsulta.Click += butConsulta_Click;
            // 
            // butAlta
            // 
            butAlta.Location = new Point(241, 317);
            butAlta.Name = "butAlta";
            butAlta.Size = new Size(112, 34);
            butAlta.TabIndex = 9;
            butAlta.Text = "Alta";
            butAlta.UseVisualStyleBackColor = true;
            butAlta.Click += butAlta_Click;
            // 
            // butBaja
            // 
            butBaja.Location = new Point(394, 317);
            butBaja.Name = "butBaja";
            butBaja.Size = new Size(112, 34);
            butBaja.TabIndex = 10;
            butBaja.Text = "Baja";
            butBaja.UseVisualStyleBackColor = true;
            butBaja.Click += butBaja_Click;
            // 
            // ButModificacion
            // 
            ButModificacion.Location = new Point(530, 317);
            ButModificacion.Name = "ButModificacion";
            ButModificacion.Size = new Size(126, 34);
            ButModificacion.TabIndex = 11;
            ButModificacion.Text = "Modificación";
            ButModificacion.UseVisualStyleBackColor = true;
            ButModificacion.Click += ButModificacion_Click;
            // 
            // butSalir
            // 
            butSalir.Location = new Point(318, 471);
            butSalir.Name = "butSalir";
            butSalir.Size = new Size(112, 34);
            butSalir.TabIndex = 12;
            butSalir.Text = "Salir";
            butSalir.UseVisualStyleBackColor = true;
            butSalir.Click += butSalir_Click;
            // 
            // butAceptar
            // 
            butAceptar.Location = new Point(164, 384);
            butAceptar.Name = "butAceptar";
            butAceptar.Size = new Size(112, 34);
            butAceptar.TabIndex = 13;
            butAceptar.Text = "Aceptar";
            butAceptar.UseVisualStyleBackColor = true;
            butAceptar.Click += butAceptar_Click;
            // 
            // butCancelar
            // 
            butCancelar.Location = new Point(456, 384);
            butCancelar.Name = "butCancelar";
            butCancelar.Size = new Size(112, 34);
            butCancelar.TabIndex = 14;
            butCancelar.Text = "Cancelar";
            butCancelar.UseVisualStyleBackColor = true;
            butCancelar.Click += butCancelar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(705, 531);
            Controls.Add(butCancelar);
            Controls.Add(butAceptar);
            Controls.Add(butSalir);
            Controls.Add(ButModificacion);
            Controls.Add(butBaja);
            Controls.Add(butAlta);
            Controls.Add(butConsulta);
            Controls.Add(txtDuracion);
            Controls.Add(txtTitulo);
            Controls.Add(txtCodigo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtCodigo;
        private TextBox txtTitulo;
        private TextBox txtDuracion;
        private Button butConsulta;
        private Button butAlta;
        private Button butBaja;
        private Button ButModificacion;
        private Button butSalir;
        private Button butAceptar;
        private Button butCancelar;
    }
}