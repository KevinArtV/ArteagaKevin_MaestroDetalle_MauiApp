using System;
using MaestroDetalle_MauiApp.Models;
using MaestroDetalle_MauiApp.Services;
using Microsoft.Maui.Controls;

namespace MaestroDetalle_MauiApp.Views
{
    [QueryProperty(nameof(AutobusId), "AutobusId")]
    [QueryProperty(nameof(ViajeToEdit), "ViajeToEdit")]
    public partial class AddEditViajePage : ContentPage
    {
        private int _autobusId;
        public int AutobusId
        {
            get => _autobusId;
            set => _autobusId = value;
        }

        private Viaje? _viajeToEdit;
        public Viaje? ViajeToEdit
        {
            get => _viajeToEdit;
            set
            {
                _viajeToEdit = value;
                LoadViajeDetails();
            }
        }

        public AddEditViajePage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (ViajeToEdit == null)
            {
                HeaderTitleLabel.Text = "Programar Nuevo Viaje";
                Title = "Programar Viaje";
            }
            else
            {
                HeaderTitleLabel.Text = "Editar Viaje";
                Title = "Modificar Viaje";
            }
        }

        private void LoadViajeDetails()
        {
            if (ViajeToEdit != null)
            {
                OrigenEntry.Text = ViajeToEdit.Origen;
                DestinoEntry.Text = ViajeToEdit.Destino;
                FechaPicker.Date = ViajeToEdit.FechaHora.Date;
                HoraPicker.Time = ViajeToEdit.FechaHora.TimeOfDay;
                TarifaEntry.Text = ViajeToEdit.Tarifa.ToString();
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(OrigenEntry.Text) ||
                string.IsNullOrWhiteSpace(DestinoEntry.Text) ||
                string.IsNullOrWhiteSpace(TarifaEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Por favor llene todos los campos", "OK");
                return;
            }

            if (!double.TryParse(TarifaEntry.Text, out double tarifa) || tarifa < 0)
            {
                await DisplayAlertAsync("Validación", "La tarifa debe ser un número válido mayor o igual a 0", "OK");
                return;
            }

            // Combine date and time
            DateTime fechaHora = (FechaPicker.Date ?? DateTime.Today) + (HoraPicker.Time ?? TimeSpan.Zero);

            try
            {
                if (ViajeToEdit == null)
                {
                    var nuevo = new Viaje
                    {
                        AutobusId = AutobusId,
                        Origen = OrigenEntry.Text.Trim(),
                        Destino = DestinoEntry.Text.Trim(),
                        FechaHora = fechaHora,
                        Tarifa = tarifa
                    };
                    DatabaseService.Instance.CreateViaje(nuevo);
                }
                else
                {
                    ViajeToEdit.Origen = OrigenEntry.Text.Trim();
                    ViajeToEdit.Destino = DestinoEntry.Text.Trim();
                    ViajeToEdit.FechaHora = fechaHora;
                    ViajeToEdit.Tarifa = tarifa;
                    DatabaseService.Instance.UpdateViaje(ViajeToEdit);
                }

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"No se pudo guardar el viaje: {ex.Message}", "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
