using achicaizaS5.Models;

namespace achicaizaS5.Views;

public partial class vPersona : ContentPage
{
    private Persona personaEnEdicion = null;

    public vPersona()
    {
        InitializeComponent();
    }

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";

        App._personRepo.AddPerson(txtName.Text);

        lblStatus.Text = App._personRepo.Status;

        listaPersonas.ItemsSource = App._personRepo.GetAllPersons();

        txtName.Text = "";
    }


    private void btnListar_Clicked(object sender, EventArgs e)
    {
        listaPersonas.ItemsSource =
            App._personRepo.GetAllPersons();
    }

    private void btnEditar_Clicked(object sender, EventArgs e)
    {
        var boton = sender as Button;

        var persona = boton.CommandParameter as Persona;

        personaEnEdicion = persona;

        txtEditName.Text = persona.Name;

        lblPersonId.Text = persona.Id.ToString();
    }

    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            var boton = sender as Button;

            var persona = boton.CommandParameter as Persona;

            App._personRepo.DeletePerson(persona.Id);

            listaPersonas.ItemsSource =
                App._personRepo.GetAllPersons();

            await DisplayAlert(
                "Eliminar",
                "Persona eliminada correctamente",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                ex.Message,
                "OK");
        }
    }

    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            int id = int.Parse(lblPersonId.Text);

            App._personRepo.UpdatePerson(
                id,
                txtEditName.Text);

            listaPersonas.ItemsSource =
                App._personRepo.GetAllPersons();

            txtEditName.Text = "";

            lblPersonId.Text = "";

            await DisplayAlert(
                "Actualizar",
                "Persona actualizada correctamente",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                ex.Message,
                "OK");
        }
    }
}