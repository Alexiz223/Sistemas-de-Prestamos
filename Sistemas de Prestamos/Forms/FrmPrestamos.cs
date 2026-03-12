using Sistemas_de_Prestamos.BLL;
using Sistemas_de_Prestamos.DAL;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Sistemas_de_Prestamos.Forms
{
    public partial class FrmPrestamos : Form
    {
        public FrmPrestamos()
        {
            InitializeComponent();
        }

        private void FrmPrestamos_Load(object sender, EventArgs e)
        {
            PrestamosDAL dal = new PrestamosDAL();
            PrestamoService servicio = new PrestamoService();
            dataGridView1.DataSource = dal.ConsultarPrestamos();
        }

        private void CalcularPrestamo()
        {
            PrestamoService servicio = new PrestamoService();
            decimal monto;
            int meses;

            if (decimal.TryParse(textBox2.Text, out monto) &&
                int.TryParse(numericUpDown1.Value.ToString(), out meses))
            {
                decimal tasa = servicio.ObtenerTasa(meses);
                decimal interes = servicio.CalcularInteresGenerado(monto, tasa, meses);
                decimal total = servicio.CalcularTotal(monto, interes);
                decimal cuota = servicio.CalcularCuota(monto, tasa, meses);

                interestxt.Text = interes.ToString("0.00");
                totaltxt.Text = total.ToString("0.00");
                cuotamtxt.Text = cuota.ToString("0.00");
            }


        }

        // Registrar
        private void button1_Click(object sender, EventArgs e)
        {
            int clienteId;
            decimal monto;
            decimal sueldo;
            string garantia;

            PrestamoService servicio = new PrestamoService();
            PrestamosDAL dal = new PrestamosDAL();

            if (!int.TryParse(textBox1.Text.Trim(), out clienteId))
            {
                MessageBox.Show("ClienteID inválido.");
                return;
            }

            if (!decimal.TryParse(textBox2.Text.Trim(), out monto))
            {
                MessageBox.Show("Monto inválido.");
                return;
            }

            if (!decimal.TryParse(sueldotxt.Text.Trim(), out sueldo))
            {
                MessageBox.Show("Sueldo inválido.");
                return;
            }

            garantia = garantiatxt.Text.Trim();
            int meses = (int)numericUpDown1.Value;
            string estado = textBox5.Text.Trim();

            try
            {
                int nuevoID = servicio.CrearPrestamo(
                    clienteId,
                    monto,
                    meses,
                    sueldo,
                    garantia,
                    dateTimePicker1.Value,
                    estado
                );

                MessageBox.Show("Préstamo registrado correctamente. ID: " + nuevoID);
                dataGridView1.DataSource = dal.ConsultarPrestamos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar préstamo: " + ex.Message);
            }

        }

        // Editar
        private void button2_Click(object sender, EventArgs e)
        {
            PrestamosDAL dal = new PrestamosDAL();
            PrestamoService servicio = new PrestamoService();

            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PrestamoID"].Value);

                int clienteId;
                decimal monto;

                if (!int.TryParse(textBox1.Text.Trim(), out clienteId))
                {
                    MessageBox.Show("ClienteID inválido.");
                    return;
                }

                if (!decimal.TryParse(textBox2.Text.Trim(), out monto))
                {
                    MessageBox.Show("Monto inválido.");
                    return;
                }

                int meses = (int)numericUpDown1.Value;
                decimal tasa = servicio.ObtenerTasa(meses);
                decimal interes = servicio.CalcularInteresGenerado(monto, tasa, meses);
                decimal montoTotal = servicio.CalcularTotal(monto, interes);
                string estado = textBox5.Text.Trim();

                dal.EditarPrestamo(id, monto, meses, tasa, interes, montoTotal, estado);

                MessageBox.Show("Préstamo editado correctamente.");
                dataGridView1.DataSource = dal.ConsultarPrestamos();
                LimpiarCampos();
            }

        }

        // Limpiar
        private void button3_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // Clientes
        private void button4_Click(object sender, EventArgs e)
        {
            Clientes frm = new Clientes();
            frm.Show();
            this.Hide();
        }

        // Refrescar préstamos
        private void button5_Click(object sender, EventArgs e)
        {
            PrestamosDAL dal = new PrestamosDAL();
            dataGridView1.DataSource = dal.ConsultarPrestamos();
        }

        // Pagos
        private void button6_Click(object sender, EventArgs e)
        {
            FrmPagos frm = new FrmPagos();
            frm.Show();
            this.Hide();
        }

        // Eliminar
        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            PrestamosDAL dal = new PrestamosDAL();
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PrestamoID"].Value);

                dal.EliminarPrestamo(id);

                MessageBox.Show("Préstamo eliminado correctamente.");

                dataGridView1.DataSource = dal.ConsultarPrestamos();

                LimpiarCampos();
            }
        }

        private void LimpiarCampos()
        {
            textBox1.Clear(); // ClienteID
            textBox2.Clear(); // Monto
            sueldotxt.Clear(); // Sueldo
            garantiatxt.Clear(); // Garantía
            textBox5.Clear(); // Estado
            interestxt.Clear();
            totaltxt.Clear();
            cuotamtxt.Clear();
            moratxt.Clear();
            dateTimePicker1.Value = DateTime.Now;
            textBox1.Focus();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
                if (dataGridView1.CurrentRow != null)
                {
                    textBox1.Text = dataGridView1.CurrentRow.Cells["ClienteID"].Value.ToString();
                    textBox2.Text = dataGridView1.CurrentRow.Cells["Monto"].Value.ToString();
                    numericUpDown1.Value = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PlazoMeses"].Value);
                    textBox5.Text = dataGridView1.CurrentRow.Cells["Estado"].Value.ToString();
                    moratxt.Text = dataGridView1.CurrentRow.Cells["MorasAcumuladas"].Value.ToString();

                    CalcularPrestamo();
                }
                }
            

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            CalcularPrestamo();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            CalcularPrestamo();
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            PrestamosDAL dal = new PrestamosDAL();
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PrestamoID"].Value);
                dal.EliminarPrestamo(id);

                MessageBox.Show("Préstamo eliminado correctamente.");
                dataGridView1.DataSource = dal.ConsultarPrestamos();
                LimpiarCampos();
            }

        }
    }
}
