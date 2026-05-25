using System;
using System.Collections.Generic;
using MaestroDetalle_MauiApp.Models;
using MaestroDetalle_MauiApp.Services;
using Microsoft.Maui.Controls;

namespace MaestroDetalle_MauiApp.Views
{
    [QueryProperty(nameof(SelectedAutobus), "SelectedAutobus")]
    public partial class DetalleAutobusPage : ContentPage
    {
        private Autobus? _selectedAutobus;
        public Autobus? SelectedAutobus
        {
            get => _selectedAutobus;
            set
            {
                _selectedAutobus = value;
                LoadAutobusDetails();
            }
        }

        public DetalleAutobusPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadViajesList();
        }

        private void LoadAutobusDetails()
        {
            if (SelectedAutobus != null)
            {
                ConductorLabel.Text = SelectedAutobus.Conductor;
                RutaLabel.Text = $"Ruta: {SelectedAutobus.Ruta}";
                CapacidadLabel.Text = $"Capacidad: {SelectedAutobus.Capacidad} as.";
                MarcaLabel.Text = $"Marca: {SelectedAutobus.Marca}";
            }
        }

        private async void LoadViajesList()
        {
            if (SelectedAutobus != null)
            {
                try
                {
                    var list = DatabaseService.Instance.GetViajesByAutobusId(SelectedAutobus.Id);
                    ViajesCollectionView.ItemsSource = list;
                }
                catch (Exception ex)
                {
                    await DisplayAlertAsync("Error", $"No se pudieron cargar los viajes: {ex.Message}", "OK");
                }
            }
        }

        private async void OnAddViajeClicked(object sender, EventArgs e)
        {
            if (SelectedAutobus == null) return;

            // Navigate to AddEditViajePage passing the AutobusId
            var navigationParameter = new Dictionary<string, object>
            {
                { "AutobusId", SelectedAutobus.Id }
            };
            await Shell.Current.GoToAsync(nameof(AddEditViajePage), navigationParameter);
        }

        private async void OnEditViajeClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var viaje = button?.CommandParameter as Viaje;
            if (viaje == null) return;

            // Navigate to AddEditViajePage passing the existing Viaje
            var navigationParameter = new Dictionary<string, object>
            {
                { "ViajeToEdit", viaje }
            };
            await Shell.Current.GoToAsync(nameof(AddEditViajePage), navigationParameter);
        }

        private async void OnDeleteViajeClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var viaje = button?.CommandParameter as Viaje;
            if (viaje == null) return;

            bool confirm = await DisplayAlertAsync("Confirmación", $"¿Está seguro que desea cancelar el viaje a {viaje.Destino}?", "Sí", "No");
            if (confirm)
            {
                try
                {
                    DatabaseService.Instance.DeleteViaje(viaje.Id);
                    LoadViajesList(); // Refresh
                }
                catch (Exception ex)
                {
                    await DisplayAlertAsync("Error", $"No se pudo eliminar el viaje: {ex.Message}", "OK");
                }
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
