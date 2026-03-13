using System.Diagnostics.Eventing.Reader;

namespace Sistema_de_empleados_y_calculo_de_nomina
{
    public partial class Form1 : Form
    {

        List<Empleado> listaEmpleados = new List<Empleado>();
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            txtBonificacion.Text = "0";
            txtDeduccion.Text = "0";
            txtHoras.Text = "0";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre no puede estar vacío");
                return;
            }

            foreach (Empleado emp in listaEmpleados)
            {
                if (emp.Id == txtId.Text)
                {
                    MessageBox.Show("El ID ya existe, ingrese uno diferente");
                    return;
                }
            }

            int salario;
            int horas;

            if (!int.TryParse(txtSalario.Text, out salario) || salario < 0)
            {
                MessageBox.Show("El salario debe ser un número positivo");
                return;
            }

            if (!int.TryParse(txtHoras.Text, out horas) || horas < 0)
            {
                MessageBox.Show("Las horas deben ser un número positivo");
                return;
            }

            Empleado nuevoEmpleado = new Empleado();
            nuevoEmpleado.Id = txtId.Text;
            nuevoEmpleado.Nombre = txtNombre.Text;
            nuevoEmpleado.Salario = int.Parse(txtSalario.Text);
            nuevoEmpleado.Departamento = cmbDepartamento.Text;
            nuevoEmpleado.TipoEmpleado = cmbTipo.Text;
            nuevoEmpleado.horastrabajadas = int.Parse(txtHoras.Text);
            txtSalarioTotal.Text = txtSalario.Text;
            txtBonificacion.Text = "0";
            txtDeduccion.Text = "0";
            txtHoras.Text = "0";
            listaEmpleados.Add(nuevoEmpleado);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listaEmpleados;



        }


        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (cmbTipo.Text == "Permanente")
            {
                txtSalarioNeto.Text = (int.Parse(txtSalario.Text) + int.Parse(txtBonificacion.Text) - int.Parse(txtDeduccion.Text)).ToString();
            }
            else if (cmbTipo.Text == "Temporal")
            {
                txtSalarioNeto.Text = txtSalario.Text;
            }
            else if (cmbTipo.Text == "Por_hora")
            {
                txtSalarioNeto.Text = ((int.Parse(txtSalario.Text) / 160) * (int.Parse(txtHoras.Text))).ToString();
            }
        }



        private void cbDeduccion_CheckedChanged_1(object sender, EventArgs e)
        {

            if (cbDeduccion.Checked)
            {
                txtDeduccion.Text = "100";
            }
            else
            {
                txtDeduccion.Text = "0";
            }

        }

        private void cbBonificacion_CheckedChanged(object sender, EventArgs e)
        {
            if (cbBonificacion.Checked)
            {
                txtBonificacion.Text = "200";
            }
            else
            {
                txtBonificacion.Text = "0";
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string idBuscar = txtBuscar.Text;

            foreach (Empleado emp in listaEmpleados)
            {
                if (emp.Id == idBuscar)
                {
                    txtId.Text = emp.Id;
                    txtNombre.Text = emp.Nombre;
                    txtSalario.Text = emp.Salario.ToString();
                    cmbDepartamento.Text = emp.Departamento;
                    cmbTipo.Text = emp.TipoEmpleado;
                    txtHoras.Text = emp.horastrabajadas.ToString();

                    MessageBox.Show("Empleado encontrado");
                    return;
                }
            }

            MessageBox.Show("Empleado no encontrado");
        }
    }
    
}
