using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using System.Linq;

namespace Proyecto.Helpers
{
    public class PDFTranslator
    {
        private readonly HttpClient _httpClient;
        private const string MyMemoryUrl = "https://api.mymemory.translated.net/get";

        public PDFTranslator()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(10);
        }

        // Método para traducir texto usando MyMemory
        public async Task<string> TranslateTextAsync(string text, string sourceLang = "es", string targetLang = "en")
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            try
            {
                // MyMemory tiene límite de 500 caracteres por petición, dividimos si es necesario
                if (text.Length > 500)
                {
                    return await TranslateLongText(text, sourceLang, targetLang);
                }

                var url = $"{MyMemoryUrl}?q={Uri.EscapeDataString(text)}&langpair={sourceLang}|{targetLang}&de=user@example.com";

                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);

                string translatedText = result.responseData.translatedText;

                // A veces MyMemory devuelve el texto original si no puede traducir, verificamos
                if (translatedText == text)
                {
                    // Intentar una vez más
                    await Task.Delay(1000); // Esperar 1 segundo
                    translatedText = await RetryTranslation(text, sourceLang, targetLang);
                }

                return translatedText;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en TranslateTextAsync: {ex.Message}");
                return text; // Devolver original si falla
            }
        }

        private async Task<string> TranslateLongText(string text, string sourceLang, string targetLang)
        {
            // Dividir en oraciones
            var sentences = SplitIntoSentences(text);
            var translatedSentences = new List<string>();

            foreach (var sentence in sentences)
            {
                if (string.IsNullOrWhiteSpace(sentence))
                    continue;

                var translated = await TranslateTextAsync(sentence.Trim(), sourceLang, targetLang);
                translatedSentences.Add(translated);

                // Esperar para no saturar la API
                await Task.Delay(500);
            }

            return string.Join(" ", translatedSentences);
        }

        private async Task<string> RetryTranslation(string text, string sourceLang, string targetLang)
        {
            try
            {
                var url = $"{MyMemoryUrl}?q={Uri.EscapeDataString(text)}&langpair={sourceLang}|{targetLang}&de=user2@example.com";

                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);

                return result.responseData.translatedText;
            }
            catch
            {
                return text;
            }
        }

        private List<string> SplitIntoSentences(string text)
        {
            // Dividir por puntos, signos de exclamación e interrogación
            var sentences = new List<string>();
            var currentSentence = new StringBuilder();

            foreach (char c in text)
            {
                currentSentence.Append(c);

                if (c == '.' || c == '!' || c == '?')
                {
                    sentences.Add(currentSentence.ToString());
                    currentSentence.Clear();
                }
            }

            if (currentSentence.Length > 0)
                sentences.Add(currentSentence.ToString());

            return sentences;
        }

        // Extraer texto manteniendo párrafos
        public List<TextParagraph> ExtractTextWithParagraphs(string pdfPath)
        {
            var paragraphs = new List<TextParagraph>();

            try
            {
                using (var document = UglyToad.PdfPig.PdfDocument.Open(pdfPath))
                {
                    StringBuilder currentParagraph = new StringBuilder();
                    float? lastBottom = null;

                    var pages = document.GetPages().ToList();

                    for (int i = 0; i < pages.Count; i++)
                    {
                        var page = pages[i];
                        var words = page.GetWords().ToList();

                        if (!words.Any())
                            continue;

                        // Ordenar palabras por posición (de arriba a abajo, izquierda a derecha)
                        var sortedWords = words.OrderByDescending(w => w.BoundingBox.Bottom)
                                                .ThenBy(w => w.BoundingBox.Left)
                                                .ToList();

                        foreach (var word in sortedWords)
                        {
                            // Si hay un salto significativo en la coordenada Y, es un nuevo párrafo
                            if (lastBottom.HasValue && Math.Abs(lastBottom.Value - word.BoundingBox.Bottom) > 10)
                            {
                                if (currentParagraph.Length > 0)
                                {
                                    paragraphs.Add(new TextParagraph
                                    {
                                        Text = currentParagraph.ToString(),
                                        IsNewParagraph = true
                                    });
                                    currentParagraph.Clear();
                                }
                            }

                            currentParagraph.Append(word.Text).Append(" ");
                            lastBottom = (float)word.BoundingBox.Bottom;
                        }

                        // Al final de cada página, forzar un nuevo párrafo
                        if (currentParagraph.Length > 0)
                        {
                            paragraphs.Add(new TextParagraph
                            {
                                Text = currentParagraph.ToString(),
                                IsNewParagraph = true
                            });
                            currentParagraph.Clear();
                        }

                        lastBottom = null;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error extrayendo texto: {ex.Message}");
            }

            return paragraphs;
        }

        // Método principal para traducir PDF
        public async Task<string> TranslatePDFAsync(string pdfPath, string sourceLang = "es", string targetLang = "en")
        {
            try
            {
                var paragraphs = ExtractTextWithParagraphs(pdfPath);
                var translatedText = new StringBuilder();

                int totalParagraphs = paragraphs.Count;
                int processed = 0;

                foreach (var paragraph in paragraphs)
                {
                    if (string.IsNullOrWhiteSpace(paragraph.Text))
                    {
                        translatedText.AppendLine();
                        continue;
                    }

                    try
                    {
                        var translatedParagraph = await TranslateTextAsync(paragraph.Text, sourceLang, targetLang);
                        translatedText.AppendLine(translatedParagraph);

                        if (paragraph.IsNewParagraph)
                            translatedText.AppendLine(); // Espacio entre párrafos

                        processed++;
                        Console.WriteLine($"Progreso: {processed}/{totalParagraphs} párrafos traducidos");

                        // Esperar para no saturar la API
                        await Task.Delay(1000);
                    }
                    catch (Exception ex)
                    {
                        translatedText.AppendLine($"[Error al traducir: {ex.Message}]");
                        translatedText.AppendLine(paragraph.Text);
                        translatedText.AppendLine();
                    }
                }

                return translatedText.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error traduciendo PDF: {ex.Message}");
            }
        }

        // Crear PDF traducido
        public void CreateTranslatedPDF(string outputPath, string translatedText, string originalPdfPath = null)
        {
            try
            {
                using (var document = new Document())
                {
                    // Configurar tamaño del documento
                    if (!string.IsNullOrEmpty(originalPdfPath) && File.Exists(originalPdfPath))
                    {
                        try
                        {
                            using (var reader = new PdfReader(originalPdfPath))
                            {
                                var size = reader.GetPageSize(1);
                                document.SetPageSize(size);
                            }
                        }
                        catch { }
                    }

                    var writer = PdfWriter.GetInstance(document, new FileStream(outputPath, FileMode.Create));
                    document.Open();

                    // Configurar fuente
                    BaseFont baseFont;
                    try
                    {
                        var fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                        if (File.Exists(fontPath))
                        {
                            baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        }
                        else
                        {
                            baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                        }
                    }
                    catch
                    {
                        baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    }

                    var font = new Font(baseFont, 11, Font.NORMAL);

                    // Dividir el texto en líneas y agregar al documento
                    var lines = translatedText.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var line in lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            var paragraph = new Paragraph(line, font)
                            {
                                Alignment = Element.ALIGN_JUSTIFIED,
                                SpacingBefore = 5f,
                                SpacingAfter = 5f
                            };
                            document.Add(paragraph);
                        }
                        else
                        {
                            document.Add(new Paragraph(" "));
                        }
                    }

                    document.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creando PDF: {ex.Message}");
            }
        }
    }

    public class TextParagraph
    {
        public string Text { get; set; }
        public bool IsNewParagraph { get; set; }
    }
}