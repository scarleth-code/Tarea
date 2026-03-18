namespace RadioBotones
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label = new Label();
            label2 = new Label();
            txtNaombre = new TextBox();
            txtMonto = new TextBox();
            rbtSin = new RadioButton();
            rbt10 = new RadioButton();
            rbt20 = new RadioButton();
            btCalcular = new Button();
            groupBox1 = new GroupBox();
            btSalir = new Button();
            btLimpiar = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label.Location = new Point(30, 48);
            label.Name = "label";
            label.Size = new Size(167, 23);
            label.TabIndex = 0;
            label.Text = "Nombre del Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 109);
            label2.Name = "label2";
            label2.Size = new Size(154, 23);
            label2.TabIndex = 1;
            label2.Text = "Monto de compra";
            // 
            // txtNaombre
            // 
            txtNaombre.Location = new Point(203, 44);
            txtNaombre.Name = "txtNaombre";
            txtNaombre.Size = new Size(195, 27);
            txtNaombre.TabIndex = 2;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(203, 108);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(195, 27);
            txtMonto.TabIndex = 3;
            // 
            // rbtSin
            // 
            rbtSin.AutoSize = true;
            rbtSin.Location = new Point(18, 37);
            rbtSin.Name = "rbtSin";
            rbtSin.Size = new Size(122, 24);
            rbtSin.TabIndex = 4;
            rbtSin.TabStop = true;
            rbtSin.Text = "Sin descuento";
            rbtSin.UseVisualStyleBackColor = true;
            // 
            // rbt10
            // 
            rbt10.AutoSize = true;
            rbt10.Location = new Point(18, 82);
            rbt10.Name = "rbt10";
            rbt10.Size = new Size(130, 24);
            rbt10.TabIndex = 5;
            rbt10.TabStop = true;
            rbt10.Text = "10% descuento";
            rbt10.UseVisualStyleBackColor = true;
            // 
            // rbt20
            // 
            rbt20.AutoSize = true;
            rbt20.Location = new Point(18, 124);
            rbt20.Name = "rbt20";
            rbt20.Size = new Size(130, 24);
            rbt20.TabIndex = 6;
            rbt20.TabStop = true;
            rbt20.Text = "20% descuento";
            rbt20.UseVisualStyleBackColor = true;
            // 
            // btCalcular
            // 
            btCalcular.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btCalcular.Location = new Point(87, 312);
            btCalcular.Name = "btCalcular";
            btCalcular.Size = new Size(195, 87);
            btCalcular.TabIndex = 7;
            btCalcular.Text = "Total Calcular";
            btCalcular.UseVisualStyleBackColor = true;
            btCalcular.Click += btCalcular_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbtSin);
            groupBox1.Controls.Add(rbt10);
            groupBox1.Controls.Add(rbt20);
            groupBox1.Location = new Point(515, 32);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(188, 173);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tipo de cliente";
            // 
            // btSalir
            // 
            btSalir.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btSalir.Location = new Point(557, 308);
            btSalir.Name = "btSalir";
            btSalir.Size = new Size(181, 94);
            btSalir.TabIndex = 9;
            btSalir.Text = "Salir";
            btSalir.UseVisualStyleBackColor = true;
            btSalir.Click += btSalir_Click;
            // 
            // btLimpiar
            // 
            btLimpiar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btLimpiar.Location = new Point(314, 308);
            btLimpiar.Name = "btLimpiar";
            btLimpiar.Size = new Size(205, 91);
            btLimpiar.TabIndex = 10;
            btLimpiar.Text = "Limpiar";
            btLimpiar.UseVisualStyleBackColor = true;
            btLimpiar.Click += btLimpiar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btLimpiar);
            Controls.Add(btSalir);
            Controls.Add(groupBox1);
            Controls.Add(btCalcular);
            Controls.Add(txtMonto);
            Controls.Add(txtNaombre);
            Controls.Add(label2);
            Controls.Add(label);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label;
        private Label label2;
        private TextBox txtNaombre;
        private TextBox txtMonto;
        private RadioButton rbtSin;
        private RadioButton rbt10;
        private RadioButton rbt20;
        private Button btCalcular;
        private GroupBox groupBox1;
        private Button btSalir;
        private Button btLimpiar;
    }
}
