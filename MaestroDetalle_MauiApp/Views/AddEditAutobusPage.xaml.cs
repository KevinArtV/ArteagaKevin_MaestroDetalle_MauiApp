using System;
using MaestroDetalle_MauiApp.Models;
using MaestroDetalle_MauiApp.Services;
using Microsoft.Maui.Controls;

namespace MaestroDetalle_MauiApp.Views
{
    [QueryProperty(nameof(AutobusToEdit), "AutobusToEdit")]
    public partial class AddEditAutobusPage : ContentPage
    {
        private Autobus? _autobusToEdit;
        public Autobus? AutobusToEdit
        {
            get => _autobusToEdit;
            set
            {
                _autobusToEdit = value;
                LoadAutobusDetails();
            }
        }

        public AddEditAutobusPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (AutobusToEdit == null)
            {
                HeaderTitleLabel.Text = "Nuevo Autobús";
                Title = "Registrar Autobús";
            }
            else
            {
                HeaderTitleLabel.Text = "Editar Autobús";
                Title = "Modificar Autobús";
            }
        }

        private void LoadAutobusDetails()
        {
            if (AutobusToEdit != null)
            {
                ConductorEntry.Text = AutobusToEdit.Conductor;
                RutaEntry.Text = AutobusToEdit.Ruta;
                CapacidadEntry.Text = AutobusToEdit.Capacidad.ToString();
                MarcaEntry.Text = AutobusToEdit.Marca;
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ConductorEntry.Text) ||
                string.IsNullOrWhiteSpace(RutaEntry.Text) ||
                string.IsNullOrWhiteSpace(MarcaEntry.Text) ||
                string.IsNullOrWhiteSpace(CapacidadEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Por favor llene todos los campos", "OK");
                return;
            }

            if (!int.TryParse(CapacidadEntry.Text, out int capacidad) || capacidad <= 0)
            {
                await DisplayAlertAsync("Validación", "La capacidad debe ser un número entero mayor a 0", "OK");
                return;
            }

            try
            {
                if (AutobusToEdit == null)
                {
                    var nuevo = new Autobus
                    {
                        Conductor = ConductorEntry.Text.Trim(),
                        Ruta = RutaEntry.Text.Trim(),
                        Capacidad = capacidad,
                        Marca = MarcaEntry.Text.Trim()
                    };
                    DatabaseService.Instance.CreateAutobus(nuevo);
                }
                else
                {
                    AutobusToEdit.Conductor = ConductorEntry.Text.Trim();
                    AutobusToEdit.Ruta = RutaEntry.Text.Trim();
                    AutobusToEdit.Capacidad = capacidad;
                    AutobusToEdit.Marca = MarcaEntry.Text.Trim();
                    DatabaseService.Instance.UpdateAutobus(AutobusToEdit);
                }

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"No se pudo guardar: {ex.Message}", "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
