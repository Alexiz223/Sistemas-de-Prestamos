using System;
using System.Data;
using Sistemas_de_Prestamos.DAL;

namespace Sistemas_de_Prestamos.BLL
{
    public class PagosService
    {
        private PagosDAL pagosDAL = new PagosDAL();
        private PrestamosDAL prestamosDAL = new PrestamosDAL();
        private PrestamoService prestamoService = new PrestamoService();
        private FondoDAL fondoDAL = new FondoDAL();

        // Registrar pago
        public void RegistrarPago(int prestamoID, decimal montoPagado, DateTime fechaPago)
        {
            if (montoPagado <= 0)
                throw new Exception("El monto del pago debe ser mayor que 0.");

            // Insertar pago en tabla Pagos
            pagosDAL.RegistrarPago(prestamoID, montoPagado, fechaPago);

            // Obtener préstamo
            DataRow prestamo = prestamosDAL.ObtenerPrestamo(prestamoID);
            if (prestamo == null) throw new Exception("Préstamo no encontrado.");

            decimal saldoAnterior = Convert.ToDecimal(prestamo["MontoTotal"]);
            int mesesRestantes = Convert.ToInt32(prestamo["PlazoMeses"]);
            int moras = Convert.ToInt32(prestamo["MorasAcumuladas"]);

            decimal cuota = saldoAnterior / mesesRestantes;
            bool pagoRealizado = montoPagado >= cuota;

            // Calcular mora
            decimal mora = prestamoService.CalcularMora(cuota, pagoRealizado);
            if (mora > 0) moras++;

            // Nuevo saldo
            decimal nuevoSaldo = CalcularNuevoSaldo(saldoAnterior, montoPagado + mora);

            // Recalcular interés
            decimal nuevoInteres = prestamoService.RecalcularInteres(nuevoSaldo, mesesRestantes);

            // Estado del préstamo
            string estado = prestamoService.VerificarMoroso(moras);

            // Actualizar préstamo en BD
            prestamosDAL.EditarPrestamo(prestamoID, nuevoSaldo, mesesRestantes, prestamoService.ObtenerTasa(mesesRestantes), nuevoInteres, nuevoSaldo + nuevoInteres, estado);

            // Actualizar fondo
            fondoDAL.ActualizarFondo(montoPagado);
        }

        // Calcular mora (10%)
        public decimal CalcularMora(decimal cuota)
        {
            return cuota * 0.10m;
        }

        // Aumentar moras acumuladas
        public int AumentarMora(int morasActuales)
        {
            return morasActuales + 1;
        }

        // Verificar si el cliente es moroso
        public string VerificarMoroso(int moras)
        {
            return moras >= 3 ? "Moroso" : "Activo";
        }

        // Recalcular saldo después de un pago
        public decimal CalcularNuevoSaldo(decimal saldoAnterior, decimal montoPagado)
        {
            decimal nuevoSaldo = saldoAnterior - montoPagado;
            return nuevoSaldo < 0 ? 0 : nuevoSaldo;
        }

        // Obtener pagos para mostrar
        public DataTable ObtenerPagos()
        {
            return pagosDAL.ConsultarPagos();
        }

        // Obtener pago específico
        public DataRow ObtenerPago(int pagoId)
        {
            return pagosDAL.ObtenerPago(pagoId);
        }

        // Editar pago
        public void EditarPago(int pagoId, int prestamoId, decimal montoPagado, DateTime fechaPago)
        {
            pagosDAL.EditarPago(pagoId, prestamoId, montoPagado, fechaPago);
        }

        // Eliminar pago
        public void EliminarPago(int pagoId)
        {
            pagosDAL.EliminarPago(pagoId);
        }
    }
}
