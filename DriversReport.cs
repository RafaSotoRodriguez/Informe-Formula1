using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;

namespace Formula1
{

    public class DriversReport : IDocument
    {
        public List<Driver> Drivers { get; }

        public DriversReport(List<Driver> drivers)
        {
            Drivers = drivers;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(40);

                // PORTADA / TÍTULO
                page.Header().Text("Informe de Pilotos F1 – Temporada 2025")
                    .FontSize(22)
                    .Bold()
                    .AlignCenter();

                // TABLA PRINCIPAL
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(); // Nombre
                        cols.RelativeColumn(); // Número
                        cols.RelativeColumn(); // Nacionalidad
                        cols.RelativeColumn(); // Abreviatura
                    });

                    // CABECERA DE LA TABLA
                    table.Header(header =>
                    {
                        header.Cell().Text("Nombre").Bold();
                        header.Cell().Text("Número").Bold();
                        header.Cell().Text("Nacionalidad").Bold();
                        header.Cell().Text("Abreviatura").Bold();
                    });

                    // FILAS
                    foreach (var d in Drivers)
                    {
                        table.Cell().Text(d.Nombre);
                        table.Cell().Text(d.Numero);
                        table.Cell().Text(d.Nacionalidad);
                        table.Cell().Text(d.Abreviatura);
                    }
                });

                // PIE DE PÁGINA
                page.Footer()
                    .AlignCenter()
                    .Text($"Generado el {DateTime.Now:dd/MM/yyyy}");
            });
        }
    }

}
