using BusinessObject.Models;
using BusinessObject.Models.Enum;
using iText.Html2pdf;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.Identity.Client;
using System.Diagnostics;
using System.Net;

namespace FoodForum_Web.Utils
{
    public class RecipePdfExporter
    {
        public byte[]? GenerateRecipePdf(Recipe recipe, string rootPath, string? normalFontPath = null, string? boldFontPath = null)
        {
            PdfFont? font = null;
            PdfFont? boldFont = null;
            try
            {
                if (!string.IsNullOrEmpty(normalFontPath) && !string.IsNullOrEmpty(boldFontPath))
                {
                    if (!File.Exists(normalFontPath) || !File.Exists(boldFontPath))
                    {
                        font = PdfFontFactory.CreateFont(StandardFonts.TIMES_ROMAN);
                        boldFont = PdfFontFactory.CreateFont(StandardFonts.TIMES_BOLD);
                    }
                    else
                    {
                        FileInfo normalFontInfo = new FileInfo(normalFontPath);
                        FileInfo boldFontInfo = new FileInfo(boldFontPath);

                        if (normalFontInfo.Length < 10000 || boldFontInfo.Length < 10000)
                        {
                            font = PdfFontFactory.CreateFont(StandardFonts.TIMES_ROMAN);
                            boldFont = PdfFontFactory.CreateFont(StandardFonts.TIMES_BOLD);
                        }
                        else
                        {
                            var normalFontProgram = FontProgramFactory.CreateFont(normalFontPath, true);
                            var boldFontProgram = FontProgramFactory.CreateFont(boldFontPath, true);
                            if (normalFontProgram != null && boldFontProgram != null)
                            {
                                font = PdfFontFactory.CreateFont(normalFontProgram, PdfEncodings.IDENTITY_H);
                                boldFont = PdfFontFactory.CreateFont(boldFontProgram, PdfEncodings.IDENTITY_H);
                            }
                            else
                            {
                                font = PdfFontFactory.CreateFont(StandardFonts.TIMES_ROMAN);
                                boldFont = PdfFontFactory.CreateFont(StandardFonts.TIMES_BOLD);
                            }
                        }
                    }
                }
            }
            catch (NullReferenceException ex)
            {
                Trace.WriteLine(ex.ToString());
                font = PdfFontFactory.CreateFont(StandardFonts.TIMES_ROMAN);
                boldFont = PdfFontFactory.CreateFont(StandardFonts.TIMES_BOLD);
            }
            using (MemoryStream ms = new MemoryStream())
            {
                // Tạo PdfWriter và PdfDocument
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);

                // Định nghĩa màu sắc
                DeviceRgb greenColor = new DeviceRgb(0, 102, 51);
                DeviceRgb grayColor = new DeviceRgb(51, 51, 51);
                DeviceRgb lightGrayBg = new DeviceRgb(245, 245, 245);

                string imgPath = Path.Combine(rootPath, $"img/{recipe.ImageUrl}");
                bool isRightImgFormat = Path.GetExtension(imgPath).ToLower().Contains(".png") || Path.GetExtension(imgPath).ToLower().Contains(".jpg");
                if (File.Exists(imgPath) && isRightImgFormat)
                {
                    var bytes = File.ReadAllBytes(imgPath);
                    if(bytes.Length > 0)
                    {
                        try
                        {
                            ImageData banner = ImageDataFactory.Create(bytes);
                            Image image = new Image(banner)
                                .SetWidth(200)
                                .SetHeight(150)
                                .SetMarginTop(5)
                                .SetMarginBottom(10)
                                .SetAutoScale(true)
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetBorderRadius(new BorderRadius(18));
                            document.Add(image);
                        }
                        catch (Exception ex)
                        {
                            Trace.WriteLine("Cannot load image: " + ex.Message);
                        }
                    }
                }

                // Tiêu đề công thức
                Paragraph title = new Paragraph(recipe.Title)
                    .SetFont(boldFont)
                    .SetFontSize(24)
                    .SetFontColor(greenColor)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(10);
                document.Add(title);

                // Mô tả
                if (!string.IsNullOrEmpty(recipe.Description))
                {
                    Paragraph desc = new Paragraph(recipe.Description)
                        .SetFont(font)
                        .SetFontSize(11)
                        .SetFontColor(grayColor)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetMarginBottom(20);
                    document.Add(desc);
                }

                // Bảng thông tin nhanh (4 cột)
                Table infoTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(20);

                AddInfoCell(infoTable, "⏱ Thời gian nấu", $"{recipe.CookingMinutes} phút", font, boldFont, lightGrayBg, grayColor);
                AddInfoCell(infoTable, "⏱ Thời gian chuẩn bị", $"{recipe.PreparationMinutes} phút", font, boldFont, lightGrayBg, grayColor);
                AddInfoCell(infoTable, "📊 Độ khó", recipe.Difficulty == CookingDifficulty.Easy ? "Dễ" : recipe.Difficulty == CookingDifficulty.Medium ? "Trung bình" : recipe.Difficulty == CookingDifficulty.Hard ? "Khó" : "", font, boldFont, lightGrayBg, grayColor);
                AddInfoCell(infoTable, "👥 Phục vụ", $"{recipe.Servings} người", font, boldFont, lightGrayBg, grayColor);

                document.Add(infoTable);

                // Đường kẻ phân cách
                document.Add(new Paragraph(" ").SetMarginBottom(5));
                document.Add(new Paragraph("─────────────────────────────────────────────────────────")
                    .SetFontColor(greenColor)
                    .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(5));

                // Tiêu đề Thành phần
                Paragraph ingredientsTitle = new Paragraph("Thành phần")
                    .SetFont(boldFont)
                    .SetFontSize(16)
                    .SetFontColor(greenColor)
                    .SetMarginTop(10)
                    .SetMarginBottom(10);
                document.Add(ingredientsTitle);

                var props = new ConverterProperties();
                IList<IElement> ingredientElements = HtmlConverter.ConvertToElements(WebUtility.HtmlDecode(recipe.Ingredients), props);

                foreach (var element in ingredientElements)
                {
                    document.Add((IBlockElement)element);
                }

                // Đường kẻ phân cách
                document.Add(new Paragraph(" ").SetMarginTop(5));
                document.Add(new Paragraph("─────────────────────────────────────────────────────────")
                    .SetFontColor(greenColor)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(5));

                // Tiêu đề Hướng dẫn nấu ăn
                Paragraph stepsTitle = new Paragraph("Hướng dẫn nấu ăn")
                    .SetFont(boldFont)
                    .SetFontSize(16)
                    .SetFontColor(greenColor)
                    .SetMarginTop(10)
                    .SetMarginBottom(15);
                document.Add(stepsTitle);

                props = new ConverterProperties();
                IList<IElement> instructionElements = HtmlConverter.ConvertToElements(WebUtility.HtmlDecode(recipe.Instructions), props);

                foreach (var element in instructionElements)
                {
                    document.Add((IBlockElement)element);
                }

                // Footer
                document.Add(new Paragraph(" ").SetMarginTop(20));
                Paragraph footer = new Paragraph("Chúc bạn nấu ăn ngon miệng! 🍲")
                    .SetFont(font)
                    .SetFontSize(11)
                    .SetFontColor(grayColor)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginTop(20);
                document.Add(footer);

                // Đóng document
                document.Close();

                return ms.ToArray();
            }
        }

        private void AddInfoCell(Table table, string label, string value, PdfFont font, PdfFont boldFont,
            DeviceRgb bgColor, DeviceRgb textColor)
        {
            Cell cell = new Cell()
                .SetBackgroundColor(bgColor)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetPadding(10)
                .SetBorder(iText.Layout.Borders.Border.NO_BORDER);

            Paragraph p = new Paragraph()
                .SetTextAlignment(TextAlignment.CENTER);

            p.Add(new Text(label + "\n").SetFont(boldFont).SetFontSize(11).SetFontColor(textColor));
            p.Add(new Text(value).SetFont(font).SetFontSize(11).SetFontColor(textColor));

            cell.Add(p);
            table.AddCell(cell);
        }
    }
}
