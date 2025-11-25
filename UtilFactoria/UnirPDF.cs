using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria
{
    public class UnirPDF
    {
        public static string UnirArchivosPDF(string rutaArchivoInicial, List<string> archivos, string nombreArchivoFinal)
        {
            try
            {
                string rutaArchivoFinal = Path.Combine(rutaArchivoInicial, nombreArchivoFinal);

                using (var fs = new FileStream(rutaArchivoFinal, FileMode.Create))
                {
                    using (var document = new Document())
                    {
                        using (var pdfCopy = new PdfCopy(document, fs))
                        {
                            document.Open();

                            foreach (var archivo in archivos)
                            {
                                string rutaCompleta = Path.Combine(rutaArchivoInicial, archivo);

                                using (var pdfReader = new PdfReader(rutaCompleta))
                                {
                                    for (int pagina = 1; pagina <= pdfReader.NumberOfPages; pagina++)
                                    {
                                        pdfCopy.AddPage(pdfCopy.GetImportedPage(pdfReader, pagina));
                                    }
                                }
                            }
                        }
                    }
                }

                return rutaArchivoFinal;
            }
            catch (Exception ex)
            {
                // Manejar la excepción
                Console.WriteLine($"Error en UnirArchivosPDF: {ex.Message}");
                throw; // Puedes relanzar la excepción si deseas propagarla
            }
        }
    }
}
