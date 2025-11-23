using MiniERP.Models;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Grid;
using Syncfusion.Pdf;
using System.Data;

namespace MiniERP.Services
{
    public class FileServices
    {
        public static void GenerateQuotationPDF(Quotations quotation, Customers customer)
        {
            UserConfig userConfig = UserConfig.LoadConfig(System.IO.Path.Combine(Application.StartupPath, "userConfig.json"));

            //Create a new PDF document.
            PdfDocument doc = new PdfDocument();
            //Add a page to the document.
            PdfPage page = doc.Pages.Add();
            PdfGraphics graphics = page.Graphics;
            SizeF pageSize = page.GetClientSize();

            // 定义字体
            PdfFont regularFont = new PdfTrueTypeFont(new Font("Arial", 9));
            PdfFont gridFont = new PdfTrueTypeFont(new Font("Arial", 10));
            PdfFont footerBoldFont = new PdfTrueTypeFont(new Font("Arial", 9, FontStyle.Bold));
            PdfFont font10Bold = new PdfTrueTypeFont(new Font("Arial", 10, FontStyle.Bold));
            PdfFont companyNameBoldFont = new PdfTrueTypeFont(new Font("Arial", 12, FontStyle.Bold));
            PdfFont titleBoldFont = new PdfTrueTypeFont(new Font("Arial", 26, FontStyle.Bold));
            PdfFont headerBoldFont = new PdfTrueTypeFont(new Font("Arial", 14, FontStyle.Bold));
            PdfFont headerItalicFont = new PdfTrueTypeFont(new Font("Arial", 9, FontStyle.Italic));

            // 定义线条颜色
            PdfPen blackPen = new PdfPen(Color.Black, 0.5f);  // 创建黑色底部边框



            // Header
            RectangleF bounds = new RectangleF(0, 0, pageSize.Width, 70);
            PdfPageTemplateElement header = new PdfPageTemplateElement(bounds);
            PdfImage logoImage = new PdfBitmap(@"logo.png");
            header.Graphics.DrawImage(logoImage, new PointF(0, 0), new SizeF(162, 36));
            header.Graphics.DrawLine(new PdfPen(Color.Black, 0.5f), new PointF(0, 50), new PointF(pageSize.Width, 50));  // 分割线
            string companyNameHeader = "Forlinx Embedded Technology Co., Ltd";
            string companySlogan = "Trusted Designer & Manufacturer of System on Module";

            PdfBrush brush = PdfBrushes.Black;

            PdfStringFormat rightAlign = new PdfStringFormat(PdfTextAlignment.Right);
            PdfStringFormat leftAlign = new PdfStringFormat(PdfTextAlignment.Left);


            header.Graphics.DrawString(companyNameHeader, headerBoldFont, brush, new RectangleF(0, 0, pageSize.Width, 20), rightAlign);
            header.Graphics.DrawString(companySlogan, headerItalicFont, brush, new RectangleF(0, 20, pageSize.Width, 20), rightAlign);
            doc.Template.Top = header;

            // Footer
            PdfPageTemplateElement footer = new PdfPageTemplateElement(bounds);
            footer.Graphics.DrawLine(new PdfPen(Color.Black, 0.5f), new PointF(0, 0), new PointF(pageSize.Width, 0));
            string companyNameFooter = "Baoding Forlinx Embedded Technology Co., Ltd";
            string companyAddress = "2699 Xiangyang North Street\n" + "071000, Baoding\n" + "China";
            string bankInfoTitle = "Bank Name:\nBank Address:\nBank Account:\nSwift Code";
            string bankInfoDetails = "China Construction Bank\n" +
                                     "345 Longxing West Rd, Baoding, China\n" +
                                     "1301 4800 8002 2010 0241\n" +
                                     "PCBCCNBJ";
            footer.Graphics.DrawString(companyNameFooter, footerBoldFont, brush, new PointF(0, 10)); // 公司名称加粗
            footer.Graphics.DrawString(companyAddress, regularFont, brush, new PointF(0, 20)); // 地址普通字体
            footer.Graphics.DrawString(bankInfoTitle, footerBoldFont, brush, new PointF(pageSize.Width / 2, 10), leftAlign);
            footer.Graphics.DrawString(bankInfoDetails, regularFont, brush, new PointF(pageSize.Width / 2 + 70, 10));

            // 绘制页码占位符（居中）
            PdfPageNumberField pageNumber = new PdfPageNumberField(regularFont, brush);
            PdfPageCountField pageCount = new PdfPageCountField(regularFont, brush);
            PdfCompositeField compositeField = new PdfCompositeField(
                regularFont, brush, "Page {0} of {1}", pageNumber, pageCount);
            compositeField.Bounds = new RectangleF(0, 60, pageSize.Width, 20);
            compositeField.StringFormat = new PdfStringFormat(PdfTextAlignment.Center);
            compositeField.Draw(footer.Graphics);
            doc.Template.Bottom = footer;

            // Customer Info
            var customerAddress = customer.Street + "\n" + customer.PostalCode + " " + customer.City + "\n" + customer.Country;

            page.Graphics.DrawString("Quotation", titleBoldFont, brush, new PointF(390, 60));
            page.Graphics.DrawString(customer.CompanyName, companyNameBoldFont, brush, new PointF(10, 90)); // 
            page.Graphics.DrawString(customer.ContactTitle + customer.Conatct, regularFont, brush, new PointF(10, 110));
            page.Graphics.DrawString(customerAddress, regularFont, brush, new PointF(10, 120));

            // Contact Info & Terms
            string infoTitle =
                "Date\n" +
                "Contact\n" +
                "Email\n" +
                "Phone\n" +
                "Payment Term\n" +
                "Delivery Term\n" +
                "Lead Time\n" +
                "Valid Till";

            string infoData =
                (DateTime.TryParse(quotation.Created, out var createdDate) ? createdDate.ToString("MM.dd.yyyy") : " ") + "\n" +
                userConfig.UserName + "\n" +
                userConfig.UserEmail + "\n" +
                userConfig.UserPhone + "\n" +
                quotation.PaymentTerm + "\n" +
                quotation.DeliveryTerm + "\n" +
                quotation.DeliveryTime + "\n" +
                (DateTime.TryParse(quotation.Validity, out var validity) ? validity.ToString("MM.dd.yyyy") : " ");

            page.Graphics.DrawString(infoTitle, footerBoldFont, brush, new PointF(320, 100), leftAlign);
            page.Graphics.DrawString(infoData, regularFont, brush, new PointF(390, 100), leftAlign);
            page.Graphics.DrawString("Quotation No.: " + quotation.QuotationId, font10Bold, brush, new PointF(5, 210));

            // Quotation Items
            PdfGridCellStyle cellStyle = new PdfGridCellStyle();
            cellStyle.Font = gridFont;
            PdfGrid pdfGrid = new PdfGrid();
            pdfGrid.Style.Font = gridFont;
            DataTable dt = new DataTable();
            dt.Columns.Add("Item");
            dt.Columns.Add("Product");
            dt.Columns.Add("Unit Price USD");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Unit");
            dt.Columns.Add("Amount");

            decimal totalAmount = 0;

            foreach (var item in quotation.QuotationItems)
            {
                // 检查 item.Article.Name_EN 是否为 null，如果是则使用 item.Article.Name
                string articleName = (item.ArticleId == 0) ? item.Name : item.Article.Name_EN;

                dt.Rows.Add(new object[] { item.ItemNo, articleName, item.Price.ToString("C2"), item.Quantity, item.Unit, item.Amount.ToString("C2") });
                dt.Rows.Add(new object[] { "", item.Description_EN, "", "", "", "" });
                dt.Rows.Add(new object[] { });
                dt.Rows.Add(new object[] { });

                totalAmount += item.Amount;
            }

            dt.Rows.Add(new object[] { "", "", "", "", "", totalAmount.ToString("C2") });
            pdfGrid.DataSource = dt;

            // 设置列宽
            pdfGrid.Columns[0].Width = pageSize.Width / 15;
            pdfGrid.Columns[1].Width = pageSize.Width / 2 - 50;
            pdfGrid.Columns[2].Width = pageSize.Width / 7;
            pdfGrid.Columns[3].Width = pageSize.Width / 9;
            pdfGrid.Columns[4].Width = pageSize.Width / 9;
            pdfGrid.Columns[5].Width = pageSize.Width / 7;

            //Create and customize the string formats.
            PdfStringFormat leftBottomAlign = new PdfStringFormat();
            leftBottomAlign.Alignment = PdfTextAlignment.Left;
            leftBottomAlign.LineAlignment = PdfVerticalAlignment.Bottom;

            PdfStringFormat middleBottomAlign = new PdfStringFormat();
            middleBottomAlign.Alignment = PdfTextAlignment.Center;
            middleBottomAlign.LineAlignment = PdfVerticalAlignment.Bottom;

            PdfStringFormat rightBottomAlign = new PdfStringFormat();
            rightBottomAlign.Alignment = PdfTextAlignment.Right;
            rightBottomAlign.LineAlignment = PdfVerticalAlignment.Bottom;

            //设置单元格对齐方式
            pdfGrid.Columns[0].Format = middleBottomAlign;
            pdfGrid.Columns[1].Format = leftBottomAlign;
            pdfGrid.Columns[2].Format = rightBottomAlign;
            pdfGrid.Columns[3].Format = rightBottomAlign;
            pdfGrid.Columns[4].Format = middleBottomAlign;
            pdfGrid.Columns[5].Format = rightBottomAlign;

            // 遍历每一行
            for (int i = 0; i < pdfGrid.Rows.Count; i++)
            {
                // 检查第一列（Item 列）是否有数据
                if (!string.IsNullOrEmpty(pdfGrid.Rows[i].Cells[0].Value?.ToString()))
                {
                    // 给这一行的 Product 列（Cells[1]）加粗
                    var productCell = pdfGrid.Rows[i].Cells[1];  // 获取 Product 列的单元格
                    productCell.Style.Font = new PdfTrueTypeFont(new Font("Arial", 10, FontStyle.Bold));
                }
            }

            cellStyle.Borders.All = new PdfPen(Color.Transparent);  // 设置所有边框为透明

            for (int i = 0; i < pdfGrid.Rows.Count; i++)
            {
                PdfGridRow row = pdfGrid.Rows[i];

                foreach (PdfGridCell cell in row.Cells)
                {
                    // 将透明边框应用到每个单元格
                    cell.Style.Borders.All = new PdfPen(Color.Transparent);
                }
            }

            // 配置标题行的边框和样式
            PdfGridCellStyle headerStyle = new PdfGridCellStyle();
            headerStyle.Borders.All = new PdfPen(Color.Transparent);  // 设置透明边框
            headerStyle.Font = new PdfTrueTypeFont(new Font("Arial", 10, FontStyle.Bold));  // 可以设置标题行的字体加粗

            // 通过 Headers 配置标题行样式
            for (int i = 0; i < pdfGrid.Headers.Count; i++)
            {
                foreach (PdfGridCell cell in pdfGrid.Headers[i].Cells)
                {
                    cell.Style = headerStyle;
                }
            }

            // 为第一行和最后一行设置底部边框
            PdfGridRow firstRow = pdfGrid.Rows[0];
            foreach (PdfGridCell cell in firstRow.Cells)
            {
                cell.Style.Borders.Top = blackPen;  // 设置第一行的底部边框
            }

            PdfGridRow lastRow = pdfGrid.Rows[pdfGrid.Rows.Count - 2];
            foreach (PdfGridCell cell in lastRow.Cells)
            {
                cell.Style.Borders.Bottom = blackPen;  // 设置最后一行的底部边框
            }

            PdfStringFormat rightMiddleAlign = new PdfStringFormat();
            rightMiddleAlign.Alignment = PdfTextAlignment.Right;
            rightMiddleAlign.LineAlignment = PdfVerticalAlignment.Middle;

            // 合并 "Total Amount" 的单元格，跨越 "Item", "Price(USD)", "Quantity", "Unit", 和 "Amount" 列
            PdfGridRow totalRow = pdfGrid.Rows[pdfGrid.Rows.Count - 1];  // 获取总金额的行
            totalRow.Cells[3].Value = "Total Amount:";  // 填充总金额描述
            totalRow.Cells[3].ColumnSpan = 2;  // 合并从 "Product" 到 "Amount" 这五个单元格
            totalRow.Cells[3].Style.StringFormat = rightMiddleAlign;
            totalRow.Cells[4].Style.StringFormat = rightMiddleAlign;
            totalRow.Cells[5].Style.StringFormat = rightMiddleAlign;

            // 设置 "Total Amount" 和金额的底部边框
            totalRow.Cells[3].Style.Borders.Bottom = blackPen;  // 设置底部边框
            totalRow.Cells[4].Style.Borders.Bottom = blackPen;  // 设置底部边框
            totalRow.Cells[5].Style.Borders.Bottom = blackPen;  // 设置底部边框

            totalRow.Cells[3].Style.Font = new PdfTrueTypeFont(new Font("Arial", 10, FontStyle.Bold));
            totalRow.Cells[4].Style.Font = new PdfTrueTypeFont(new Font("Arial", 10, FontStyle.Bold));
            totalRow.Cells[5].Style.Font = new PdfTrueTypeFont(new Font("Arial", 10, FontStyle.Bold));

            pdfGrid.Draw(page, new PointF(0, 230));

            //Save the document.
            doc.Save("Output.pdf");
            //Close the document.
            doc.Close(true);
        }
    }
}
