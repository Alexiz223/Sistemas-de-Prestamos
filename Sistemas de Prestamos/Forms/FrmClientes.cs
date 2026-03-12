using System;
using System.Data;
using System.Windows.Forms;
using Sistemas_de_Prestamos.BLL; // Importa tu capa DAL

namespace Sistemas_de_Prestamos.Forms
{
    public partial class Clientes : Form
    {
        private ClientesService clientesService = new ClientesService();
        public Clientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clientesService.ObtenerClientes();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Registrar cliente en la BD
                clientesService.RegistrarCliente(
                    textBox1.Text,       // Cedula
                    textBox2.Text,       // Nombre
                    textBox3.Text,       // Apellido
                    correotxt.Text,      // Correo
                    Telefonotxt.Text,       // Telefono
                    textBox5.Text,       // Dirección
                    Convert.ToDecimal(sueldotxt.Text), // Sueldo
                    garantiatxt.Text     // Garantía
                );

                // Refrescar el DataGridView
                dataGridView1.DataSource = clientesService.ObtenerClientes();

                MessageBox.Show("Cliente registrado correctamente.");
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ClienteID"].Value);

                try
                {
                    clientesService.EditarCliente(
                        id,
                        textBox2.Text,       // Nombre
                        textBox3.Text,       // Apellido
                        correotxt.Text,      // Correo
                        Telefonotxt.Text,       // Telefono
                        textBox5.Text,       // Dirección
                        Convert.ToDecimal(sueldotxt.Text), // Sueldo
                        garantiatxt.Text     // Garantía
                    );

                    dataGridView1.DataSource = clientesService.ObtenerClientes();
                    MessageBox.Show("Cliente editado correctamente.");
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            textBox1.Clear();   // Cedula
            textBox2.Clear();   // Nombre
            textBox3.Clear();   // Apellido
            correotxt.Clear();  // Correo
            Telefonotxt.Clear();   // Telefono
            textBox5.Clear();   // Dirección
            sueldotxt.Clear();  // Sueldo
            garantiatxt.Clear();// Garantía
        }

        // 🔹 Métodos de navegación (botones arriba)
        private void button4_Click(object sender, EventArgs e)
        {
           
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FrmPrestamos frm = new FrmPrestamos();
            frm.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            FrmPagos frm = new FrmPagos();
            frm.Show();
            this.Hide();
        }

        // 🔹 Evento para cargar datos al seleccionar fila
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                textBox1.Text = dataGridView1.CurrentRow.Cells["Cedula"].Value.ToString();
                textBox2.Text = dataGridView1.CurrentRow.Cells["Nombre"].Value.ToString();
                textBox3.Text = dataGridView1.CurrentRow.Cells["Apellido"].Value.ToString();
                correotxt.Text = dataGridView1.CurrentRow.Cells["Correo"].Value.ToString();
                Telefonotxt.Text = dataGridView1.CurrentRow.Cells["Telefono"].Value.ToString();
                textBox5.Text = dataGridView1.CurrentRow.Cells["Direccion"].Value.ToString();
                sueldotxt.Text = dataGridView1.CurrentRow.Cells["Sueldo"].Value.ToString();
                garantiatxt.Text = dataGridView1.CurrentRow.Cells["Garantia"].Value.ToString();
            }

        }

        private void Eliminarbtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ClienteID"].Value);

                try
                {
                    clientesService.EliminarCliente(id);
                    dataGridView1.DataSource = clientesService.ObtenerClientes();
                    MessageBox.Show("Cliente eliminado correctamente.");
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void garantiatxt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
