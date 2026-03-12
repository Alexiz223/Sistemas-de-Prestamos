using System;
using System.Data;
using System.Data.SqlClient;

namespace Sistemas_de_Prestamos.DAL
{
    public class PrestamosDAL
    {
        // Registrar un nuevo préstamo y devolver el ID
        public int RegistrarPrestamo(int clienteID, decimal monto, int plazoMeses, decimal tasaInteres, decimal interesGenerado, decimal montoTotal)
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Prestamos (ClienteID, Monto, PlazoMeses, TasaInteres, InteresGenerado, MontoTotal, Estado, FechaPrestamo, MorasAcumuladas) " +
                    "VALUES (@ClienteID, @Monto, @PlazoMeses, @TasaInteres, @InteresGenerado, @MontoTotal, 'Activo', GETDATE(), 0); " +
                    "SELECT SCOPE_IDENTITY();", cn);

                cmd.Parameters.AddWithValue("@ClienteID", clienteID);
                cmd.Parameters.AddWithValue("@Monto", monto);
                cmd.Parameters.AddWithValue("@PlazoMeses", plazoMeses);
                cmd.Parameters.AddWithValue("@TasaInteres", tasaInteres);
                cmd.Parameters.AddWithValue("@InteresGenerado", interesGenerado);
                cmd.Parameters.AddWithValue("@MontoTotal", montoTotal);

                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        // Editar préstamo existente
        public void EditarPrestamo(int prestamoID, decimal monto, int plazoMeses, decimal tasaInteres, decimal interesGenerado, decimal montoTotal, string estado)
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Prestamos SET Monto=@Monto, PlazoMeses=@PlazoMeses, TasaInteres=@TasaInteres, InteresGenerado=@InteresGenerado, MontoTotal=@MontoTotal, Estado=@Estado WHERE PrestamoID=@PrestamoID", cn);

                cmd.Parameters.AddWithValue("@PrestamoID", prestamoID);
                cmd.Parameters.AddWithValue("@Monto", monto);
                cmd.Parameters.AddWithValue("@PlazoMeses", plazoMeses);
                cmd.Parameters.AddWithValue("@TasaInteres", tasaInteres);
                cmd.Parameters.AddWithValue("@InteresGenerado", interesGenerado);
                cmd.Parameters.AddWithValue("@MontoTotal", montoTotal);
                cmd.Parameters.AddWithValue("@Estado", estado);

                cmd.ExecuteNonQuery();
            }
        }

        // Consultar préstamo por ID
        public DataRow ObtenerPrestamo(int prestamoID)
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Prestamos WHERE PrestamoID=@PrestamoID", cn);
                da.SelectCommand.Parameters.AddWithValue("@PrestamoID", prestamoID);

                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        // Consultar todos los préstamos
        public DataTable ConsultarPrestamos()
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Prestamos", cn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Eliminar préstamo
        public void EliminarPrestamo(int prestamoID)
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Prestamos WHERE PrestamoID=@PrestamoID", cn);
                cmd.Parameters.AddWithValue("@PrestamoID", prestamoID);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public class FondoDAL
    {
        // Obtener el monto disponible del fondo
        public decimal ObtenerMontoDisponible()
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("SELECT MontoDisponible FROM Fondo WHERE FondoID=1", cn);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        // Actualizar el fondo (positivo = aumentar, negativo = descontar)
        public void ActualizarFondo(decimal monto)
        {
            ConexionBD conexionBD = new ConexionBD();

            using (SqlConnection cn = conexionBD.Conectar())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Fondo SET MontoDisponible = MontoDisponible + @Monto WHERE FondoID=1", cn);
                cmd.Parameters.AddWithValue("@Monto", monto);
                cmd.ExecuteNonQuery();
            }
        }
    }
}