using QuestPDF.Fluent;

namespace Formula1
{

    public partial class MainPage : ContentPage
    {
        private readonly F1ApiService _api = new F1ApiService();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnGenerarInformeClicked(object sender, EventArgs e)
        {
            try
            {
                ResultadoLabel.Text = "Obteniendo datos de la API...";

                // 1. Obtener pilotos de la API
                var drivers = await _api.GetDrivers2025Async();

                ResultadoLabel.Text = "Generando PDF...";

                // 2. Crear el informe PDF
                var report = new DriversReport(drivers);
                var pdfBytes = report.GeneratePdf();

                // 3. Guardar el PDF en el almacenamiento local
                string filePath = Path.Combine(FileSystem.AppDataDirectory, "InformePilotos2025.pdf");
                File.WriteAllBytes(filePath, pdfBytes);

                // 4. Mostrar resultado
                ResultadoLabel.Text = $"Informe generado en:\n{filePath}";
                await DisplayAlert("Éxito", "El informe PDF ha sido generado correctamente.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }

}
