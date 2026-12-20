using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using BugHunter.Models;

namespace BugHunter.Services
{
    /// <summary>
    /// Oyun sonuclarini UTF-8 BOM destekli CSV dosyasina aktarir.
    /// </summary>
    public class FileManager
    {
        /// <summary>
        /// SaveFileDialog acarak kullanicinin sectigi konuma CSV raporu kaydeder.
        /// </summary>
        public bool ExportResultsWithDialog(IWin32Window owner, string username, List<GameResultExportItem> results, out string message)
        {
            if (results == null || results.Count == 0)
            {
                message = "Dışa aktarılacak oyun sonucu henüz bulunmuyor. Önce birkaç soru çözün.";
                return false;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Oyun Sonuçlarını CSV Olarak Dışa Aktar";
                dialog.Filter = "CSV Dosyası (*.csv)|*.csv|Tüm Dosyalar (*.*)|*.*";
                dialog.DefaultExt = "csv";
                dialog.FileName = string.Format("BugHunter_{0}_{1:yyyyMMdd_HHmm}.csv", SanitizeFileName(username), DateTime.Now);

                if (dialog.ShowDialog(owner) != DialogResult.OK)
                {
                    message = string.Empty;
                    return false;
                }

                return ExportResultsToCsv(dialog.FileName, results, out message);
            }
        }

        /// <summary>
        /// Verilen dosya yoluna oyun sonuclarini CSV formatinda yazar.
        /// </summary>
        public bool ExportResultsToCsv(string filePath, List<GameResultExportItem> results, out string message)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    message = "Geçersiz dosya yolu.";
                    return false;
                }

                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var sb = new StringBuilder();
                sb.AppendLine("Seviye,Soru,Seçilen Cevap,Doğru Cevap,Sonuç,XP,Oyun Modu,Tarih");

                foreach (GameResultExportItem item in results)
                {
                    string[] fields =
                    {
                        "Level " + item.LevelId,
                        item.QuestionText,
                        item.SelectedAnswer,
                        item.CorrectAnswer,
                        item.IsCorrect ? "Doğru" : "Yanlış",
                        item.XP.ToString(),
                        item.GameMode,
                        item.AnswerDate.ToString("yyyy-MM-dd HH:mm:ss")
                    };

                    for (int i = 0; i < fields.Length; i++)
                    {
                        if (i > 0) sb.Append(",");
                        sb.Append(EscapeCsvField(fields[i]));
                    }
                    sb.AppendLine();
                }

                // UTF-8 BOM kullanarak Excel'de Turkce karakterlerin duzgun acilmasini sagla
                var utf8Bom = new UTF8Encoding(true);
                File.WriteAllText(filePath, sb.ToString(), utf8Bom);

                message = string.Format("Rapor başarıyla dışa aktarıldı!\nToplam kayıt: {0}\nDosya: {1}", results.Count, filePath);
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                message = "Seçilen konuma yazma izni bulunmuyor. Lütfen farklı bir klasör seçin.";
                return false;
            }
            catch (IOException ex)
            {
                message = "Dosya yazma hatası (dosya başka bir programda açık olabilir): " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                message = "CSV dışa aktarma sırasında beklenmeyen bir hata oluştu: " + ex.Message;
                return false;
            }
        }

        private static string EscapeCsvField(string value)
        {
            if (value == null) return "\"\"";
            string cleaned = value.Replace("\r", " ").Replace("\n", " ");
            bool mustQuote = cleaned.Contains(",") || cleaned.Contains("\"") || cleaned.Contains(";");
            if (mustQuote)
            {
                return "\"" + cleaned.Replace("\"", "\"\"") + "\"";
            }
            return cleaned;
        }

        private static string SanitizeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "oyuncu";
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }
            return name;
        }
    }
}
