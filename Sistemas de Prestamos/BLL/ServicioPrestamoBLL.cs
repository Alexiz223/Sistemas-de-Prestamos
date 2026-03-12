using System;
using System.Data;
using Sistemas_de_Prestamos.DAL;

namespace Sistemas_de_Prestamos.BLL
{
    public class PrestamoService
    {
        private PrestamosDAL prestamosDAL = new PrestamosDAL();
        private FondoDAL fondoDAL = new FondoDAL();

        // 1. Determinar tasa según meses
        public decimal ObtenerTasa(int meses)
        {
            if (meses <= 12) return 0.1325m;
            if (meses <= 24) return 0.15m;
            return 0.30m;
        }

        // 2. Validaciones
        public void ValidarSueldo(decimal sueldo, decimal monto)
        {
            if (monto > sueldo * 4)
                throw new Exception("No se puede prestar más de 4 veces el sueldo.");
        }

        public void ValidarGarantia(string garantia)
        {
            if (string.IsNullOrWhiteSpace(garantia))
                throw new Exception("El préstamo requiere una garantía.");
        }

        public void ValidarFondo(decimal monto)
        {
            decimal fondoDisponible = fondoDAL.ObtenerMontoDisponible();
            if (monto > fondoDisponible)
                throw new Exception("No hay fondos suficientes para este préstamo.");

            fondoDAL.ActualizarFondo(-monto); // Descontar del fondo
        }

        // 3. Calcular interés generado
        public decimal CalcularInteresGenerado(decimal monto, decimal tasa, int meses)
        {
            return monto * tasa * (meses / 12m);
        }

        // 4. Calcular cuota mensual (Sistema Francés)
        public decimal CalcularCuota(decimal monto, decimal tasa, int meses)
        {
            decimal tasaMensual = tasa / 12;
            decimal cuota = monto * (tasaMensual * (decimal)Math.Pow(1 + (double)tasaMensual, meses)) /
                            (decimal)(Math.Pow(1 + (double)tasaMensual, meses) - 1);
            return cuota;
        }

        // 5. Calcular monto total
        public decimal CalcularTotal(decimal monto, decimal interes)
        {
            return monto + interes;
        }

        // 6. Calcular mora (10%)
        public decimal CalcularMora(decimal cuota, bool pagoRealizado)
        {
            return pagoRealizado ? 0 : cuota * 0.10m;
        }

        // 7. Recalcular interés si hay abono parcial
        public decimal RecalcularInteres(decimal saldoRestante, int mesesRestantes)
        {
            decimal tasa = ObtenerTasa(mesesRestantes);
            return saldoRestante * tasa * (mesesRestantes / 12m);
        }

        // 8. Verificar si es moroso
        public string VerificarMoroso(int moras)
        {
            return moras >= 3 ? "Moroso" : "Activo";
        }

        // 9. Registrar préstamo
        public int CrearPrestamo(int clienteID, decimal monto, int meses, decimal sueldo, string garantia, DateTime fechaPrestamo, string estado)
        {
            ValidarSueldo(sueldo, monto);
            ValidarGarantia(garantia);
            ValidarFondo(monto);

            decimal tasa = ObtenerTasa(meses);
            decimal interesGenerado = CalcularInteresGenerado(monto, tasa, meses);
            decimal montoTotal = monto + interesGenerado;

            return prestamosDAL.RegistrarPrestamo(clienteID, monto, meses, tasa, interesGenerado, montoTotal);
        }

        // 10. Actualizar préstamo
        public void ActualizarPrestamo(int prestamoID, decimal monto, int meses, string estado)
        {
            decimal tasa = ObtenerTasa(meses);
            decimal interesGenerado = CalcularInteresGenerado(monto, tasa, meses);
            decimal montoTotal = monto + interesGenerado;

            prestamosDAL.EditarPrestamo(prestamoID, monto, meses, tasa, interesGenerado, montoTotal, estado);
        }

        // 11. Consultar todos los préstamos
        public DataTable ConsultarPrestamos()
        {
            return prestamosDAL.ConsultarPrestamos();
        }

        // 12. Consultar préstamo por ID
        public DataRow ObtenerPrestamo(int prestamoID)
        {
            return prestamosDAL.ObtenerPrestamo(prestamoID);
        }

        // 13. Eliminar préstamo
        public void EliminarPrestamo(int prestamoID)
        {
            prestamosDAL.EliminarPrestamo(prestamoID);
        }
    }

    // Clase para tabla de amortización
    public class AmortizacionMes
    {
        public int Mes { get; set; }
        public decimal Cuota { get; set; }
        public decimal Interes { get; set; }
        public decimal Amortizacion { get; set; }
        public decimal Saldo { get; set; }
    }
}