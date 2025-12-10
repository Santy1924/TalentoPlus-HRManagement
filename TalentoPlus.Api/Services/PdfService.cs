using System;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TalentoPlus.Api.Data.Entity;
using TalentoPlus.Api.Services.Interfaces;

namespace TalentoPlus.Api.Services
{
    public class PdfService : IPdfService
    {
        public Task<byte[]> GenerateEmployeeCvPdfAsync(Employee employee)
        {
            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .Text($"Hoja de Vida - {employee.FirstName} {employee.LastName}")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(10);

                            // Personal Information
                            column.Item().Text("INFORMACIÓN PERSONAL").SemiBold().FontSize(14);
                            column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                            
                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Text($"Nombre: {employee.FirstName} {employee.LastName}");
                            });
                            column.Item().Text($"Documento: {employee.Document}");
                            column.Item().Text($"Email: {employee.Email}");
                            column.Item().Text($"Teléfono: {employee.Phone}");
                            column.Item().Text($"Fecha de Nacimiento: {employee.BirthDate:dd/MM/yyyy}");

                            column.Item().PaddingTop(15);

                            // Employment Information
                            column.Item().Text("INFORMACIÓN LABORAL").SemiBold().FontSize(14);
                            column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                            
                            column.Item().Text($"Cargo: {employee.Position}");
                            column.Item().Text($"Departamento: {employee.Department?.Name ?? "N/A"}");
                            column.Item().Text($"Fecha de Inicio: {employee.StartDate:dd/MM/yyyy}");
                            column.Item().Text($"Salario: ${employee.Salary:N2}");
                            column.Item().Text($"Nivel de Educación: {employee.EducationLevel}");
                            column.Item().Text($"Estado: {employee.Status}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Generado el: ");
                            x.Span($"{DateTime.Now:dd/MM/yyyy HH:mm}").SemiBold();
                        });
                });
            }).GeneratePdf();

            return Task.FromResult(pdfBytes);
        }
    }
}
