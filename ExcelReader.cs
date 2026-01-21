using System;
using System.Collections.Generic;
using System.IO;
using OfficeOpenXml;

namespace FishingShopFinal
{
    public class ExcelReader
    {
        public List<Product> ReadProductsFromExcel(string filePath)
        {
            var products = new List<Product>();

            FileInfo fileInfo = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                // Пропускаем заголовок (строка 1)
                for (int row = 2; row <= rowCount; row++)
                {
                    try
                    {
                        var product = new Product
                        {
                            Article = worksheet.Cells[row, 1].Text.Trim(),
                            Name = worksheet.Cells[row, 2].Text.Trim(),
                            Category = worksheet.Cells[row, 8].Text.Trim(),
                            Price = Convert.ToDecimal(worksheet.Cells[row, 4].Text),
                            Discount = Convert.ToInt32(worksheet.Cells[row, 9].Text),
                            Stock = Convert.ToInt32(worksheet.Cells[row, 10].Text),
                            Supplier = worksheet.Cells[row, 7].Text.Trim()
                        };

                        products.Add(product);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка в строке {row}: {ex.Message}");
                    }
                }
            }

            return products;
        }
    }
}