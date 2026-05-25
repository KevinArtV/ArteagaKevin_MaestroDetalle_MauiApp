using System;
using System.Collections.Generic;
using System.Linq;
using MaestroDetalle_MauiApp.Models;
using MaestroDetalle_MauiApp.Services;
using MaestroDetalle_MauiApp.Views;
using Microsoft.Maui.Controls;

namespace MaestroDetalle_MauiApp
{
    public partial class MainPage : ContentPage
    {
        private List<Autobus> allBuses = new List<Autobus>();

        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadAutobuses();
        }

        private async void LoadAutobuses()
        {
            try
            {
                allBuses = DatabaseService.Instance.GetAutobuses();
                FilterBuses();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"No se pudieron cargar los datos: {ex.Message}", "OK");
            }
        }

        private void FilterBuses()
        {
            string query = BusSearchBar.Text?.Trim().ToLower() ?? "";
            if (string.IsNullOrWhiteSpace(query))
            {
                BusesCollectionView.ItemsSource = allBuses;
            }
            else
            {
                var filtered = allBuses.Where(b =>
                    b.Conductor.ToLower().Contains(query) ||
                    b.Ruta.ToLower().Contains(query) ||
                    b.Marca.ToLower().Contains(query)
                ).ToList();

                BusesCollectionView.ItemsSource = filtered;
            }
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            FilterBuses();
        }

        private async void OnAddAutobusClicked(object sender, EventArgs e)
        {
            // Navigate to AddEditAutobusPage (with no parameters, indicating new entry)
            await Shell.Current.GoToAsync(nameof(AddEditAutobusPage));
        }

        private async void OnEditAutobusClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var autobus = button?.CommandParameter as Autobus;
            if (autobus == null) return;

            // Navigate to AddEditAutobusPage passing the AutobusToEdit parameter
            var navigationParameter = new Dictionary<string, object>
            {
                { "AutobusToEdit", autobus }
            };
            await Shell.Current.GoToAsync(nameof(AddEditAutobusPage), navigationParameter);
        }

        private async void OnDeleteAutobusClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var autobus = button?.CommandParameter as Autobus;
            if (autobus == null) return;

            bool confirm = await DisplayAlertAsync("Confirmación", 
                $"¿Está seguro que desea eliminar a {autobus.Conductor} y todos sus viajes asociados?", "Sí", "No");
            
            if (confirm)
            {
                try
                {
                    DatabaseService.Instance.DeleteAutobus(autobus.Id);
                    LoadAutobuses(); // Reload list
                }
                catch (Exception ex)
                {
                    await DisplayAlertAsync("Error", $"No se pudo eliminar: {ex.Message}", "OK");
                }
            }
        }

        private async void OnAutobusTapped(object sender, TappedEventArgs e)
        {
            var autobus = e.Parameter as Autobus;
            if (autobus == null) return;

            // Navigate to DetalleAutobusPage passing the SelectedAutobus parameter
            var navigationParameter = new Dictionary<string, object>
            {
                { "SelectedAutobus", autobus }
            };
            await Shell.Current.GoToAsync(nameof(DetalleAutobusPage), navigationParameter);
        }
    }
}
