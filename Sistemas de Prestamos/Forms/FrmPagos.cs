using Sistemas_de_Prestamos.BLL;
using Sistemas_de_Prestamos.DAL;
using System;
using System.Data;
using System.Windows.Forms;

namespace Sistemas_de_Prestamos.Forms
{
    public partial class FrmPagos : Form
    {
        public FrmPagos()
        {
            InitializeComponent();
            // No conectes eventos manualmente aquí,
            // el Designer.cs ya lo hace automáticamente.
        }

        private void FormPagos_Load(object sender, EventArgs e)
        {
            
            // Al cargar el formulario, mostrar pagos en el DataGridView
            PagosDAL dal = new PagosDAL();
            dataGridView1.DataSource = dal.ConsultarPagos();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int prestamoID;
            decimal montoPago;

            if (!int.TryParse(textBox1.Text.Trim(), out prestamoID))
            {
                MessageBox.Show("PrestamoID no válido.");
                return;
            }

            if (!decimal.TryParse(textBox2.Text.Trim(), out montoPago))
            {
                MessageBox.Show("Monto de pago no válido.");
                return;
            }

            DateTime fechaPago = Fechapagodtp.Value;

            PagosService servicio = new PagosService();

            try
            {
                servicio.RegistrarPago(prestamoID, montoPago, fechaPago);
                MessageBox.Show("Pago registrado correctamente.");
                dataGridView1.DataSource = servicio.ObtenerPagos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar pago: " + ex.Message);
            }
        }
        private void LimpiarCampos()
        {
            textBox1.Clear(); // PrestamoID
            textBox2.Clear(); // Monto del pago
            Fechapagodtp.Value = DateTime.Now; // Fecha de pago
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Editar pago seleccionado
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PagoID"].Value);

                DateTime fechapago = Fechapagodtp.Value;

                decimal montoPago;
                if (!decimal.TryParse(textBox2.Text.Trim(), out montoPago))
                {
                    MessageBox.Show("El monto del pago no es válido.");
                    return;
                }

                PagosDAL dal = new PagosDAL();
                dal.EditarPago(
                    id,
                    Convert.ToInt32(textBox1.Text),   // PrestamoID
                    montoPago,                        // MontoPagado
                    fechapago                         // FechaPago
                );

                MessageBox.Show("Pago editado correctamente.");
                dataGridView1.DataSource = dal.ConsultarPagos();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Ir a Clientes
            Clientes frm = new Clientes();
            frm.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FrmPrestamos frm = new FrmPrestamos();
            frm.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            PagosDAL dal = new PagosDAL();
            dataGridView1.DataSource = dal.ConsultarPagos();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                // PrestamoID → textBox1
                textBox1.Text = dataGridView1.CurrentRow.Cells["PrestamoID"].Value.ToString();

                // MontoPagado → textBox2
                textBox2.Text = dataGridView1.CurrentRow.Cells["MontoPagado"].Value.ToString();

                // Si quieres duplicar la fecha en otro campo (ejemplo textBox4)
                Fechapagodtp.Text = dataGridView1.CurrentRow.Cells["FechaPago"].Value.ToString();
            }
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            PagosService servicio = new PagosService();
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PagoID"].Value);
                servicio.EliminarPago(id);

                MessageBox.Show("Pago eliminado correctamente.");
                dataGridView1.DataSource = servicio.ObtenerPagos();
                LimpiarCampos();
            }

        }
    }
}
