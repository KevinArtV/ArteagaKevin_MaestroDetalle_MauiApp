using MaestroDetalle_MauiApp.Views;

namespace MaestroDetalle_MauiApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register routes for pages that are navigated to dynamically
            Routing.RegisterRoute(nameof(AddEditAutobusPage), typeof(AddEditAutobusPage));
            Routing.RegisterRoute(nameof(DetalleAutobusPage), typeof(DetalleAutobusPage));
            Routing.RegisterRoute(nameof(AddEditViajePage), typeof(AddEditViajePage));
        }
    }
}
