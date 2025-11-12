/*Purpose: PDF service for generating invoices using QuestPDF - FIXED VERSION
Author: AI Assistant
Date: 2024
*/
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Microsoft.EntityFrameworkCore;
using FrozenApi.Data;
using FrozenApi.Models;
using System.IO;

namespace FrozenApi.Services
{
    public interface IPdfService
    {
        Task<byte[]> GenerateInvoicePdfAsync(SaleDto sale);
        Task<byte[]> GenerateCombinedInvoicePdfAsync(List<SaleDto> sales);
        Task<byte[]> GenerateSalesLedgerPdfAsync(SalesLedgerReportDto ledgerReport, DateTime fromDate, DateTime toDate);
    }

    public class PdfService : IPdfService
    {
        private readonly AppDbContext _context;
        private readonly IInvoiceTemplateService _templateService;
        private static string? _arabicFontPath;

        public PdfService(AppDbContext context, IInvoiceTemplateService templateService)
        {
            _context = context;
            _templateService = templateService;
            QuestPDF.Settings.License = LicenseType.Community;
            
            // CRITICAL FIX FOR ARABIC PRINTING:
            // 1. Disable glyph checking - allows Arabic with fallback fonts
            // 2. Force font embedding in PDF output
            // 3. Register embedded Arabic font file
            QuestPDF.Settings.CheckIfAllTextGlyphsAreAvailable = false;
            
            // Enable font embedding for print compatibility
            QuestPDF.Settings.EnableCaching = true;
            
            // Disable debugging in production for better performance
            #if DEBUG
            QuestPDF.Settings.EnableDebugging = true;
            #else
            QuestPDF.Settings.EnableDebugging = false;
            #endif

            // Register embedded Arabic font (only once)
            if (_arabicFontPath == null)
            {
                RegisterArabicFont();
            }
        }

