namespace MaestroDetalle_MauiApp.Models
{
    public class Autobus
    {
        public int Id { get; set; }
        public string Conductor { get; set; } = string.Empty;
        public string Ruta { get; set; } = string.Empty;
        public int Capacidad { get; set; }
        public string Marca { get; set; } = string.Empty;
    }
}
