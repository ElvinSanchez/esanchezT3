namespace esanchezT3.Views;

public partial class vDos : ContentPage
{
    private string Identificacion { get; set; }
    private string Nombre { get; set; }
    private string Apellido { get; set; }
    private DateTime Fecha { get; set; }
    private string Correo { get; set; }
    private decimal Salario { get; set; }
    private decimal AporteIESS { get; set; }
    public vDos(string id, string nombres, string apellidos, DateTime fecha, string correo, decimal salario, decimal aporteIESS)
	{
		InitializeComponent();
        Identificacion = id;
        Nombre = nombres;
        Apellido = apellidos;
        Fecha = fecha;
        Correo = correo;
        Salario = salario;
        AporteIESS = aporteIESS;       

        //se van a mostrar los datos
        lblIdentificacion.Text = $"Identificación: {Identificacion}";
        lblNombre.Text = $"Nombres: {Nombre}";
        lblApellido.Text = $"Apellidos: {Apellido}";
        lblFecha.Text = $"Fecha: {Fecha.ToShortDateString()}";
        lblCorreo.Text = $"Correo: {Correo}";
        lblSalario.Text = $"Salario: {Salario:C}";
        lblAporteIESS.Text = $"Aporte IESS: {AporteIESS:C}";
    }

    private void btnExportar_Clicked(object sender, EventArgs e)
    {
        try
        {
            // Crear el contenido a exportar
            var contenido = $"Identificación: {Identificacion}\n" +
                            $"Nombres: {Nombre}\n" +
                            $"Apellidos: {Apellido}\n" +
                            $"Fecha: {Fecha.ToShortDateString()}\n" +
                            $"Correo: {Correo}\n" +
                            $"Salario: {Salario:C}\n" +
                            $"Aporte IESS: {AporteIESS:C}\n";

            // Guardar en un archivo de texto
            var fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "taller.txt");
            File.WriteAllText(fileName, contenido);

            DisplayAlert("Éxito", $"Datos exportados a {fileName}", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
        }

    }
}