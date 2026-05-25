using System;

namespace MaestroDetalle_MauiApp.Models
{
    public class Viaje
    {
        public int Id { get; set; }
        public int AutobusId { get; set; }
        public string Origen { get; set; } = string.Empty;
        public string Destino { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; } = DateTime.Now;
        public double Tarifa { get; set; }

        // Auxiliary read-only property for easy bindings in UI
        public string Trayecto => $"{Origen} ➔ {Destino}";
        public string InfoTarifa => $"${Tarifa:F2}";
        public string InfoFechaHora => FechaHora.ToString("dd/MM/yyyy hh:mm tt");
    }
}
