using BookWeb.Models.Models;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookWeb.Service.Service
{
    public class BookScanner
    {
        /*
            Questa classe si occupa di leggere il file Excel.

            La sua responsabilità è:
            - Aprire il file.
            - Leggere le righe.
            - Trasformare ogni riga in un oggetto Product.
            - Restituire una lista di prodotti.
            Non deve preoccuparsi di salvare i dati.
         */

      
        public List<Product> ScanExcel(string filePath)
        {
            List<Product> products = new List<Product>();

            using var workbook = new XLWorkbook(filePath);

            var worksheet = workbook.Worksheet("Products");

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                var product = new Product
                {
                    ISBN = row.Cell(1).GetString().Trim(),
                    Title = row.Cell(2).GetString().Trim(),
                    Description = row.Cell(3).GetString(),
                    Author = row.Cell(4).GetString(),
                    ListPrice = row.Cell(5).GetValue<double>(),
                    Price = row.Cell(6).GetValue<double>(),
                    Price50 = row.Cell(7).GetValue<double>(),
                    Price100 = row.Cell(8).GetValue<double>(),
                    CategoryId = row.Cell(9).GetValue<int>()
                };

                products.Add(product);
            }

            return products;
        }
    }
}