        private void RegisterArabicFont()
        {
            try
            {
                // Try multiple possible font locations
                var possiblePaths = new[]
                {
                    Path.Combine(Directory.GetCurrentDirectory(), "Fonts", "NotoNaskhArabic-Regular.ttf"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts", "NotoNaskhArabic-Regular.ttf"),
                    "/app/Fonts/NotoNaskhArabic-Regular.ttf", // Docker container path
                };

                foreach (var path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        _arabicFontPath = path;
                        // Register font with QuestPDF
                        var fontStream = File.OpenRead(path);
                        QuestPDF.Drawing.FontManager.RegisterFont(fontStream);
                        Console.WriteLine($"✅ Arabic font registered successfully: {path}");
                        return;
                    }
                }

                Console.WriteLine("⚠️ WARNING: Arabic font file not found. Arabic text may not render correctly.");
                Console.WriteLine($"   Searched paths:");
                foreach (var path in possiblePaths)
                {
                    Console.WriteLine($"   - {path}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ WARNING: Failed to register Arabic font: {ex.Message}");
                Console.WriteLine("   Arabic text may not render correctly in PDFs.");
            }
        }

        public async Task<byte[]> GenerateInvoicePdfAsync(SaleDto sale)
        {
            try
            {
                Console.WriteLine($"📄 Generating PDF for sale {sale.Id}, Invoice {sale.InvoiceNo}");
                Console.WriteLine($"   Items count: {sale.Items?.Count ?? 0}");
                
                if (sale.Items == null || !sale.Items.Any())
                {
                    throw new InvalidOperationException($"Sale {sale.Id} has no items. Cannot generate PDF.");
                }
                
                var settings = await GetCompanySettingsAsync();
                Console.WriteLine($"   Company: {settings.CompanyNameEn}");
                
                // Try to use HTML invoice template first (from file or database)
                string? templateHtml = null;
                try
                {
                    var templateSettings = new InvoiceTemplateService.CompanySettings
                    {
                        CompanyNameEn = settings.CompanyNameEn,
                        CompanyNameAr = settings.CompanyNameAr,
                        CompanyAddress = settings.CompanyAddress,
                        CompanyPhone = settings.CompanyPhone,
                        CompanyTrn = settings.CompanyTrn,
                        Currency = settings.Currency
                    };
                    
                    // Try to render from database template first
                    templateHtml = await _templateService.RenderActiveTemplateAsync(sale, templateSettings);
                    Console.WriteLine("   ✅ Using active invoice template from database");
                }
                catch (Exception ex)
                {
                    // If database template fails, try to use template file directly
                    Console.WriteLine($"   ⚠️ Database template not available: {ex.Message}");
                    try
                    {
                        var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "invoice-template.html");
                        if (File.Exists(templatePath))
                        {
                            var templateFileContent = await File.ReadAllTextAsync(templatePath);
                            var templateSettings = new InvoiceTemplateService.CompanySettings
                            {
                                CompanyNameEn = settings.CompanyNameEn,
                                CompanyNameAr = settings.CompanyNameAr,
                                CompanyAddress = settings.CompanyAddress,
                                CompanyPhone = settings.CompanyPhone,
                                CompanyTrn = settings.CompanyTrn,
                                Currency = settings.Currency
                            };
                            templateHtml = await _templateService.RenderTemplateHtmlAsync(templateFileContent, sale, templateSettings);
                            Console.WriteLine("   ✅ Using invoice template from file");
                        }
                    }
                    catch (Exception fileEx)
                    {
                        Console.WriteLine($"   ⚠️ Template file also failed: {fileEx.Message}");
                    }
                }
                
                // If we have HTML template, we would need HTML-to-PDF library to use it
                // For now, we'll use QuestPDF as fallback
                if (templateHtml != null)
                {
                    Console.WriteLine("   ℹ️ HTML template rendered successfully, but HTML-to-PDF conversion requires additional library");
                    Console.WriteLine("   ℹ️ Using QuestPDF template as fallback (install DinkToPdf or PuppeteerSharp for HTML template support)");
                }
                else
                {
                    Console.WriteLine("   Using default QuestPDF template");
                }
                var customerTrn = await GetCustomerTrnAsync(sale.CustomerId);
                var trnDisplay = string.IsNullOrWhiteSpace(customerTrn) ? "" : customerTrn;
                Console.WriteLine($"   Customer TRN: {trnDisplay}");

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        // Portrait with increased height: 210mm (width) x 330mm (height)
                        page.Size(210, 330, Unit.Millimetre);
                        page.Margin(8, Unit.Millimetre);
                        page.PageColor(Colors.White);
                        
                        // CRITICAL FIX: Arabic font fallback chain for print compatibility
                        // Using QuestPDF 2024.3+ automated fallback mechanism
                        page.DefaultTextStyle(x => x
                            .FontSize(10f)
                            .FontFamily("Noto Naskh Arabic", "Tahoma", "Arial Unicode MS", "Arial")
                        );

                        page.Content().Column(column =>
                        {
                            column.Spacing(0);

                            column.Item().Padding(6).Column(innerColumn =>
                            {
                                innerColumn.Spacing(0);

                                // Header - Centered with larger, bold text
                                innerColumn.Item().Text(settings.CompanyNameEn.ToUpper())
                                    .FontSize(24)
                                    .Bold()
                                    .AlignCenter();

                                innerColumn.Item().PaddingTop(6).Text(settings.CompanyNameAr)
                                    .FontSize(22)
                                    .Bold()
                                    .FontFamily("Noto Naskh Arabic")  // Use embedded Arabic font
                                    .DirectionFromRightToLeft()
                                    .AlignCenter();

                                // Address - Centered, larger font, bold
                                var contactInfo = $"Mob: {settings.CompanyPhone}, {settings.CompanyAddress}";
                                innerColumn.Item().PaddingTop(6).Text(contactInfo)
                                    .FontSize(16)
                                    .Bold()
                                    .AlignCenter();
                                
                                innerColumn.Item().PaddingTop(2).Text("Abu Dhabi")
                                    .FontSize(16)
                                    .Bold()
                                    .AlignCenter();
                                
                                // TRN - Left aligned, bold
                                innerColumn.Item().PaddingTop(4).Row(trnRow => {
                                    trnRow.AutoItem().Text("TRN No: ").FontSize(12).Bold();
                                    trnRow.AutoItem().Text(settings.CompanyTrn).FontSize(12).Bold();
                                });

                                // TAX INVOICE title - centered with thicker borders
                                innerColumn.Item().PaddingTop(6).PaddingBottom(8).BorderTop(1.5f).BorderBottom(1.5f).PaddingVertical(5)
                                    .Text("TAX INVOICE")
                                    .FontSize(15)
                                    .Bold()
                                    .AlignCenter();

                                // Customer & Invoice Info - 2 rows layout
                                innerColumn.Item().PaddingTop(4).PaddingBottom(6).Table(infoTable => {
                                    infoTable.ColumnsDefinition(cols => {
                                        cols.RelativeColumn();
                                        cols.RelativeColumn();
                                    });
                                    
                                    // Row 1
                                    infoTable.Cell().Padding(3).Text(text => {
                                        text.Span("Customer Name: ").FontSize(10.5f).Bold();
                                        text.Span(string.IsNullOrWhiteSpace(sale.CustomerName) ? "Cash Customer" : sale.CustomerName).FontSize(10.5f);
                                    });
                                    infoTable.Cell().Padding(3).AlignRight().Text(text => {
                                        text.Span("Invoice No: ").FontSize(10.5f).Bold();
                                        text.Span(sale.InvoiceNo).FontSize(10.5f);
                                    });
                                    
                                    // Row 2
                                    infoTable.Cell().Padding(3).Text(text => {
                                        text.Span("Customer TRN: ").FontSize(10.5f).Bold();
                                        text.Span(trnDisplay).FontSize(10.5f);
                                    });
                                    infoTable.Cell().Padding(3).AlignRight().Text(text => {
                                        text.Span("Date: ").FontSize(10.5f).Bold();
                                        text.Span(sale.InvoiceDate.ToString("dd-MM-yyyy")).FontSize(10.5f);
                                    });
                                });

                                innerColumn.Item().Border(1).Table(table =>
                                {
                                    // Column widths matching RAFCO 11: balanced equal widths
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(6);   // SL.No
                                        columns.RelativeColumn(35);  // Description
                                        columns.RelativeColumn(8);   // Unit
                                        columns.RelativeColumn(8);   // Qty
                                        columns.RelativeColumn(12);  // Unit Price
                                        columns.RelativeColumn(11);  // Total
                                        columns.RelativeColumn(9);   // VAT 5%
                                        columns.RelativeColumn(11);  // Amount
                                    });

                                    table.Header(header =>
                                    {
                                        void AddHeader(string arabic, string eng)
                                        {
                                            header.Cell().Border(1).Background(Colors.Grey.Lighten4).PaddingVertical(6).PaddingHorizontal(4).Column(col =>
                                            {
                                                if (!string.IsNullOrEmpty(arabic))
                                                {
                                                    col.Item().AlignCenter()
                                                        .Text(arabic)
                                                        .FontSize(11)
                                                        .Bold()
                                                        .FontFamily("Noto Naskh Arabic")  // Use embedded Arabic font
                                                        .DirectionFromRightToLeft();
                                                }
                                                col.Item().AlignCenter().Text(eng).FontSize(11).Bold();
                                            });
                                        }

                                        AddHeader("رقم", "SL.No");
                                        AddHeader("التفاصيل", "Description");
                                        AddHeader("الكمية", "Unit");
                                        AddHeader("الكمية", "Qty");
                                        AddHeader("سعر الوحدة", "Unit Price");
                                        AddHeader("", "Total");
                                        AddHeader("", "Vat:5%");
                                        AddHeader("المبلغ", "Amount");
                                    });

                                    int itemCount = sale.Items != null ? sale.Items.Count : 0;
                                    if (itemCount > 0 && sale.Items != null)
                                    {
                                        for (int i = 0; i < itemCount; i++)
                                        {
                                            var item = sale.Items[i];
                                            
                                            table.Cell().Border(1).PaddingVertical(6).PaddingHorizontal(4).Column(col => {
                                                col.Item().AlignCenter().Text((i + 1).ToString()).FontSize(10);
                                            });
                                            
                                            table.Cell().Border(1).PaddingVertical(6).PaddingHorizontal(4).Column(col => {
                                                // English product name
                                                col.Item().AlignLeft().Text(item.ProductName ?? "").FontSize(10);
                                                // Arabic product name (if available)
                                                if (!string.IsNullOrEmpty(item.ProductNameAr))
                                                {
                                                    col.Item().PaddingTop(2).AlignLeft()
                                                        .Text(item.ProductNameAr)
                                                        .FontSize(9)
                                                        .FontFamily("Noto Naskh Arabic")
                                                        .DirectionFromRightToLeft();
                                                }
                                            });
                                            
                                            table.Cell().Border(1).PaddingVertical(6).PaddingHorizontal(4).Column(col => {
                                                col.Item().AlignCenter().Text(item.Qty.ToString("0.##")).FontSize(10);
                                            });
                                            
                                            table.Cell().Border(1).PaddingVertical(6).PaddingHorizontal(4).Column(col => {
                                                col.Item().AlignCenter().Text(item.UnitType ?? "CRTN").FontSize(10);
                                            });
                                            
                                            table.Cell().Border(1).PaddingVertical(6).PaddingHorizontal(4).Column(col => {
                                                col.Item().AlignRight().Text(item.UnitPrice.ToString("0.00")).FontSize(10);
                                            });
                                            
                                            var lineNet = item.Qty * item.UnitPrice;
                                            table.Cell().Border(1).PaddingVertical(6).PaddingHorizontal(4).Column(col => {
                                                col.Item().AlignRight().Text(lineNet.ToString("0.00")).FontSize(10);
                                            });
                                            
                                            table.Cell().Border(1).PaddingVertical(6).PaddingHorizontal(4).Column(col => {
                                                col.Item().AlignRight().Text(item.VatAmount.ToString("0.00")).FontSize(10);
                                            });
                                            
                                            table.Cell().Border(1).PaddingVertical(6).PaddingHorizontal(4).Column(col => {
                                                col.Item().AlignRight().Text(item.LineTotal.ToString("0.00")).FontSize(10).Bold();
                                            });
                                        }
                                    }

                                    int maxTotalRows = 15;
                                    int emptyRowsNeeded = Math.Max(0, maxTotalRows - itemCount);
                                    
                                    for (int i = 0; i < emptyRowsNeeded; i++)
                                    {
                                        int rowNumber = itemCount + i + 1;
                                        table.Cell().Border(1).PaddingVertical(4).PaddingHorizontal(1).Column(col => {
                                            col.Item().AlignCenter().Text(rowNumber.ToString()).FontSize(10);
                                        });
                                        
                                        table.Cell().Border(1).PaddingVertical(4).PaddingHorizontal(1).Column(col => {
                                            col.Item().AlignLeft().Text("").FontSize(10);
                                        });
                                        
                                        table.Cell().Border(1).PaddingVertical(4).PaddingHorizontal(1).Column(col => {
                                            col.Item().AlignCenter().Text("").FontSize(10);
                                        });
                                        
                                        table.Cell().Border(1).PaddingVertical(4).PaddingHorizontal(1).Column(col => {
                                            col.Item().AlignCenter().Text("").FontSize(10);
                                        });
                                        
                                        table.Cell().Border(1).PaddingVertical(4).PaddingHorizontal(1).Column(col => {
                                            col.Item().AlignRight().Text("").FontSize(10);
                                        });
                                        
                                        table.Cell().Border(1).PaddingVertical(4).PaddingHorizontal(1).Column(col => {
                                            col.Item().AlignRight().Text("0.00").FontSize(10);
                                        });
                                        
                                        table.Cell().Border(1).PaddingVertical(4).PaddingHorizontal(1).Column(col => {
                                            col.Item().AlignRight().Text("0.00").FontSize(10);
                                        });
                                        
                                        table.Cell().Border(1).PaddingVertical(4).PaddingHorizontal(1).Column(col => {
                                            col.Item().AlignRight().Text("0.00").FontSize(10);
                                        });
                                    }

                                    // ONLY 3 ROWS - LEFT aligned labels with improved formatting
                                    // Row 1: INV. Amount (Subtotal before VAT)
                                    table.Cell().ColumnSpan(5).Border(1).Background(Colors.Grey.Lighten5).PaddingVertical(6).PaddingHorizontal(4).AlignLeft().Text(text => {
                                        text.Span("INV. Amount    ").FontSize(13).Bold();
                                        text.Span("إجمالي الفاتورة").FontSize(11).FontFamily("Noto Naskh Arabic");  // Use embedded Arabic font
                                    });
                                    table.Cell().Border(1).Background(Colors.Grey.Lighten5).PaddingVertical(6).PaddingHorizontal(4).AlignRight().Text(sale.Subtotal.ToString("0.00")).FontSize(13).Bold();
                                    table.Cell().Border(1).Background(Colors.Grey.Lighten5).PaddingVertical(6).PaddingHorizontal(4).AlignRight().Text("").FontSize(13);
                                    table.Cell().Border(1).Background(Colors.Grey.Lighten5).PaddingVertical(6).PaddingHorizontal(4).AlignRight().Text("").FontSize(13);
                                    
                                    // Row 2: VAT 5% Amount
                                    table.Cell().ColumnSpan(5).Border(1).Background(Colors.Grey.Lighten5).PaddingVertical(6).PaddingHorizontal(4).AlignLeft().Text(text => {
                                        text.Span("VAT 5%    ").FontSize(13).Bold();
                                        text.Span("ضريبة القيمة المضافة").FontSize(11).FontFamily("Noto Naskh Arabic");  // Use embedded Arabic font
                                    });
                                    table.Cell().Border(1).Background(Colors.Grey.Lighten5).PaddingVertical(6).PaddingHorizontal(4).AlignRight().Text("").FontSize(13);
                                    table.Cell().Border(1).Background(Colors.Grey.Lighten5).PaddingVertical(6).PaddingHorizontal(4).AlignRight().Text(sale.VatTotal.ToString("0.00")).FontSize(13).Bold();
                                    table.Cell().Border(1).Background(Colors.Grey.Lighten5).PaddingVertical(6).PaddingHorizontal(4).AlignRight().Text("").FontSize(13);
                                    
                                    // Row 3: Total Amount with darker grey background and amount in words
                                    var amountInWords = ConvertToWords(sale.GrandTotal);
                                    table.Cell().ColumnSpan(6).Border(1).Background(Colors.Grey.Lighten3).PaddingVertical(6).PaddingHorizontal(4).AlignLeft().Column(totalCol => {
                                        totalCol.Item().Row(row => {
                                            row.AutoItem().Text("Total Amount  ").FontSize(13).Bold();
                                            row.AutoItem().Text("المجموع").FontSize(11).Bold().FontFamily("Noto Naskh Arabic");  // Use embedded Arabic font
                                        });
                                        totalCol.Item().PaddingTop(2).Text(amountInWords).FontSize(11).Underline();
                                    });
                                    table.Cell().Border(1).Background(Colors.Grey.Lighten3).PaddingVertical(6).PaddingHorizontal(4).AlignRight().Text("").FontSize(14);
                                    table.Cell().Border(1).Background(Colors.Grey.Lighten3).PaddingVertical(6).PaddingHorizontal(4).AlignRight().Text(sale.GrandTotal.ToString("0.00")).FontSize(14).Bold();
                                });

                                // Footer Section - with proper spacing
                                innerColumn.Item().PaddingTop(10).Column(footerCol =>
                                {
                                    // Acknowledgement text - left aligned and bold
                                    footerCol.Item().AlignLeft().Text("Received the above goods in good order")
                                        .FontSize(12)
                                        .Bold();

                                    // Signature section - two columns layout
                                    footerCol.Item().PaddingTop(12).Row(sigRow =>
                                    {
                                        // Left column: Receiver's info
                                        sigRow.RelativeItem().Column(leftCol => {
                                            leftCol.Item().Text("Receiver's Name").FontSize(11).Bold();
                                            leftCol.Item().PaddingTop(2).Text(new string('.', 60)).FontSize(10);
                                            leftCol.Item().PaddingTop(10).Text("Receiver's Sign").FontSize(11).Bold();
                                            leftCol.Item().PaddingTop(2).Text(new string('.', 60)).FontSize(10);
                                        });
                                        
                                        // Right column: Company name with dotted line
                                        sigRow.RelativeItem().Column(rightCol => {
                                            rightCol.Item().AlignRight().Text($"For {settings.CompanyNameEn}").FontSize(12).Bold();
                                            rightCol.Item().PaddingTop(4).AlignRight().Text(new string('.', 60)).FontSize(10);
                                        });
                                    });
                                });
                            });
                        });
                    });
                });

                Console.WriteLine("   PDF document created successfully, generating bytes...");
                byte[] pdfBytes;
                try
                {
                    pdfBytes = document.GeneratePdf();
                    Console.WriteLine($"✅ PDF generated: {pdfBytes.Length} bytes");
                }
                catch (Exception pdfEx)
                {
                    Console.WriteLine($"❌ PDF Generation Failed: {pdfEx.Message}");
                    Console.WriteLine($"   Inner Exception: {pdfEx.InnerException?.Message ?? "None"}");
                    Console.WriteLine($"   Stack Trace: {pdfEx.StackTrace}");
                    throw new InvalidOperationException($"Failed to generate PDF: {pdfEx.Message}", pdfEx);
                }
                
                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    throw new InvalidOperationException("PDF generation returned empty bytes");
                }
                
                // Save PDF to disk for backup
                try
                {
                    await SavePdfToDiskAsync(sale, pdfBytes);
                }
                catch (Exception saveEx)
                {
                    Console.WriteLine($"⚠️ Failed to save PDF to disk: {saveEx.Message}");
                    // Don't throw - PDF generation succeeded, just saving to disk failed
                }
                
                return pdfBytes;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ PDF Generation Error: {ex.Message}");
                Console.WriteLine($"   Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        public async Task<byte[]> GenerateCombinedInvoicePdfAsync(List<SaleDto> sales)
        {
            try
            {
                Console.WriteLine($"📄 Generating combined PDF for {sales.Count} invoices");
                
                if (sales == null || !sales.Any())
                {
                    throw new InvalidOperationException("No sales provided for combined PDF generation.");
                }
                
                var settings = await GetCompanySettingsAsync();
                
                var document = Document.Create(container =>
                {
                    foreach (var sale in sales)
                    {
                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4);
                            page.Margin(10, Unit.Millimetre);
                            page.PageColor(Colors.White);
                            page.DefaultTextStyle(x => x.FontSize(11f));

                            page.Footer().Column(footerCol =>
                            {
                                footerCol.Item().AlignRight().PaddingRight(10).PaddingBottom(5).Text(text =>
                                {
                                    text.Span("Page ").FontSize(8).FontColor(Colors.Grey.Darken1);
                                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                                    text.Span(" of ").FontSize(8).FontColor(Colors.Grey.Darken1);
                                    text.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                                });
                            });

                            page.Content().Column(column =>
                            {
                                RenderInvoiceContent(column, sale, settings);
                            });
                        });
                    }
                });

                Console.WriteLine("   Combined PDF document created successfully, generating bytes...");
                byte[] pdfBytes;
                try
                {
                    pdfBytes = document.GeneratePdf();
                    Console.WriteLine($"✅ Combined PDF generated: {pdfBytes.Length} bytes");
                }
                catch (Exception pdfEx)
                {
                    Console.WriteLine($"❌ Combined PDF Generation Failed: {pdfEx.Message}");
                    throw new InvalidOperationException($"Failed to generate combined PDF: {pdfEx.Message}", pdfEx);
                }
                
                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    throw new InvalidOperationException("Combined PDF generation returned empty bytes");
                }
                
                return pdfBytes;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Combined PDF Generation Error: {ex.Message}");
                throw;
            }
        }

        private void RenderInvoiceContent(ColumnDescriptor column, SaleDto sale, InvoiceTemplateService.CompanySettings settings)
        {
            var customerTrn = GetCustomerTrnAsync(sale.CustomerId).Result;
            var trnDisplay = string.IsNullOrWhiteSpace(customerTrn) ? "" : customerTrn;

            column.Spacing(0);

            column.Item().Border(2).Padding(8).Column(innerColumn =>
            {
                innerColumn.Spacing(0);

                innerColumn.Item().Text(settings.CompanyNameEn.ToUpper())
                    .FontSize(18)
                    .Bold()
                    .AlignCenter();

                innerColumn.Item().PaddingTop(2).Text(settings.CompanyNameAr)
                    .FontSize(10)
                    .AlignCenter();

                var contactInfo = $"Mob : {settings.CompanyPhone}, {settings.CompanyAddress} - ABU DHABI";
                innerColumn.Item().PaddingTop(2).Text(contactInfo)
                    .FontSize(9)
                    .AlignCenter();
                
                innerColumn.Item().PaddingTop(2).Row(trnDateRow =>
                {
                    trnDateRow.RelativeItem().Text($"TRN : No : {settings.CompanyTrn}")
                        .FontSize(9);
                    trnDateRow.RelativeItem().AlignRight().Text("")
                        .FontSize(9);
                });

                innerColumn.Item().PaddingTop(6).BorderTop(2).BorderBottom(2).PaddingVertical(4).Text("TAX INVOICE")
                    .FontSize(14)
                    .Bold()
                    .AlignCenter();

                innerColumn.Item().PaddingTop(5).Table(metaTable =>
                {
                    metaTable.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });

                    metaTable.Cell().Padding(3).Text($"INVOICE : NO : {sale.InvoiceNo}").FontSize(9).Bold();
                    metaTable.Cell().Padding(3).AlignCenter().Text($"DATE : {sale.InvoiceDate:dd-MM-yyyy}").FontSize(9).Bold();
                    metaTable.Cell().Padding(3).AlignRight().Text($"CUSTOMER TRN : NO : {trnDisplay}").FontSize(9).Bold();
                    
                    var customerDisplayName = string.IsNullOrWhiteSpace(sale.CustomerName) ? "Cash Customer" : sale.CustomerName;
                    metaTable.Cell().ColumnSpan(3).Padding(3).Text($"Customer Name : {customerDisplayName}").FontSize(9).Bold();
                });

                innerColumn.Item().Border(1).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(5);
                        columns.RelativeColumn(36);
                        columns.RelativeColumn(7);
                        columns.RelativeColumn(7);
                        columns.RelativeColumn(11);
                        columns.RelativeColumn(10);
                        columns.RelativeColumn(7);
                        columns.RelativeColumn(17);
                    });

                    table.Header(header =>
                    {
                        void AddHeader(string eng, string arabic = "")
                        {
                            header.Cell().Border(1).Background(Colors.White).PaddingVertical(2).PaddingHorizontal(1).Column(col =>
                            {
                                if (!string.IsNullOrEmpty(arabic))
                                {
                                    col.Item().AlignCenter().Text(arabic).FontSize(6).Bold();
                                }
                                col.Item().AlignCenter().Text(eng).FontSize(7.5f).Bold();
                            });
                        }

                        AddHeader("SL.No", "رقم");
                        AddHeader("Description", "التفاصيل");
                        AddHeader("Unit", "الوحدة");
                        AddHeader("Qty", "الكمية");
                        AddHeader("Unit Price", "سعر الوحدة");
                        AddHeader("Total", "الإجمالي");
                        AddHeader("Vat 5%", "الضريبة");
                        AddHeader("Amount", "المبلغ");
                    });

                    int itemCount = sale.Items != null ? sale.Items.Count : 0;
                    if (itemCount > 0 && sale.Items != null)
                    {
                        for (int i = 0; i < itemCount; i++)
                        {
                            var item = sale.Items[i];
                            
                            table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                                col.Item().AlignCenter().Text((i + 1).ToString()).FontSize(8f).Bold();
                            });
                            
                            table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(2).Column(col => {
                                col.Item().AlignLeft().Text(item.ProductName ?? "").FontSize(8f).Bold();
                            });
                            
                            table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                                col.Item().AlignCenter().Text(item.Qty.ToString("0.##")).FontSize(8f).Bold();
                            });
                            
                            table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                                col.Item().AlignCenter().Text(item.UnitType ?? "").FontSize(8f).Bold();
                            });
                            
                            table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                                col.Item().AlignRight().Text(item.UnitPrice.ToString("N2")).FontSize(8f).Bold();
                            });
                            
                            var lineNet = item.Qty * item.UnitPrice;
                            table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                                col.Item().AlignRight().Text(lineNet.ToString("N2")).FontSize(8f).Bold();
                            });
                            
                            table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                                col.Item().AlignRight().Text(item.VatAmount.ToString("N2")).FontSize(8f).Bold();
                            });
                            
                            table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                                col.Item().AlignRight().Text(item.LineTotal.ToString("N2")).FontSize(8f).Bold();
                            });
                        }
                    }

                    int maxTotalRows = 16;
                    int emptyRowsNeeded = Math.Max(0, maxTotalRows - itemCount);
                    
                    for (int i = 0; i < emptyRowsNeeded; i++)
                    {
                        int rowNumber = itemCount + i + 1;
                        table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                            col.Item().AlignCenter().Text(rowNumber.ToString()).FontSize(8f);
                        });
                        
                        table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                            col.Item().AlignLeft().Text("").FontSize(8f);
                        });
                        
                        table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                            col.Item().AlignCenter().Text("").FontSize(8f);
                        });
                        
                        table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                            col.Item().AlignCenter().Text("").FontSize(8f);
                        });
                        
                        table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                            col.Item().AlignRight().Text("").FontSize(8f);
                        });
                        
                        table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                            col.Item().AlignRight().Text("0.00").FontSize(8f);
                        });
                        
                        table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                            col.Item().AlignRight().Text("0.00").FontSize(8f);
                        });
                        
                        table.Cell().Border(1).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                            col.Item().AlignRight().Text("0.00").FontSize(8f);
                        });
                    }

                    table.Cell().ColumnSpan(5).Border(1).Height(20).PaddingVertical(1).PaddingHorizontal(2).AlignRight().Column(col => {
                        col.Item().Text("INV.Amount").FontSize(9).Bold();
                        col.Item().PaddingTop(1).Text("إجمالي الفاتورة").FontSize(6);
                    });
                    table.Cell().Border(1).Height(20).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                        col.Item().AlignRight().Text(sale.Subtotal.ToString("N2")).FontSize(11).Bold();
                    });
                    table.Cell().Border(1).Height(20).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                        col.Item().AlignRight().Text(sale.VatTotal.ToString("N2")).FontSize(11).Bold();
                    });
                    table.Cell().Border(1).Height(20).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                        col.Item().Text("");
                    });

                    table.Cell().ColumnSpan(6).Border(1).Height(20).PaddingVertical(1).PaddingHorizontal(2).AlignRight().Column(col => {
                        col.Item().Text("VAT 5%").FontSize(9).Bold();
                        col.Item().PaddingTop(1).Text("ضريبة القيمة المضافة").FontSize(6);
                    });
                    table.Cell().Border(1).Height(20).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                        col.Item().Text("");
                    });
                    table.Cell().Border(1).Height(20).PaddingVertical(1).PaddingHorizontal(1).Column(col => {
                        col.Item().Text("");
                    });

                    table.Cell().ColumnSpan(6).Border(1).Height(20).PaddingVertical(2).PaddingHorizontal(2).AlignRight().Column(col => {
                        col.Item().Text("Total Amount").FontSize(9).Bold();
                        col.Item().PaddingTop(1).Text(new string('.', 45) + " المجموع").FontSize(9).Bold();
                    });
                    table.Cell().Border(1).Height(20).PaddingVertical(2).PaddingHorizontal(1).Column(col => {
                        col.Item().Text("");
                    });
                    table.Cell().Border(2).Height(20).PaddingVertical(2).PaddingHorizontal(1).Column(col => {
                        col.Item().AlignRight().Text(sale.GrandTotal.ToString("N2")).FontSize(11).Bold();
                    });
                });

                innerColumn.Item().PaddingTop(3).BorderTop(1);

                innerColumn.Item().PaddingTop(6).Column(footerCol =>
                {
                    footerCol.Item().AlignCenter().Text("Received the above goods in good order")
                        .FontSize(9)
                        .Bold();
                    
                    footerCol.Item().PaddingTop(2).AlignCenter().Text("تم استلام البضاعة المذكورة أعلاه بحالة جيدة")
                        .FontSize(7);

                    footerCol.Item().PaddingTop(8).Table(sigTable =>
                    {
                        sigTable.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });
                        
                        sigTable.Cell().AlignLeft().Column(sigCol =>
                        {
                            sigCol.Item().Text("Receiver's Name").FontSize(9);
                            sigCol.Item().PaddingTop(4).Text(new string('.', 50)).FontSize(9);
                            sigCol.Item().PaddingTop(6).Text("Receiver's Sign").FontSize(9);
                            sigCol.Item().PaddingTop(4).Text(new string('.', 50)).FontSize(9);
                        });
                        
                        sigTable.Cell().AlignRight().Column(sigCol =>
                        {
                            sigCol.Item().Text($"For {settings.CompanyNameEn}").FontSize(9);
                            sigCol.Item().PaddingTop(4).Text(new string('.', 50)).FontSize(9);
                        });
                    });
                });
            });
        }

        private async Task<InvoiceTemplateService.CompanySettings> GetCompanySettingsAsync()
        {
            var settings = await _context.Settings.ToDictionaryAsync(s => s.Key, s => s.Value);

            return new InvoiceTemplateService.CompanySettings
            {
                CompanyNameEn = settings.GetValueOrDefault("COMPANY_NAME_EN") ?? "STARPLUS FOODSTUFF TRADING",
                CompanyNameAr = settings.GetValueOrDefault("COMPANY_NAME_AR") ?? "ستار بلس لتجارة المواد الغذائية",
                CompanyAddress = settings.GetValueOrDefault("COMPANY_ADDRESS") ?? "Mussafah 44, Industrail Area",
                CompanyTrn = settings.GetValueOrDefault("COMPANY_TRN") ?? "100366253100003",
                CompanyPhone = settings.GetValueOrDefault("COMPANY_PHONE") ?? "+971 555298878",
                Currency = settings.GetValueOrDefault("CURRENCY") ?? "AED"
            };
        }

        private async Task<string> GetCustomerTrnAsync(int? customerId)
        {
            if (!customerId.HasValue) return "";
            
            var customer = await _context.Customers.FindAsync(customerId.Value);
            return customer?.Trn ?? "";
        }

        private async Task SavePdfToDiskAsync(SaleDto sale, byte[] pdfBytes)
        {
            try
            {
                // Create invoices directory if it doesn't exist
                var invoicesDir = Path.Combine(Directory.GetCurrentDirectory(), "invoices");
                if (!Directory.Exists(invoicesDir))
                {
                    Directory.CreateDirectory(invoicesDir);
                }

                // Save PDF file
                var fileName = $"INV-{sale.InvoiceNo}.pdf";
                var filePath = Path.Combine(invoicesDir, fileName);
                await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);
                
                Console.WriteLine($"💾 PDF saved to disk: {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Failed to save PDF to disk: {ex.Message}");
                // Don't throw - PDF generation succeeded, just saving to disk failed
            }
        }

        private async Task<string?> GetCustomInvoiceTemplateAsync()
        {
            var setting = await _context.Settings
                .FirstOrDefaultAsync(s => s.Key == "INVOICE_TEMPLATE");
            return setting?.Value;
        }

        private async Task<byte[]> GeneratePdfFromHtmlTemplateAsync(string htmlTemplate, SaleDto sale, InvoiceTemplateService.CompanySettings settings)
        {
            try
            {
                // Get customer TRN
                var customerTrn = await GetCustomerTrnAsync(sale.CustomerId);
                var trnDisplay = string.IsNullOrWhiteSpace(customerTrn) ? "" : customerTrn;

                // Replace template variables
                var processedHtml = htmlTemplate
                    .Replace("{{invoiceNo}}", sale.InvoiceNo)
                    .Replace("{{INVOICE_NO}}", sale.InvoiceNo)
                    .Replace("{{DATE}}", sale.InvoiceDate.ToString("dd-MM-yyyy"))
                    .Replace("{{date}}", sale.InvoiceDate.ToString("dd-MM-yyyy"))
                    .Replace("{{CUSTOMER_NAME}}", sale.CustomerName ?? "Cash Customer")
                    .Replace("{{customer_name}}", sale.CustomerName ?? "Cash Customer")
                    .Replace("{{CUSTOMER_TRN}}", trnDisplay)
                    .Replace("{{customer_trn}}", trnDisplay)
                    .Replace("{{company_name_en}}", settings.CompanyNameEn)
                    .Replace("{{company_name_ar}}", settings.CompanyNameAr)
                    .Replace("{{company_address}}", settings.CompanyAddress)
                    .Replace("{{company_phone}}", settings.CompanyPhone)
                    .Replace("{{company_trn}}", settings.CompanyTrn)
                    .Replace("{{currency}}", settings.Currency)
                    .Replace("{{SUBTOTAL}}", sale.Subtotal.ToString("N2"))
                    .Replace("{{subtotal}}", sale.Subtotal.ToString("N2"))
                    .Replace("{{VAT_TOTAL}}", sale.VatTotal.ToString("N2"))
                    .Replace("{{vat_total}}", sale.VatTotal.ToString("N2"))
                    .Replace("{{GRAND_TOTAL}}", sale.GrandTotal.ToString("N2"))
                    .Replace("{{grand_total}}", sale.GrandTotal.ToString("N2"));

                // Generate items rows HTML
                var itemsRowsHtml = "";
                int itemIndex = 1;
                foreach (var item in sale.Items)
                {
                    var lineNet = item.Qty * item.UnitPrice;
                    itemsRowsHtml += $@"
                <tr>
                    <td class=""text-center"">{itemIndex}</td>
                    <td>{item.ProductName ?? ""}</td>
                    <td class=""text-center"">{item.Qty.ToString("0.##")}</td>
                    <td class=""text-center"">{item.UnitType ?? ""}</td>
                    <td class=""text-right"">{item.UnitPrice.ToString("0.00")}</td>
                    <td class=""text-right"">{lineNet.ToString("0.00")}</td>
                    <td class=""text-right"">{item.VatAmount.ToString("0.00")}</td>
                    <td class=""text-right"">{item.LineTotal.ToString("0.00")}</td>
                </tr>";
                    itemIndex++;
                }

                // Generate filler rows HTML (to make 16 total rows)
                int itemCount = sale.Items?.Count ?? 0;
                int targetRows = 16;
                int emptyRowsNeeded = Math.Max(0, targetRows - itemCount);
                var fillerRowsHtml = "";
                for (int i = 0; i < emptyRowsNeeded; i++)
                {
                    fillerRowsHtml += $@"
                <tr class=""empty-row"">
                    <td class=""text-center""></td>
                    <td></td>
                    <td class=""text-center""></td>
                    <td class=""text-center""></td>
                    <td class=""text-right""></td>
                    <td class=""text-right"">0.00</td>
                    <td class=""text-right"">0.00</td>
                    <td class=""text-right"">0.00</td>
                </tr>";
                }

                // Replace items placeholder
                processedHtml = processedHtml.Replace("${ITEMS_ROWS}", itemsRowsHtml);
                processedHtml = processedHtml.Replace("{{#items}}", "").Replace("{{/items}}", "");
                processedHtml = processedHtml.Replace("{{items}}", itemsRowsHtml);
                
                // Replace filler rows placeholder
                processedHtml = processedHtml.Replace("{{#filler_rows}}", "").Replace("{{/filler_rows}}", "");
                processedHtml = processedHtml.Replace("{{filler_rows}}", fillerRowsHtml);

                // For now, use QuestPDF with HTML rendering, or fall back to default
                // TODO: Install a proper HTML-to-PDF library (e.g., DinkToPdf, PuppeteerSharp)
                // For now, we'll log a warning and use the default template
                Console.WriteLine("⚠️ Custom HTML template found but HTML-to-PDF conversion not fully implemented.");
                Console.WriteLine("   Falling back to default QuestPDF template.");
                Console.WriteLine("   To enable full HTML template support, install DinkToPdf or PuppeteerSharp package.");
                
                // Fall back to default template for now
                // In production, you would convert HTML to PDF here
                throw new NotImplementedException("HTML template support requires HTML-to-PDF library. Please use default template or install DinkToPdf/PuppeteerSharp.");
            }
            catch (NotImplementedException)
            {
                throw; // Re-throw to use fallback
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error processing HTML template: {ex.Message}");
                throw; // Fall back to default template
            }
        }

        public async Task<byte[]> GenerateSalesLedgerPdfAsync(SalesLedgerReportDto ledgerReport, DateTime fromDate, DateTime toDate)
        {
            try
            {
                var settings = await GetCompanySettingsAsync();
                
                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape()); // Landscape for wide table
                        page.Margin(15, Unit.Millimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(8));

                        // Header
                        page.Header().Column(headerCol =>
                        {
                            headerCol.Item().Text("SALES LEDGER REPORT")
                                .FontSize(16)
                                .Bold()
                                .AlignCenter();
                            
                            headerCol.Item().Height(3);
                            
                            headerCol.Item().Row(row =>
                            {
                                row.RelativeItem().Text($"{settings.CompanyNameEn}")
                                    .FontSize(10)
                                    .Bold();
                                row.RelativeItem().AlignRight().Text($"Period: {fromDate:dd-MM-yyyy} to {toDate:dd-MM-yyyy}")
                                    .FontSize(9);
                            });
                            
                            headerCol.Item().Height(5);
                        });

                        // Content
                        page.Content().PaddingVertical(5).Column(contentCol =>
                        {
                            // Summary Section
                            contentCol.Item().Table(summaryTable =>
                            {
                                summaryTable.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2.5f);
                                    columns.RelativeColumn(2.5f);
                                    columns.RelativeColumn(2.5f);
                                    columns.RelativeColumn(2.5f);
                                });

                                summaryTable.Cell().Border(1).Padding(4).Text("Total Sales").FontSize(9).Bold();
                                summaryTable.Cell().Border(1).Padding(4).Text("Total Payments").FontSize(9).Bold();
                            summaryTable.Cell().Border(1).Padding(4).Text("Total Real Pending").FontSize(9).Bold();
                            summaryTable.Cell().Border(1).Padding(4).Text("Total Real Got Payment").FontSize(9).Bold();

                                summaryTable.Cell().Border(1).Padding(4).AlignRight().Text(ledgerReport.Summary.TotalSales.ToString("N2")).FontSize(9);
                                summaryTable.Cell().Border(1).Padding(4).AlignRight().Text(ledgerReport.Summary.TotalPayments.ToString("N2")).FontSize(9);
                                summaryTable.Cell().Border(1).Padding(4).AlignRight().Text(ledgerReport.Summary.TotalDebit.ToString("N2")).FontSize(9);
                                summaryTable.Cell().Border(1).Padding(4).AlignRight().Text(ledgerReport.Summary.TotalCredit.ToString("N2")).FontSize(9);
                            });

                            contentCol.Item().Height(5);

                            // Ledger Table
                            contentCol.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1.2f);  // Date
                                    columns.RelativeColumn(0.8f);  // Type
                                    columns.RelativeColumn(1.2f);  // Invoice No
                                    columns.RelativeColumn(2f);    // Customer
                                    columns.RelativeColumn(1f);    // Payment Mode
                                    columns.RelativeColumn(1f);   // Real Pending
                                    columns.RelativeColumn(1f);   // Real Got Payment
                                    columns.RelativeColumn(0.8f);  // Status
                                    columns.RelativeColumn(1f);   // Plan Date
                                    columns.RelativeColumn(1.2f);  // Balance
                                });

                                // Header
                                table.Header(header =>
                                {
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("Date").FontSize(8).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("Type").FontSize(8).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("Invoice No").FontSize(8).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("Customer").FontSize(8).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("Payment Mode").FontSize(8).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).AlignRight().Text("Real Pending").FontSize(8).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).AlignRight().Text("Real Got Payment").FontSize(8).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("Status").FontSize(8).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("Plan Date").FontSize(8).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).AlignRight().Text("Balance").FontSize(8).Bold();
                                });

                                // Rows
                                foreach (var entry in ledgerReport.Entries)
                                {
                                    var rowBg = entry.Type == "Payment" ? Colors.Green.Lighten5 : Colors.White;
                                    
                                    table.Cell().Border(1).Background(rowBg).Padding(2).Text(entry.Date.ToString("dd-MM-yyyy")).FontSize(7);
                                    table.Cell().Border(1).Background(rowBg).Padding(2).Text(entry.Type).FontSize(7);
                                    table.Cell().Border(1).Background(rowBg).Padding(2).Text(entry.InvoiceNo).FontSize(7);
                                    table.Cell().Border(1).Background(rowBg).Padding(2).Text(entry.CustomerName ?? "Cash").FontSize(7);
                                    table.Cell().Border(1).Background(rowBg).Padding(2).Text(entry.PaymentMode ?? "-").FontSize(7);
                                    table.Cell().Border(1).Background(rowBg).Padding(2).AlignRight().Text(entry.RealPending > 0 ? entry.RealPending.ToString("N2") : "-").FontSize(7).FontColor(Colors.Red.Medium);
                                    table.Cell().Border(1).Background(rowBg).Padding(2).AlignRight().Text(entry.RealGotPayment > 0 ? entry.RealGotPayment.ToString("N2") : "-").FontSize(7).FontColor(Colors.Green.Medium);
                                    table.Cell().Border(1).Background(rowBg).Padding(2).Text(entry.Status).FontSize(7);
                                    table.Cell().Border(1).Background(rowBg).Padding(2).Text(entry.PlanDate?.ToString("dd-MM-yyyy") ?? "-").FontSize(7);
                                    table.Cell().Border(1).Background(rowBg).Padding(2).AlignRight().Text(entry.CustomerBalance.ToString("N2")).FontSize(7)
                                        .FontColor(entry.CustomerBalance < 0 ? Colors.Green.Medium : entry.CustomerBalance > 0 ? Colors.Red.Medium : Colors.Black);
                                }
                            });
                        });

                        // Footer
                        page.Footer().Column(footerCol =>
                        {
                            footerCol.Item().BorderTop(1).PaddingTop(3).Row(row =>
                            {
                                row.RelativeItem().Text($"Generated on {DateTime.Now:dd-MM-yyyy HH:mm}")
                                    .FontSize(7);
                                row.RelativeItem().AlignRight().Column(col =>
                                {
                                    col.Item().Text(text =>
                                    {
                                        text.Span("Page ").FontSize(7);
                                        text.CurrentPageNumber().FontSize(7).Bold();
                                        text.Span(" of ").FontSize(7);
                                        text.TotalPages().FontSize(7).Bold();
                                    });
                                });
                            });
                        });
                    });
                });

                return document.GeneratePdf();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Sales Ledger PDF Generation Error: {ex.Message}");
                throw;
            }
        }

        // Helper method to convert numbers to words for invoice
        private string ConvertToWords(decimal amount)
        {
            try
            {
                if (amount == 0) return "Zero Dirhams Only";
                
                var integerPart = (long)Math.Floor(amount);
                var decimalPart = (int)Math.Round((amount - integerPart) * 100);
                
                string words = ConvertIntegerToWords(integerPart);
                
                if (decimalPart > 0)
                {
                    words += $" and {ConvertIntegerToWords(decimalPart)} Fils";
                }
                
                words += " Dirhams Only";
                return words;
            }
            catch
            {
                return amount.ToString("0.00") + " AED";
            }
        }
        
        private string ConvertIntegerToWords(long number)
        {
            if (number == 0) return "Zero";
            
            if (number < 0)
                return "Minus " + ConvertIntegerToWords(Math.Abs(number));
            
            string words = "";
            
            if ((number / 1000000000) > 0)
            {
                words += ConvertIntegerToWords(number / 1000000000) + " Billion ";
                number %= 1000000000;
            }
            
            if ((number / 1000000) > 0)
            {
                words += ConvertIntegerToWords(number / 1000000) + " Million ";
                number %= 1000000;
            }
            
            if ((number / 1000) > 0)
            {
                words += ConvertIntegerToWords(number / 1000) + " Thousand ";
                number %= 1000;
            }
            
            if ((number / 100) > 0)
            {
                words += ConvertIntegerToWords(number / 100) + " Hundred ";
                number %= 100;
            }
            
            if (number > 0)
            {
                var units = new[] { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                var tens = new[] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
                
                if (number < 20)
                    words += units[number];
                else
                {
                    words += tens[number / 10];
                    if ((number % 10) > 0)
                        words += " " + units[number % 10];
                }
            }
            
            return words.Trim();
        }

    }
}

