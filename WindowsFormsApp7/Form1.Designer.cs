namespace WindowsFormsApp7
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpTamano = new System.Windows.Forms.GroupBox();
            this.rbFamiliar = new System.Windows.Forms.RadioButton();
            this.rbPersonal = new System.Windows.Forms.RadioButton();
            this.rbMediana = new System.Windows.Forms.RadioButton();
            this.grpExtras = new System.Windows.Forms.GroupBox();
            this.chkVegetales = new System.Windows.Forms.CheckBox();
            this.chkPepperoni = new System.Windows.Forms.CheckBox();
            this.chkQueso = new System.Windows.Forms.CheckBox();
            this.grpEntrega = new System.Windows.Forms.GroupBox();
            this.rbLocal = new System.Windows.Forms.RadioButton();
            this.rbDomicilio = new System.Windows.Forms.RadioButton();
            this.rbLlevar = new System.Windows.Forms.RadioButton();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTxtDescuento = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblRecargo = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblTxtRecargo = new System.Windows.Forms.Label();
            this.lblTxtSubtotal = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.pnlEncabezado.SuspendLayout();
            this.grpTamano.SuspendLayout();
            this.grpExtras.SuspendLayout();
            this.grpEntrega.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCliente
            // 
            this.grpCliente.Controls.Add(this.nudCantidad);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblCantidad);
            this.grpCliente.Controls.Add(this.lblTelefono);
            this.grpCliente.Controls.Add(this.lblNombre);
            this.grpCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCliente.ForeColor = System.Drawing.Color.Firebrick;
            this.grpCliente.Location = new System.Drawing.Point(12, 118);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(776, 101);
            this.grpCliente.TabIndex = 0;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del pedido";
            // 
            // nudCantidad
            // 
            this.nudCantidad.Location = new System.Drawing.Point(571, 62);
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(150, 22);
            this.nudCantidad.TabIndex = 5;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(113, 62);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(289, 22);
            this.txtTelefono.TabIndex = 4;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(167, 28);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(592, 22);
            this.txtNombre.TabIndex = 3;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblCantidad.Location = new System.Drawing.Point(491, 65);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(64, 16);
            this.lblCantidad.TabIndex = 2;
            this.lblCantidad.Text = "Cantidad:";
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelefono.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblTelefono.Location = new System.Drawing.Point(43, 65);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(64, 16);
            this.lblTelefono.TabIndex = 1;
            this.lblTelefono.Text = "Teléfono:";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblNombre.Location = new System.Drawing.Point(43, 31);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(118, 16);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre completo:";
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.Brown;
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Location = new System.Drawing.Point(12, 12);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(776, 100);
            this.pnlEncabezado.TabIndex = 1;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblSubtitulo.Location = new System.Drawing.Point(330, 46);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(151, 20);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Registro de pedidos";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTitulo.Location = new System.Drawing.Point(256, 13);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(299, 33);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Pizzería La Toscana";
            // 
            // grpTamano
            // 
            this.grpTamano.Controls.Add(this.rbFamiliar);
            this.grpTamano.Controls.Add(this.rbPersonal);
            this.grpTamano.Controls.Add(this.rbMediana);
            this.grpTamano.Location = new System.Drawing.Point(12, 240);
            this.grpTamano.Name = "grpTamano";
            this.grpTamano.Size = new System.Drawing.Size(246, 142);
            this.grpTamano.TabIndex = 2;
            this.grpTamano.TabStop = false;
            this.grpTamano.Text = "Tamaño";
            // 
            // rbFamiliar
            // 
            this.rbFamiliar.AutoSize = true;
            this.rbFamiliar.Location = new System.Drawing.Point(22, 105);
            this.rbFamiliar.Name = "rbFamiliar";
            this.rbFamiliar.Size = new System.Drawing.Size(60, 17);
            this.rbFamiliar.TabIndex = 5;
            this.rbFamiliar.TabStop = true;
            this.rbFamiliar.Text = "Familiar";
            this.rbFamiliar.UseVisualStyleBackColor = true;
            this.rbFamiliar.CheckedChanged += new System.EventHandler(this.rbTamano_CheckedChanged);
            // 
            // rbPersonal
            // 
            this.rbPersonal.AutoSize = true;
            this.rbPersonal.Location = new System.Drawing.Point(22, 33);
            this.rbPersonal.Name = "rbPersonal";
            this.rbPersonal.Size = new System.Drawing.Size(66, 17);
            this.rbPersonal.TabIndex = 4;
            this.rbPersonal.TabStop = true;
            this.rbPersonal.Text = "Personal";
            this.rbPersonal.UseVisualStyleBackColor = true;
            this.rbPersonal.CheckedChanged += new System.EventHandler(this.rbTamano_CheckedChanged);
            // 
            // rbMediana
            // 
            this.rbMediana.AutoSize = true;
            this.rbMediana.Location = new System.Drawing.Point(22, 69);
            this.rbMediana.Name = "rbMediana";
            this.rbMediana.Size = new System.Drawing.Size(66, 17);
            this.rbMediana.TabIndex = 0;
            this.rbMediana.TabStop = true;
            this.rbMediana.Text = "Mediana";
            this.rbMediana.UseVisualStyleBackColor = true;
            this.rbMediana.CheckedChanged += new System.EventHandler(this.rbTamano_CheckedChanged);
            // 
            // grpExtras
            // 
            this.grpExtras.Controls.Add(this.chkVegetales);
            this.grpExtras.Controls.Add(this.chkPepperoni);
            this.grpExtras.Controls.Add(this.chkQueso);
            this.grpExtras.Location = new System.Drawing.Point(274, 240);
            this.grpExtras.Name = "grpExtras";
            this.grpExtras.Size = new System.Drawing.Size(246, 142);
            this.grpExtras.TabIndex = 3;
            this.grpExtras.TabStop = false;
            this.grpExtras.Text = "Extras";
            // 
            // chkVegetales
            // 
            this.chkVegetales.AutoSize = true;
            this.chkVegetales.Location = new System.Drawing.Point(24, 105);
            this.chkVegetales.Name = "chkVegetales";
            this.chkVegetales.Size = new System.Drawing.Size(73, 17);
            this.chkVegetales.TabIndex = 2;
            this.chkVegetales.Text = "Vegetales";
            this.chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            this.chkPepperoni.AutoSize = true;
            this.chkPepperoni.Location = new System.Drawing.Point(24, 70);
            this.chkPepperoni.Name = "chkPepperoni";
            this.chkPepperoni.Size = new System.Drawing.Size(74, 17);
            this.chkPepperoni.TabIndex = 1;
            this.chkPepperoni.Text = "Pepperoni";
            this.chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkQueso
            // 
            this.chkQueso.AutoSize = true;
            this.chkQueso.Location = new System.Drawing.Point(24, 34);
            this.chkQueso.Name = "chkQueso";
            this.chkQueso.Size = new System.Drawing.Size(83, 17);
            this.chkQueso.TabIndex = 0;
            this.chkQueso.Text = "Queso extra";
            this.chkQueso.UseVisualStyleBackColor = true;
            // 
            // grpEntrega
            // 
            this.grpEntrega.Controls.Add(this.rbLocal);
            this.grpEntrega.Controls.Add(this.rbDomicilio);
            this.grpEntrega.Controls.Add(this.rbLlevar);
            this.grpEntrega.Location = new System.Drawing.Point(535, 240);
            this.grpEntrega.Name = "grpEntrega";
            this.grpEntrega.Size = new System.Drawing.Size(253, 142);
            this.grpEntrega.TabIndex = 3;
            this.grpEntrega.TabStop = false;
            this.grpEntrega.Text = "Entrega";
            // 
            // rbLocal
            // 
            this.rbLocal.AutoSize = true;
            this.rbLocal.Location = new System.Drawing.Point(16, 104);
            this.rbLocal.Name = "rbLocal";
            this.rbLocal.Size = new System.Drawing.Size(74, 17);
            this.rbLocal.TabIndex = 6;
            this.rbLocal.TabStop = true;
            this.rbLocal.Text = "En el local";
            this.rbLocal.UseVisualStyleBackColor = true;
            // 
            // rbDomicilio
            // 
            this.rbDomicilio.AutoSize = true;
            this.rbDomicilio.Location = new System.Drawing.Point(16, 70);
            this.rbDomicilio.Name = "rbDomicilio";
            this.rbDomicilio.Size = new System.Drawing.Size(75, 17);
            this.rbDomicilio.TabIndex = 7;
            this.rbDomicilio.TabStop = true;
            this.rbDomicilio.Text = "A domicilio";
            this.rbDomicilio.UseVisualStyleBackColor = true;
            // 
            // rbLlevar
            // 
            this.rbLlevar.AutoSize = true;
            this.rbLlevar.Location = new System.Drawing.Point(16, 34);
            this.rbLlevar.Name = "rbLlevar";
            this.rbLlevar.Size = new System.Drawing.Size(75, 17);
            this.rbLlevar.TabIndex = 8;
            this.rbLlevar.TabStop = true;
            this.rbLlevar.Text = "Para llevar";
            this.rbLlevar.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            this.pnlResumen.BackColor = System.Drawing.Color.MistyRose;
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblTotal);
            this.pnlResumen.Controls.Add(this.lblTxtDescuento);
            this.pnlResumen.Controls.Add(this.lblDescuento);
            this.pnlResumen.Controls.Add(this.lblRecargo);
            this.pnlResumen.Controls.Add(this.lblSubtotal);
            this.pnlResumen.Controls.Add(this.lblTxtRecargo);
            this.pnlResumen.Controls.Add(this.lblTxtSubtotal);
            this.pnlResumen.Location = new System.Drawing.Point(12, 398);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(776, 118);
            this.pnlResumen.TabIndex = 4;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTotal.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotal.Location = new System.Drawing.Point(32, 90);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(196, 16);
            this.lblTotal.TabIndex = 10;
            this.lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";
            // 
            // lblTxtDescuento
            // 
            this.lblTxtDescuento.AutoSize = true;
            this.lblTxtDescuento.Location = new System.Drawing.Point(42, 38);
            this.lblTxtDescuento.Name = "lblTxtDescuento";
            this.lblTxtDescuento.Size = new System.Drawing.Size(62, 13);
            this.lblTxtDescuento.TabIndex = 5;
            this.lblTxtDescuento.Text = "Descuento:";
            // 
            // lblDescuento
            // 
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Location = new System.Drawing.Point(125, 38);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(53, 13);
            this.lblDescuento.TabIndex = 9;
            this.lblDescuento.Text = "RD$ 0.00";
            // 
            // lblRecargo
            // 
            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Location = new System.Drawing.Point(125, 65);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Size = new System.Drawing.Size(53, 13);
            this.lblRecargo.TabIndex = 8;
            this.lblRecargo.Text = "RD$ 0.00";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(125, 16);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(53, 13);
            this.lblSubtotal.TabIndex = 7;
            this.lblSubtotal.Text = "RD$ 0.00";
            // 
            // lblTxtRecargo
            // 
            this.lblTxtRecargo.AutoSize = true;
            this.lblTxtRecargo.Location = new System.Drawing.Point(42, 65);
            this.lblTxtRecargo.Name = "lblTxtRecargo";
            this.lblTxtRecargo.Size = new System.Drawing.Size(51, 13);
            this.lblTxtRecargo.TabIndex = 6;
            this.lblTxtRecargo.Text = "Recargo:";
            // 
            // lblTxtSubtotal
            // 
            this.lblTxtSubtotal.AutoSize = true;
            this.lblTxtSubtotal.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblTxtSubtotal.Location = new System.Drawing.Point(42, 16);
            this.lblTxtSubtotal.Name = "lblTxtSubtotal";
            this.lblTxtSubtotal.Size = new System.Drawing.Size(49, 13);
            this.lblTxtSubtotal.TabIndex = 0;
            this.lblTxtSubtotal.Text = "Subtotal:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnSalir);
            this.panel1.Controls.Add(this.btnLimpiar);
            this.panel1.Controls.Add(this.btnCalcular);
            this.panel1.Location = new System.Drawing.Point(12, 522);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(776, 62);
            this.panel1.TabIndex = 5;
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(567, 15);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(154, 35);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(299, 15);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(154, 35);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "\tLimpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(46, 15);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(154, 34);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 601);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.grpEntrega);
            this.Controls.Add(this.grpExtras);
            this.Controls.Add(this.grpTamano);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.grpCliente);
            this.Name = "Form1";
            this.Text = "La Toscana-Pedidos";
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.grpTamano.ResumeLayout(false);
            this.grpTamano.PerformLayout();
            this.grpExtras.ResumeLayout(false);
            this.grpExtras.PerformLayout();
            this.grpEntrega.ResumeLayout(false);
            this.grpEntrega.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.GroupBox grpTamano;
        private System.Windows.Forms.GroupBox grpExtras;
        private System.Windows.Forms.GroupBox grpEntrega;
        private System.Windows.Forms.RadioButton rbFamiliar;
        private System.Windows.Forms.RadioButton rbPersonal;
        private System.Windows.Forms.RadioButton rbMediana;
        private System.Windows.Forms.CheckBox chkVegetales;
        private System.Windows.Forms.CheckBox chkPepperoni;
        private System.Windows.Forms.CheckBox chkQueso;
        private System.Windows.Forms.RadioButton rbLocal;
        private System.Windows.Forms.RadioButton rbDomicilio;
        private System.Windows.Forms.RadioButton rbLlevar;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblTxtDescuento;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblTxtRecargo;
        private System.Windows.Forms.Label lblTxtSubtotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnLimpiar;
    }
}

