using System;
using System.Data;
using System.Data.SqlClient;

namespace Sistemas_de_Prestamos.DAL
{
    public class PagosDAL
    {
        // Registrar pago en la tabla Pagos
        public void RegistrarPago(int prestamoId, decimal montoPagado, DateTime fechaPago)
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Pagos (PrestamoID, MontoPagado, FechaPago) VALUES (@PrestamoID, @MontoPagado, @FechaPago)", cn);

                cmd.Parameters.AddWithValue("@PrestamoID", prestamoId);
                cmd.Parameters.AddWithValue("@MontoPagado", montoPagado);
                cmd.Parameters.AddWithValue("@FechaPago", fechaPago);

                cmd.ExecuteNonQuery();
            }
        }

        // Editar pago existente
        public void EditarPago(int pagoId, int prestamoId, decimal montoPagado, DateTime fechaPago)
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Pagos SET PrestamoID=@PrestamoID, MontoPagado=@MontoPagado, FechaPago=@FechaPago WHERE PagoID=@PagoID", cn);

                cmd.Parameters.AddWithValue("@PagoID", pagoId);
                cmd.Parameters.AddWithValue("@PrestamoID", prestamoId);
                cmd.Parameters.AddWithValue("@MontoPagado", montoPagado);
                cmd.Parameters.AddWithValue("@FechaPago", fechaPago);

                cmd.ExecuteNonQuery();
            }
        }

        // Consultar todos los pagos con información del préstamo
        public DataTable ConsultarPagos()
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT p.PagoID, p.PrestamoID, pr.ClienteID, pr.FechaPrestamo, p.FechaPago, p.MontoPagado, pr.Estado " +
                    "FROM Pagos p INNER JOIN Prestamos pr ON p.PrestamoID = pr.PrestamoID", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        // Consultar pago por ID
        public DataRow ObtenerPago(int pagoId)
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Pagos WHERE PagoID=@PagoID", cn);
                da.SelectCommand.Parameters.AddWithValue("@PagoID", pagoId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        // Eliminar pago
        public void EliminarPago(int pagoId)
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Pagos WHERE PagoID=@PagoID", cn);
                cmd.Parameters.AddWithValue("@PagoID", pagoId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
