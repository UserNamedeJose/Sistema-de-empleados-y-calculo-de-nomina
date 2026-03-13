namespace Sistema_de_empleados_y_calculo_de_nomina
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
            txtId = new TextBox();
            txtNombre = new TextBox();
            label1 = new Label();
            label2 = new Label();
            cmbDepartamento = new ComboBox();
            cmbTipo = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            btnAgregar = new Button();
            btnCalcular = new Button();
            label5 = new Label();
            txtSalarioTotal = new TextBox();
            txtBonificacion = new TextBox();
            label6 = new Label();
            txtSalarioNeto = new TextBox();
            label7 = new Label();
            txtDeduccion = new TextBox();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtHoras = new TextBox();
            txtSalario = new TextBox();
            cbBonificacion = new CheckBox();
            cbDeduccion = new CheckBox();
            dataGridView1 = new DataGridView();
            btnBuscar = new Button();
            txtBuscar = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(190, 29);
            txtId.Name = "txtId";
            txtId.Size = new Size(150, 31);
            txtId.TabIndex = 0;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(190, 87);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(150, 31);
            txtNombre.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(142, 35);
            label1.Name = "label1";
            label1.Size = new Size(30, 25);
            label1.TabIndex = 2;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(106, 93);
            label2.Name = "label2";
            label2.Size = new Size(78, 25);
            label2.TabIndex = 3;
            label2.Text = "Nombre";
            // 
            // cmbDepartamento
            // 
            cmbDepartamento.FormattingEnabled = true;
            cmbDepartamento.Items.AddRange(new object[] { "Produccion", "RecursosHumanos", "Compras", "Ventas" });
            cmbDepartamento.Location = new Point(190, 189);
            cmbDepartamento.Name = "cmbDepartamento";
            cmbDepartamento.Size = new Size(182, 33);
            cmbDepartamento.TabIndex = 4;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Permanente", "Temporal", "Por_horas" });
            cmbTipo.Location = new Point(190, 242);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(182, 33);
            cmbTipo.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 192);
            label3.Name = "label3";
            label3.Size = new Size(127, 25);
            label3.TabIndex = 7;
            label3.Text = "Departamento";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(52, 245);
            label4.Name = "label4";
            label4.Size = new Size(132, 25);
            label4.TabIndex = 8;
            label4.Text = "Tipo Empleado";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(190, 366);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(112, 34);
            btnAgregar.TabIndex = 9;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(173, 652);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(112, 34);
            btnCalcular.TabIndex = 10;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(102, 409);
            label5.Name = "label5";
            label5.Size = new Size(65, 25);
            label5.TabIndex = 11;
            label5.Text = "Salario";
            // 
            // txtSalarioTotal
            // 
            txtSalarioTotal.Location = new Point(173, 406);
            txtSalarioTotal.Name = "txtSalarioTotal";
            txtSalarioTotal.Size = new Size(150, 31);
            txtSalarioTotal.TabIndex = 12;
            // 
            // txtBonificacion
            // 
            txtBonificacion.Location = new Point(173, 452);
            txtBonificacion.Name = "txtBonificacion";
            txtBonificacion.Size = new Size(150, 31);
            txtBonificacion.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(60, 452);
            label6.Name = "label6";
            label6.Size = new Size(107, 25);
            label6.TabIndex = 14;
            label6.Text = "Bonificacion";
            // 
            // txtSalarioNeto
            // 
            txtSalarioNeto.Location = new Point(173, 544);
            txtSalarioNeto.Name = "txtSalarioNeto";
            txtSalarioNeto.Size = new Size(150, 31);
            txtSalarioNeto.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(52, 544);
            label7.Name = "label7";
            label7.Size = new Size(109, 25);
            label7.TabIndex = 18;
            label7.Text = "Salario Neto";
            // 
            // txtDeduccion
            // 
            txtDeduccion.Location = new Point(173, 498);
            txtDeduccion.Name = "txtDeduccion";
            txtDeduccion.Size = new Size(150, 31);
            txtDeduccion.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(65, 504);
            label8.Name = "label8";
            label8.Size = new Size(96, 25);
            label8.TabIndex = 16;
            label8.Text = "Deduccion";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(48, 134);
            label9.Name = "label9";
            label9.Size = new Size(136, 25);
            label9.TabIndex = 21;
            label9.Text = "Salario Mensual";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(37, 303);
            label10.Name = "label10";
            label10.Size = new Size(147, 25);
            label10.TabIndex = 23;
            label10.Text = "Horas Trabajadas";
            label10.Click += label10_Click;
            // 
            // txtHoras
            // 
            txtHoras.Location = new Point(190, 303);
            txtHoras.Name = "txtHoras";
            txtHoras.Size = new Size(150, 31);
            txtHoras.TabIndex = 22;
            // 
            // txtSalario
            // 
            txtSalario.Location = new Point(190, 134);
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(150, 31);
            txtSalario.TabIndex = 3;
            // 
            // cbBonificacion
            // 
            cbBonificacion.AutoSize = true;
            cbBonificacion.Location = new Point(60, 581);
            cbBonificacion.Name = "cbBonificacion";
            cbBonificacion.Size = new Size(133, 29);
            cbBonificacion.TabIndex = 24;
            cbBonificacion.Text = "Bonificacion";
            cbBonificacion.UseVisualStyleBackColor = true;
            cbBonificacion.CheckedChanged += cbBonificacion_CheckedChanged;
            // 
            // cbDeduccion
            // 
            cbDeduccion.AutoSize = true;
            cbDeduccion.Location = new Point(218, 581);
            cbDeduccion.Name = "cbDeduccion";
            cbDeduccion.Size = new Size(122, 29);
            cbDeduccion.TabIndex = 25;
            cbDeduccion.Text = "Deduccion";
            cbDeduccion.UseVisualStyleBackColor = true;
            cbDeduccion.CheckedChanged += cbDeduccion_CheckedChanged_1;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(545, 109);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(360, 225);
            dataGridView1.TabIndex = 26;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(717, 33);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(112, 34);
            btnBuscar.TabIndex = 27;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += button1_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(545, 35);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(150, 31);
            txtBuscar.TabIndex = 28;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 728);
            Controls.Add(txtBuscar);
            Controls.Add(btnBuscar);
            Controls.Add(dataGridView1);
            Controls.Add(cbDeduccion);
            Controls.Add(cbBonificacion);
            Controls.Add(label10);
            Controls.Add(txtHoras);
            Controls.Add(label9);
            Controls.Add(txtSalario);
            Controls.Add(txtSalarioNeto);
            Controls.Add(label7);
            Controls.Add(txtDeduccion);
            Controls.Add(label8);
            Controls.Add(txtBonificacion);
            Controls.Add(label6);
            Controls.Add(txtSalarioTotal);
            Controls.Add(label5);
            Controls.Add(btnCalcular);
            Controls.Add(btnAgregar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cmbTipo);
            Controls.Add(cmbDepartamento);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNombre);
            Controls.Add(txtId);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txtNombre;
        private Label label1;
        private Label label2;
        private ComboBox cmbDepartamento;
        private ComboBox cmbTipo;
        private Label label3;
        private Label label4;
        private Button btnAgregar;
        private Button btnCalcular;
        private Label label5;
        private TextBox txtSalarioTotal;
        private TextBox txtBonificacion;
        private Label label6;
        private TextBox txtSalarioNeto;
        private Label label7;
        private TextBox txtDeduccion;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtHoras;
        private TextBox txtSalario;
        private CheckBox cbBonificacion;
        private CheckBox cbDeduccion;
        private DataGridView dataGridView1;
        private Button btnBuscar;
        private TextBox txtBuscar;
    }
}
