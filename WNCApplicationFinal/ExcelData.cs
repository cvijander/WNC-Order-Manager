using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Text;

namespace WNCApplicationFinal
{
    internal class ExcelData
    {

        public static void ExportInExcel(List<Order> allOrders, string putanjaDoFajla)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Dnevno slanje");

                worksheet.Cell(1, 1).Value = "Redni broj";
                worksheet.Cell(1, 2).Value = "Datum";
                worksheet.Cell(1, 3).Value = "Ime i prezime";
                worksheet.Cell(1, 4).Value = "Ptt";
                worksheet.Cell(1, 5).Value = "Mesto";
                worksheet.Cell(1, 6).Value = "Ulica";
                worksheet.Cell(1, 7).Value = "Telefon";
                worksheet.Cell(1, 8).Value = "Da";
                worksheet.Cell(1, 9).Value = "Otkupnina";
                worksheet.Cell(1, 10).Value = "Ne";
                worksheet.Cell(1, 11).Value = "Broj kutija";
                worksheet.Cell(1, 12).Value = "Napomena";
                worksheet.Cell(1, 13).Value = "Lista artikala";
                worksheet.Cell(1, 14).Value = "Prazno polje";
                worksheet.Cell(1, 15).Value = "WNC Broj";

                int red = 2;
                int redniBroj = 1;

                foreach (var order in allOrders)
                {
                    worksheet.Cell(red, 1).Value = redniBroj;
                    worksheet.Cell(red, 2).Value = order.OrderDate.ToString("dd.MM.yyyy");
                    worksheet.Cell(red, 3).Value = order.Customer.FirstLastName;
                    worksheet.Cell(red, 4).Value = order.Customer.PostalTNumber;
                    worksheet.Cell(red, 5).Value = order.Customer.City;
                    worksheet.Cell(red, 6).Value = order.Customer.Address;
                    worksheet.Cell(red, 7).Value = order.Customer.PhoneNumber;

                    worksheet.Cell(red, 8).Value = "da";

                    int ukupnaSuma = order.OrderItems.Sum(item => item.TotalItemPrice);
                    if (ukupnaSuma < 2900)
                    {
                        ukupnaSuma += 330;
                    }
                    worksheet.Cell(red, 9).Value = ukupnaSuma;

                    worksheet.Cell(red, 10).Value = "ne";
                    worksheet.Cell(red, 11).Value = "1";
                    worksheet.Cell(red, 12).Value = order.Tip;

                    var allOrederItemsInOneCell = string.Join("  ", order.OrderItems.Select(art => $"{art.Name}  EAN: {art.Eancode}   mesto pakovanja: {art.PackagingPlace}   kolicina: {art.Quantity}  cena: {art.PricePerPiece} \n\n"));
                    worksheet.Cell(red, 13).Value = allOrederItemsInOneCell;

                    worksheet.Cell(red, 13).Style.Alignment.SetWrapText(true);

                    worksheet.Cell(red, 15).Value = order.WNCNumber;

                    int numberOfItems = order.OrderItems.Count;
                    int izracunataVisinaCelije = 40 + (numberOfItems * 25);

                    worksheet.Row(red).Height = Math.Max(80, izracunataVisinaCelije);
                    

                    red++;
                    redniBroj++;


                }
                var allTable = worksheet.RangeUsed();

                allTable.Style.Font.FontName = "Calibri";
                allTable.Style.Font.FontSize = 16;
                allTable.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                allTable.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                allTable.Style.Alignment.WrapText = true;

                worksheet.Columns().AdjustToContents();
                worksheet.Column(12).Width = 25;


                workbook.SaveAs(putanjaDoFajla);
            }
        }
    }
}
