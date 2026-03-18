namespace RadioBotones
{
    partial class FrmNota
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNombre = new TextBox();
            txtNA = new TextBox();
            txtExamen = new TextBox();
            rbtM = new RadioButton();
            rbtV = new RadioButton();
            groupBox1 = new GroupBox();
            button1 = new Button();
            btLimpiar = new Button();
            btSalir = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 47);
            label1.Name = "label1";
            label1.Size = new Size(195, 23);
            label1.TabIndex = 0;
            label1.Text = "Nombre del Estudiante";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(29, 89);
            label2.Name = "label2";
            label2.Size = new Size(154, 23);
            label2.TabIndex = 1;
            label2.Text = "Nota Acumulativa";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(29, 129);
            label3.Name = "label3";
            label3.Size = new Size(146, 23);
            label3.TabIndex = 2;
            label3.Text = "Nota del Examen";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(246, 43);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(220, 27);
            txtNombre.TabIndex = 3;
            // 
            // txtNA
            // 
            txtNA.Location = new Point(246, 85);
            txtNA.Name = "txtNA";
            txtNA.Size = new Size(220, 27);
            txtNA.TabIndex = 4;
            // 
            // txtExamen
            // 
            txtExamen.Location = new Point(246, 128);
            txtExamen.Name = "txtExamen";
            txtExamen.Size = new Size(220, 27);
            txtExamen.TabIndex = 5;
            // 
            // rbtM
            // 
            rbtM.AutoSize = true;
            rbtM.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtM.Location = new Point(6, 53);
            rbtM.Name = "rbtM";
            rbtM.Size = new Size(104, 27);
            rbtM.TabIndex = 6;
            rbtM.TabStop = true;
            rbtM.Text = "Matutina";
            rbtM.UseVisualStyleBackColor = true;
            // 
            // rbtV
            // 
            rbtV.AutoSize = true;
            rbtV.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtV.Location = new Point(6, 98);
            rbtV.Name = "rbtV";
            rbtV.Size = new Size(115, 27);
            rbtV.TabIndex = 7;
            rbtV.TabStop = true;
            rbtV.Text = "Vespertina";
            rbtV.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbtM);
            groupBox1.Controls.Add(rbtV);
            groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(553, 47);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(192, 151);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Jornada";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(100, 305);
            button1.Name = "button1";
            button1.Size = new Size(182, 94);
            button1.TabIndex = 9;
            button1.Text = "Calcular Resultado";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btLimpiar
            // 
            btLimpiar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btLimpiar.Location = new Point(319, 305);
            btLimpiar.Name = "btLimpiar";
            btLimpiar.Size = new Size(179, 94);
            btLimpiar.TabIndex = 10;
            btLimpiar.Text = "LIMPIAR";
            btLimpiar.UseVisualStyleBackColor = true;
            btLimpiar.Click += btLimpiar_Click;
            // 
            // btSalir
            // 
            btSalir.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btSalir.Location = new Point(517, 305);
            btSalir.Name = "btSalir";
            btSalir.Size = new Size(171, 94);
            btSalir.TabIndex = 11;
            btSalir.Text = "SALIR";
            btSalir.UseVisualStyleBackColor = true;
            btSalir.Click += btSalir_Click;
            // 
            // FrmNota
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(800, 450);
            Controls.Add(btSalir);
            Controls.Add(btLimpiar);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            Controls.Add(txtExamen);
            Controls.Add(txtNA);
            Controls.Add(txtNombre);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmNota";
            Text = "FrmNota";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNombre;
        private TextBox txtNA;
        private TextBox txtExamen;
        private RadioButton rbtM;
        private RadioButton rbtV;
        private GroupBox groupBox1;
        private Button button1;
        private Button btLimpiar;
        private Button btSalir;
    }
}