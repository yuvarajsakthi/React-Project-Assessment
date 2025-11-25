using ArtMart.Application.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ArtMart.Application.Helpers
{
    public static class PdfGenerator
    {
        static PdfGenerator()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }
        public static byte[] GenerateInvoicePdf(string invoiceNumber, string buyerName, string artworkTitle, decimal amount)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);

                    page.Header().Height(100).Background(Colors.Blue.Medium).Padding(20).Row(row =>
                    {
                        row.RelativeItem().Column(column =>
                        {
                            column.Item().Text("ARTMART").FontSize(28).FontColor(Colors.White).Bold();
                            column.Item().Text("Art Auction Platform").FontSize(14).FontColor(Colors.White);
                        });

                        row.RelativeItem().Column(column =>
                        {
                            column.Item().AlignRight().Text("INVOICE").FontSize(24).FontColor(Colors.White).Bold();
                            column.Item().AlignRight().Text($"#{invoiceNumber}").FontSize(16).FontColor(Colors.White);
                        });
                    });

                    page.Content().PaddingVertical(20).Column(column =>
                    {
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Bill To:").FontSize(12).Bold().FontColor(Colors.Grey.Darken2);
                                col.Item().PaddingTop(5).Text(buyerName).FontSize(14).Bold();
                            });

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().AlignRight().Text($"Date: {DateTime.UtcNow:MMM dd, yyyy}").FontSize(12);
                                col.Item().AlignRight().Text($"Due Date: {DateTime.UtcNow.AddDays(30):MMM dd, yyyy}").FontSize(12);
                            });
                        });

                        column.Item().PaddingVertical(20).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(8).Text("Description").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignCenter().Text("Qty").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("Price").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(8).AlignRight().Text("Total").Bold();
                            });

                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(col =>
                            {
                                col.Item().Text("Artwork Purchase").FontSize(12).Bold();
                                col.Item().Text(artworkTitle).FontSize(10).FontColor(Colors.Grey.Darken1);
                            });
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).AlignCenter().Text("1");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).AlignRight().Text($"₹{amount:N2}");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).AlignRight().Text($"₹{amount:N2}").Bold();
                        });

                        column.Item().PaddingTop(20).AlignRight().Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Text("Subtotal:").FontSize(12);
                                row.RelativeItem().AlignRight().Text($"₹{amount:N2}").FontSize(12);
                            });
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Text("Tax (0%):").FontSize(12);
                                row.RelativeItem().AlignRight().Text("₹0.00").FontSize(12);
                            });
                            col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Darken1);
                            col.Item().PaddingTop(5).Row(row =>
                            {
                                row.RelativeItem().Text("Total:").FontSize(14).Bold();
                                row.RelativeItem().AlignRight().Text($"₹{amount:N2}").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                            });
                        });

                        column.Item().PaddingTop(30).Column(col =>
                        {
                            col.Item().Text("Payment Information").FontSize(12).Bold().FontColor(Colors.Grey.Darken2);
                            col.Item().PaddingTop(5).Text("Payment Method: Online Payment").FontSize(10);
                            col.Item().Text("Status: Completed").FontSize(10).FontColor(Colors.Green.Medium);
                        });
                    });

                    page.Footer().AlignCenter().Text("Thank you for choosing ArtMart! Visit us at www.artmart.com").FontSize(10).FontColor(Colors.Grey.Darken1);
                });
            }).GeneratePdf();
        }

        public static byte[] GenerateReceiptPdf(ReceiptPdfDto dto)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);

                    page.Header().Height(120).Background(Colors.Green.Medium).Padding(20).Row(row =>
                    {
                        row.RelativeItem().Column(column =>
                        {
                            column.Item().Text("ARTMART").FontSize(32).FontColor(Colors.White).Bold();
                            column.Item().Text("Payment Receipt").FontSize(16).FontColor(Colors.White);
                        });

                        row.RelativeItem().Column(column =>
                        {
                            column.Item().AlignRight().Text("RECEIPT").FontSize(28).FontColor(Colors.White).Bold();
                            column.Item().AlignRight().Text($"#{dto.ReceiptNumber}").FontSize(18).FontColor(Colors.White);
                        });
                    });

                    page.Content().PaddingVertical(30).Column(column =>
                    {
                        // Receipt Header
                        column.Item().Background(Colors.Green.Lighten4).Padding(20).Row(row =>
                        {
                            row.RelativeItem().Text("✅ PAYMENT COMPLETED").FontSize(20).Bold().FontColor(Colors.Green.Darken2);
                            row.RelativeItem().AlignRight().Text($"Date: {(dto.TransactionDate ?? DateTime.UtcNow):MMM dd, yyyy HH:mm} UTC").FontSize(12);
                        });

                        column.Item().PaddingVertical(20).LineHorizontal(2).LineColor(Colors.Green.Medium);

                        // Customer and Transaction Details
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Buyer Information:").FontSize(14).Bold().FontColor(Colors.Grey.Darken2);
                                col.Item().PaddingTop(8).Text($"Name: {dto.CustomerName}").FontSize(12);
                                if (!string.IsNullOrEmpty(dto.BuyerEmail))
                                    col.Item().Text($"Email: {dto.BuyerEmail}").FontSize(11).FontColor(Colors.Grey.Darken1);
                                col.Item().PaddingTop(5).Text($"Transaction ID: {dto.TransactionId}").FontSize(10).FontColor(Colors.Grey.Medium);
                                col.Item().Text($"Reference: {dto.TransactionReference}").FontSize(10).FontColor(Colors.Grey.Medium);
                            });

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().AlignRight().Text("Seller Information:").FontSize(14).Bold().FontColor(Colors.Grey.Darken2);
                                col.Item().AlignRight().PaddingTop(8).Text($"Artist: {dto.ArtistName ?? "N/A"}").FontSize(12);
                                if (!string.IsNullOrEmpty(dto.SellerEmail))
                                    col.Item().AlignRight().Text($"Email: {dto.SellerEmail}").FontSize(11).FontColor(Colors.Grey.Darken1);
                                col.Item().AlignRight().PaddingTop(5).Text($"Artwork ID: {dto.ArtworkId}").FontSize(10).FontColor(Colors.Grey.Medium);
                            });
                        });

                        column.Item().PaddingVertical(30).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Payment Summary
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Green.Lighten3).Padding(12).Text("Description").Bold().FontSize(12);
                                header.Cell().Background(Colors.Green.Lighten3).Padding(12).AlignCenter().Text("Qty").Bold().FontSize(12);
                                header.Cell().Background(Colors.Green.Lighten3).Padding(12).AlignRight().Text("Price").Bold().FontSize(12);
                                header.Cell().Background(Colors.Green.Lighten3).Padding(12).AlignRight().Text("Total").Bold().FontSize(12);
                            });

                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Row(cellRow =>
                            {
                                if (!string.IsNullOrEmpty(dto.ArtworkThumbnail))
                                {
                                    var imageBytes = Convert.FromBase64String(dto.ArtworkThumbnail);
                                    cellRow.ConstantItem(60).Image(imageBytes).FitArea();
                                    cellRow.RelativeItem().PaddingLeft(10).Column(col =>
                                    {
                                        col.Item().Text("Artwork Purchase").FontSize(14).Bold();
                                        col.Item().Text(dto.ArtworkTitle).FontSize(11).FontColor(Colors.Grey.Darken1);
                                        col.Item().Text("Auction Winner").FontSize(10).FontColor(Colors.Grey.Medium);
                                    });
                                }
                                else
                                {
                                    cellRow.RelativeItem().Column(col =>
                                    {
                                        col.Item().Text("Artwork Purchase").FontSize(14).Bold();
                                        col.Item().Text(dto.ArtworkTitle).FontSize(11).FontColor(Colors.Grey.Darken1);
                                        col.Item().Text("Auction Winner").FontSize(10).FontColor(Colors.Grey.Medium);
                                    });
                                }
                            });
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(12).AlignCenter().Text("1").FontSize(12);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(12).AlignRight().Text($"₹{dto.Amount:N2}").FontSize(12);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(12).AlignRight().Text($"₹{dto.Amount:N2}").FontSize(14).Bold().FontColor(Colors.Green.Darken2);
                        });

                        // Total Section
                        column.Item().PaddingTop(30).AlignRight().Column(col =>
                        {
                            col.Item().Background(Colors.Green.Lighten4).Padding(20).Column(totalCol =>
                            {
                                totalCol.Item().Row(row =>
                                {
                                    row.RelativeItem().Text("Subtotal:").FontSize(14);
                                    row.RelativeItem().AlignRight().Text($"₹{dto.Amount:N2}").FontSize(14);
                                });
                                totalCol.Item().Row(row =>
                                {
                                    row.RelativeItem().Text("Processing Fee:").FontSize(14);
                                    row.RelativeItem().AlignRight().Text("₹0.00").FontSize(14);
                                });
                                totalCol.Item().PaddingTop(8).LineHorizontal(2).LineColor(Colors.Green.Medium);
                                totalCol.Item().PaddingTop(8).Row(row =>
                                {
                                    row.RelativeItem().Text("TOTAL PAID:").FontSize(18).Bold().FontColor(Colors.Green.Darken2);
                                    row.RelativeItem().AlignRight().Text($"₹{dto.Amount:N2}").FontSize(18).Bold().FontColor(Colors.Green.Darken2);
                                });
                            });
                        });

                        // Payment Method and Status
                        column.Item().PaddingTop(40).Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Payment Information").FontSize(14).Bold().FontColor(Colors.Grey.Darken2);
                                col.Item().PaddingTop(8).Text("Method: Secure Online Payment").FontSize(11);
                                col.Item().Text("Gateway: ArtMart Payment System").FontSize(11);
                            });

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().AlignRight().Text("Transaction Status").FontSize(14).Bold().FontColor(Colors.Grey.Darken2);
                                col.Item().AlignRight().PaddingTop(8).Text("✅ COMPLETED").FontSize(12).Bold().FontColor(Colors.Green.Darken2);
                                col.Item().AlignRight().Text("Verified & Processed").FontSize(11).FontColor(Colors.Green.Medium);
                            });
                        });

                        // Watermark
                        column.Item().PaddingTop(30).AlignCenter().Column(col =>
                        {
                            col.Item().Text("OFFICIAL RECEIPT").FontSize(40).FontColor(Colors.Green.Lighten3).Bold();
                            col.Item().Text("✓ VERIFIED & AUTHENTICATED").FontSize(12).FontColor(Colors.Green.Lighten2).Bold();
                        });
                    });

                    page.Footer().AlignCenter().Column(col =>
                    {
                        col.Item().Text("Thank you for your purchase! This receipt serves as proof of payment.").FontSize(11).FontColor(Colors.Grey.Darken1);
                        col.Item().Text("ArtMart - Where Art Meets Passion | support@artmart.com").FontSize(10).FontColor(Colors.Grey.Medium);
                    });
                });
            }).GeneratePdf();
        }

        public static byte[] GeneratePaymentReceiptPdf(PaymentReceiptDto dto)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);

                    page.Header().Height(120).Background(Colors.Blue.Medium).Padding(20).Row(row =>
                    {
                        row.RelativeItem().Column(column =>
                        {
                            column.Item().Text("ARTMART").FontSize(32).FontColor(Colors.White).Bold();
                            column.Item().Text("Payment Receipt").FontSize(16).FontColor(Colors.White);
                        });

                        row.RelativeItem().Column(column =>
                        {
                            column.Item().AlignRight().Text("RECEIPT").FontSize(28).FontColor(Colors.White).Bold();
                            column.Item().AlignRight().Text($"#{dto.InvoiceNumber}").FontSize(18).FontColor(Colors.White);
                        });
                    });

                    page.Content().PaddingVertical(30).Column(column =>
                    {
                        column.Item().Background(Colors.Blue.Lighten4).Padding(20).Row(row =>
                        {
                            row.RelativeItem().Text("✅ PAYMENT SUCCESSFUL").FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                            row.RelativeItem().AlignRight().Text($"Date: {dto.PaymentDate:MMM dd, yyyy HH:mm} UTC").FontSize(12);
                        });

                        column.Item().PaddingVertical(20).LineHorizontal(2).LineColor(Colors.Blue.Medium);

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Buyer Information:").FontSize(14).Bold().FontColor(Colors.Grey.Darken2);
                                col.Item().PaddingTop(8).Text($"Name: {dto.BuyerName}").FontSize(12);
                                col.Item().Text($"Email: {dto.BuyerEmail}").FontSize(11).FontColor(Colors.Grey.Darken1);
                                col.Item().PaddingTop(5).Text($"Transaction ID: {dto.TransactionId}").FontSize(10).FontColor(Colors.Grey.Medium);
                                col.Item().Text($"Reference: {dto.TransactionReference}").FontSize(10).FontColor(Colors.Grey.Medium);
                            });

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().AlignRight().Text("Seller Information:").FontSize(14).Bold().FontColor(Colors.Grey.Darken2);
                                col.Item().AlignRight().PaddingTop(8).Text($"Artist: {dto.SellerName}").FontSize(12);
                                col.Item().AlignRight().Text($"Email: {dto.SellerEmail}").FontSize(11).FontColor(Colors.Grey.Darken1);
                                col.Item().AlignRight().PaddingTop(5).Text($"Artwork ID: {dto.ArtworkId}").FontSize(10).FontColor(Colors.Grey.Medium);
                            });
                        });

                        column.Item().PaddingVertical(30).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Blue.Lighten3).Padding(12).Text("Description").Bold().FontSize(12);
                                header.Cell().Background(Colors.Blue.Lighten3).Padding(12).AlignCenter().Text("Qty").Bold().FontSize(12);
                                header.Cell().Background(Colors.Blue.Lighten3).Padding(12).AlignRight().Text("Price").Bold().FontSize(12);
                                header.Cell().Background(Colors.Blue.Lighten3).Padding(12).AlignRight().Text("Total").Bold().FontSize(12);
                            });

                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Row(cellRow =>
                            {
                                if (!string.IsNullOrEmpty(dto.ArtworkImage))
                                {
                                    var imageBytes = Convert.FromBase64String(dto.ArtworkImage);
                                    cellRow.ConstantItem(60).Image(imageBytes).FitArea();
                                    cellRow.RelativeItem().PaddingLeft(10).Column(col =>
                                    {
                                        col.Item().Text("Artwork Purchase").FontSize(14).Bold();
                                        col.Item().Text(dto.ArtworkTitle).FontSize(11).FontColor(Colors.Grey.Darken1);
                                        col.Item().Text("Auction Winner").FontSize(10).FontColor(Colors.Grey.Medium);
                                    });
                                }
                                else
                                {
                                    cellRow.RelativeItem().Column(col =>
                                    {
                                        col.Item().Text("Artwork Purchase").FontSize(14).Bold();
                                        col.Item().Text(dto.ArtworkTitle).FontSize(11).FontColor(Colors.Grey.Darken1);
                                        col.Item().Text("Auction Winner").FontSize(10).FontColor(Colors.Grey.Medium);
                                    });
                                }
                            });
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(12).AlignCenter().Text("1").FontSize(12);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(12).AlignRight().Text($"₹{dto.Amount:N2}").FontSize(12);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(12).AlignRight().Text($"₹{dto.Amount:N2}").FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
                        });

                        column.Item().PaddingTop(30).AlignRight().Column(col =>
                        {
                            col.Item().Background(Colors.Blue.Lighten4).Padding(20).Column(totalCol =>
                            {
                                totalCol.Item().Row(row =>
                                {
                                    row.RelativeItem().Text("Subtotal:").FontSize(14);
                                    row.RelativeItem().AlignRight().Text($"₹{dto.Amount:N2}").FontSize(14);
                                });
                                totalCol.Item().Row(row =>
                                {
                                    row.RelativeItem().Text("Processing Fee:").FontSize(14);
                                    row.RelativeItem().AlignRight().Text("₹0.00").FontSize(14);
                                });
                                totalCol.Item().PaddingTop(8).LineHorizontal(2).LineColor(Colors.Blue.Medium);
                                totalCol.Item().PaddingTop(8).Row(row =>
                                {
                                    row.RelativeItem().Text("TOTAL PAID:").FontSize(18).Bold().FontColor(Colors.Blue.Darken2);
                                    row.RelativeItem().AlignRight().Text($"₹{dto.Amount:N2}").FontSize(18).Bold().FontColor(Colors.Blue.Darken2);
                                });
                            });
                        });

                        column.Item().PaddingTop(40).Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Payment Information").FontSize(14).Bold().FontColor(Colors.Grey.Darken2);
                                col.Item().PaddingTop(8).Text($"Method: {dto.PaymentMethod}").FontSize(11);
                                col.Item().Text("Gateway: ArtMart Payment System").FontSize(11);
                            });

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().AlignRight().Text("Transaction Status").FontSize(14).Bold().FontColor(Colors.Grey.Darken2);
                                col.Item().AlignRight().PaddingTop(8).Text("✅ COMPLETED").FontSize(12).Bold().FontColor(Colors.Blue.Darken2);
                                col.Item().AlignRight().Text("Verified & Processed").FontSize(11).FontColor(Colors.Blue.Medium);
                            });
                        });

                        column.Item().PaddingTop(30).AlignCenter().Column(col =>
                        {
                            col.Item().Text("OFFICIAL RECEIPT").FontSize(40).FontColor(Colors.Blue.Lighten3).Bold();
                            col.Item().Text("✓ VERIFIED & AUTHENTICATED").FontSize(12).FontColor(Colors.Blue.Lighten2).Bold();
                        });
                    });

                    page.Footer().AlignCenter().Column(col =>
                    {
                        col.Item().Text("Thank you for your purchase! This receipt serves as proof of payment.").FontSize(11).FontColor(Colors.Grey.Darken1);
                        col.Item().Text("ArtMart - Where Art Meets Passion | support@artmart.com").FontSize(10).FontColor(Colors.Grey.Medium);
                    });
                });
            }).GeneratePdf();
        }

        public static async Task<string> SavePdfAsync(byte[] pdfBytes, string fileName, string savePath)
        {
            Directory.CreateDirectory(savePath);
            var filePath = Path.Combine(savePath, fileName);
            await File.WriteAllBytesAsync(filePath, pdfBytes);
            return filePath;
        }
    }
}