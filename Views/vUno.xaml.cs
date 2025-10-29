namespace esanchezT3.Views;

public partial class vUno : ContentPage
{
	public vUno()
	{
		InitializeComponent();
	}

    private void btnGuardar_Clicked(object sender, EventArgs e)
    {
		try
		{
            //si no elige el tipo de identificación, no pasa
            if (pkIdentificacion.SelectedIndex < 0)
            {
                DisplayAlert("Error", "Seleccione un tipo de identificación.", "OK");
                return;
            }

            //datos que se van a ingresar
            string tipo = pkIdentificacion.SelectedIndex.ToString();
            string id = txtId.Text;
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string correo = txtCorreo.Text;
            decimal salario = Convert.ToDecimal(txtSalario.Text);
            decimal aporteIESS = salario * 0.0945m; //calcula el aporte al iess

            //si no ingresa numeros de identificación, no pasa
            if (string.IsNullOrEmpty(id))
            {
                DisplayAlert("Error", "Ingrese el número de identificación", "OK");
                return;
            }

            //si no ingresa los nombres, no pasa
            if (string.IsNullOrEmpty(nombre))
            {
                DisplayAlert("Error", "Ingrese sus nombres", "OK");
                return;
            }

            //si no ingresa los apellidos, no pasa
            if (string.IsNullOrEmpty(apellido))
            {
                DisplayAlert("Error", "Ingrese sus apellidos", "OK");
                return;
            }

            //si no ingresa correo valido, no pasa
            if (string.IsNullOrEmpty(correo) || !correo.Contains("@"))
            {
                DisplayAlert("Error", "Ingrese un correo válido.", "OK");
                return;
            }

            //valida salario y no debes ser cero o menor
            if (!decimal.TryParse(txtSalario.Text, out decimal salarios) || salario <= 0)
            {
                DisplayAlert("Error", "Ingrese un salario válido.", "OK");
                return;
            }

            Navigation.PushAsync(new vDos(txtId.Text, txtNombre.Text, txtApellido.Text,dtFecha.Date, txtCorreo.Text, salario, aporteIESS));
        }

        catch (Exception ex)
		{
            DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
        }
    }

    private void pkIdentificacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        //se valida si es cedula
        if (pkIdentificacion.SelectedIndex == 0)
        {
            txtId.Placeholder = "Ingrese CI (10 números)";
            txtId.MaxLength = 10;            
        }

        //se validad si es RUC
        else if (pkIdentificacion.SelectedIndex == 1)
        {
            txtId.Placeholder = "Ingrese RUC (13 números)";
            txtId.MaxLength = 13;
        }
        else
        {
            txtId.Placeholder = "Ingrese Pasaporte"; //si es pasaporte
        }

        txtId.Text = string.Empty; // limpia al cambiar tipo

    }

    private void txtId_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
            return;

        string nuevoTexto = e.NewTextValue;

        //dependiendo del tipo de identificación
        if (pkIdentificacion.SelectedItem != null)
        {
            string tipo = pkIdentificacion.SelectedItem.ToString().ToUpper();

            if (tipo == "CEDULA" || tipo == "RUC")
            {
                //solo números
                nuevoTexto = new string(nuevoTexto.Where(char.IsDigit).ToArray());
            }
            else if (tipo == "PASAPORTE")
            {
                //permitir números y letras
                nuevoTexto = new string(nuevoTexto.Where(c => char.IsLetterOrDigit(c)).ToArray());
            }
        }

        // Actualizar solo si se modificó el texto
        if (nuevoTexto != e.NewTextValue)
            txtId.Text = nuevoTexto;
    }
}