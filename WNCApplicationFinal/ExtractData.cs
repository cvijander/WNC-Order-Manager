using System;
using System.Collections.Generic;
using System.Text;

namespace WNCApplicationFinal
{
    internal class ExtractData
    {
        public static Customer ExtractCustomerData(string[] allLines)
        {
            string fullName = "";
            string address = "";
            string city = "";
            string postalCode = "";
            string phoneNumber = "";
            string email = "";
            int iInformacijeOKupcu = 0;
            int iInformacijeOProdavcu = 0;



            for (int indexOfPosition = 0; indexOfPosition < allLines.Length; indexOfPosition++)
            {
                string currentLine = allLines[indexOfPosition].Trim();
                if (currentLine.Contains("Informacije o kupcu:"))
                {
                    iInformacijeOKupcu = indexOfPosition;
                }
                if (currentLine.Contains("Informacije o prodavcu:"))
                {
                    iInformacijeOProdavcu = indexOfPosition;
                    break;

                }

            }



            for (int i = iInformacijeOKupcu; i < iInformacijeOProdavcu; i++)
            {
                string currentLine = allLines[i].Trim();


                // 1. STANDARDNI KUPCI (Fizička lica)
                if (currentLine.Contains("Ime i Prezime:"))
                {
                    fullName = currentLine.Replace("Ime i Prezime:", "").Trim();



                    if (string.IsNullOrEmpty(fullName) && (i + 1) < allLines.Length)
                    {
                        fullName = allLines[i + 1].Trim();
                    }
                }

                // 2. FIRME (B2B) - Ovo je ono što nam je falilo!
                if (currentLine.Contains("Firma i PIB:"))
                {
                    string firmaIPib = currentLine.Replace("Firma i PIB:", "").Trim();

                    if (string.IsNullOrEmpty(firmaIPib) && (i + 1) < allLines.Length)
                    {
                        firmaIPib = allLines[i + 1].Trim();
                    }
                    // Dodajemo prefiks da bi glavni program znao da je ovo firma
                    fullName = "FIRMA: " + firmaIPib;
                }



                if (currentLine.Contains("Adresa:"))
                {
                    address = currentLine.Replace("Adresa:", "").Trim();

                    if (string.IsNullOrEmpty(address) && (i + 1) < allLines.Length)
                    {
                        address = allLines[i + 1].Trim();
                    }
                }

                if (currentLine.Contains("Mesto:"))
                {
                    city = currentLine.Replace("Mesto:", "").Trim();

                    if (string.IsNullOrEmpty(city) && (i + 1) < allLines.Length)
                    {
                        city = allLines[i + 1].Trim();
                    }
                }

                if (currentLine.Contains("Postanski broj:") || currentLine.Contains("Poštanski broj:"))
                {
                    postalCode = currentLine.Replace("Poštanski broj:", "").Replace("Postanski broj:", "").Trim();

                    if (string.IsNullOrEmpty(postalCode) && (i + 1) < allLines.Length)
                    {
                        postalCode = allLines[i + 1].Trim();
                    }
                }

                if (currentLine.Contains("E-mail"))
                {
                    email = currentLine.Replace("E-mail:", "").Trim();

                    if (string.IsNullOrEmpty(email) && (i + 1) < allLines.Length)
                    {
                        email = allLines[i + 1].Trim();
                    }
                }

                if (currentLine.Contains("Telefon:"))
                {
                    string rawPhone = currentLine.Replace("Telefon:", "").Trim();


                    if (string.IsNullOrEmpty(rawPhone) && (i + 1) < allLines.Length)
                    {
                        rawPhone = allLines[i + 1].Trim();
                    }
                    phoneNumber = FormatPhoneNumber("Telefon:" + rawPhone);

                }

            }


            return new Customer(fullName, address, city, postalCode, phoneNumber, email);
        }

        public static string FormatPhoneNumber(string rowTextPhoneFromWNC)
        {
            string phoneNumber = rowTextPhoneFromWNC.Replace("Telefon:", "").Trim();
            if (phoneNumber.Contains("+381"))
            {
                phoneNumber = phoneNumber.Replace("+381", "0");
            }
            else if (phoneNumber.Contains("381"))
            {
                phoneNumber = phoneNumber.Replace("381", "0");
            }

            if (phoneNumber.Length >= 3 && !phoneNumber.Contains("/"))
            {
                return phoneNumber.Substring(0, 3) + "/" + phoneNumber.Substring(3);
            }

            return phoneNumber;
        }

        public static List<OrderItem> ExtractOrderItemsData(string[] allLines)
        {
            List<OrderItem> allItems = new List<OrderItem>();


            string name = "";
            string eanCode = "";
            string packagingPlace = "";
            string pricePerItemString = "";
            int pricePerItem = 0;
            string quantityString = "";
            int quantity = 0;

            int iPocetakArtikala = 0;
            int iUkupno = 0;


            for (int indexOfPosition = 0; indexOfPosition < allLines.Length; indexOfPosition++)
            {
                string currentLine = allLines[indexOfPosition].Trim();
                if (currentLine.Contains("Ukupna cena:"))
                {
                    iPocetakArtikala = indexOfPosition + 1;
                }
                if (currentLine.StartsWith("Ukupno:"))
                {
                    iUkupno = indexOfPosition;
                    break;

                }
            }

            if (iPocetakArtikala > 0 && iUkupno > iPocetakArtikala)
            {
                for (int i = iPocetakArtikala; i < iUkupno; i += 6)
                {
                    if ((i + 3) < iUkupno)
                    {

                        name = allLines[i].Trim();
                        eanCode = allLines[i + 1].Trim();

                        if (allLines[i+2].Contains("din."))
                        {
                            packagingPlace = "";
                            pricePerItemString = allLines[i + 2].Trim();
                            quantityString = allLines[i + 3].Trim();

                            i = i - 1;
                        }
                        else
                        {
                            packagingPlace = allLines[i + 2].Trim();
                            pricePerItemString = allLines[i + 3].Trim();
                            quantityString = allLines[i + 4].Trim();
                        }
                       


                        pricePerItem = ConvertStringNumberToInt(pricePerItemString);
                        pricePerItem = ArrangeThePrice(pricePerItem);

                        quantity = int.Parse(quantityString);

                        OrderItem o1 = new OrderItem(name, eanCode, packagingPlace, pricePerItem, quantity);
                        allItems.Add(o1);
                    }
                }


            }
            return allItems;
        }

        public static int ArrangeThePrice(int sirovaCena)

        {

            if (sirovaCena % 10 == 0)

            {

                return sirovaCena;

            }

            if (sirovaCena % 10 == 1)

            {

                return sirovaCena - 1;

            }

            if (sirovaCena % 10 == 2)

            {

                return sirovaCena - 2;

            }

            if (sirovaCena % 10 == 3)

            {

                return sirovaCena - 3;

            }

            if (sirovaCena % 10 == 4)

            {

                return sirovaCena - 4;

            }



            if (sirovaCena % 10 == 5)

            {

                return sirovaCena + 5;

            }

            if (sirovaCena % 10 == 6)

            {

                return sirovaCena + 4;

            }

            if (sirovaCena % 10 == 7)

            {

                return sirovaCena + 3;

            }

            if (sirovaCena % 10 == 8)

            {

                return sirovaCena + 2;

            }

            if (sirovaCena % 10 == 9)

            {

                return sirovaCena + 1;

            }

            return sirovaCena;

        }

        public static int ConvertStringNumberToInt(string stringNumber)
        {
            string cenaPoKomaduFiltered = stringNumber.Replace(" din.", "").Replace(".", "").Trim();
            int cenaKomad = int.Parse(cenaPoKomaduFiltered);
            return cenaKomad;
        }

        public static string CirilicaULatinicu(string tekst)
        {
            if (string.IsNullOrEmpty(tekst)) return tekst;

            var mapiranje = new Dictionary<char, string>
    {
       {'а', "a"}, {'б', "b"}, {'в', "v"}, {'г', "g"}, {'д', "d"}, {'ђ', "đ"},
       {'е', "e"}, {'ж', "ž"}, {'з', "z"}, {'и', "i"}, {'ј', "j"}, {'к', "k"},
       {'л', "l"}, {'љ', "lj"}, {'м', "m"}, {'н', "n"}, {'њ', "nj"}, {'о', "o"},
       {'п', "p"}, {'р', "r"}, {'с', "s"}, {'т', "t"}, {'ћ', "ć"}, {'у', "u"},
       {'ф', "f"}, {'х', "h"}, {'ц', "c"}, {'ч', "č"}, {'џ', "dž"}, {'ш', "š"},

        // Velika slova
        {'А', "A"}, {'Б', "B"}, {'В', "V"}, {'Г', "G"}, {'Д', "D"}, {'Ђ', "Đ"},
        {'Е', "E"}, {'Ж', "Ž"}, {'З', "Z"}, {'И', "I"}, {'Ј', "J"}, {'К', "K"},
        {'Л', "L"}, {'Љ', "Lj"}, {'М', "M"}, {'Н', "N"}, {'Њ', "Nj"}, {'О', "O"},
        {'П', "P"}, {'Р', "R"}, {'С', "S"}, {'Т', "T"}, {'Ћ', "Ć"}, {'У', "U"},
        {'Ф', "F"}, {'Х', "H"}, {'Ц', "C"}, {'Ч', "Č"}, {'Џ', "Dž"}, {'Ш', "Š"}
     };

            string rezultat = "";
            foreach (char c in tekst)
            {
                if (mapiranje.ContainsKey(c))
                {
                    rezultat += mapiranje[c];

                }
                else
                {
                    rezultat += c;
                }
            }
            return rezultat;


        }

        public static string ProveriGreskuUPakovanju(string nazivArtikla, int kolicina)
        {
            string naziv = nazivArtikla.ToLower();
            int velicinaPakovanja = 1;

            if (naziv.Contains("pak2")) velicinaPakovanja = 2;
            else if (naziv.Contains("pak4")) velicinaPakovanja = 4;
            else if (naziv.Contains("pak6")) velicinaPakovanja = 6;
            else if (naziv.Contains("pak8")) velicinaPakovanja = 8;
            else if (naziv.Contains("pak10")) velicinaPakovanja = 10;

            if (velicinaPakovanja > 1)
            {
                if (kolicina % velicinaPakovanja != 0)
                {
                    return $"[LOGISTIKA] Artikal se prodaje kao PAKOVANJE OD {velicinaPakovanja} kom, a kupac je poručio {kolicina} kom!(Nije deljivo)";
                }
            }

            return null;
        }


        public static Order ExtractWNCOrder(string[] allLines, Customer customer, List<OrderItem> orderedItems)
        {
            string wncNumber = "";

            string orderDateString = "";

            DateTime orderDate;



            string delivery = "";

            string payingWay = "";

            string tip = "";

            int iPocetakNarudzbine = 0;
            int iPodaciOKupcu = 0;


            for (int indexOfPosition = 0; indexOfPosition < allLines.Length; indexOfPosition++)
            {
                string currentLine = allLines[indexOfPosition].Trim();
                if (currentLine.Contains("Informacije o narudzbini:"))
                {
                    iPocetakNarudzbine = indexOfPosition + 1;
                }
                if (currentLine.StartsWith("Informacije o kupcu:"))
                {
                    iPodaciOKupcu = indexOfPosition;
                    break;

                }
            }

            for (int i = iPocetakNarudzbine; i < iPodaciOKupcu; i++)
            {
                string currentLine = allLines[i].Trim();



                if (currentLine.Contains("Broj porudzbine:") || currentLine.Contains("Broj porudžbine:"))
                {
                    wncNumber = currentLine.Replace("Broj porudzbine:", "").Trim().Replace("Broj porudžbine:", "").Trim();


                    if (string.IsNullOrEmpty(wncNumber) && (i + 1) < allLines.Length)
                    {
                        wncNumber = allLines[i + 1].Trim();
                    }
                }

                if (currentLine.Contains("Datum porudzbine:") || currentLine.Contains("Datum porudžbine:"))
                {
                    orderDateString = currentLine.Replace("Datum porudzbine:", "").Trim().Replace("Datum porudžbine:", "").Trim();

                    if (string.IsNullOrEmpty(orderDateString) && (i + 1) < allLines.Length)
                    {
                        orderDateString = allLines[i + 1].Trim();
                    }
                }

                if (currentLine.Contains("Nacin isporuke:") || currentLine.Contains("Način isporuke:"))
                {
                    delivery = currentLine.Replace("Nacin isporuke:", "").Trim().Replace("Način isporuke:", "").Trim();

                    if (string.IsNullOrEmpty(delivery) && (i + 1) < allLines.Length)
                    {
                        delivery = allLines[i + 1].Trim();
                    }
                }

                if (currentLine.Contains("Nacin placanja:") || currentLine.Contains("Način plaćanja:"))
                {
                    payingWay = currentLine.Replace("Nacin placanja:", "").Trim().Replace("Način plaćanja:", "").Trim();

                    if (string.IsNullOrEmpty(payingWay) && (i + 1) < allLines.Length)
                    {
                        payingWay = allLines[i + 1].Trim();
                    }
                }

                if (currentLine.Contains("Napomena:"))
                {
                    tip = currentLine.Replace("Napomena:", "").Trim();

                    if (string.IsNullOrEmpty(tip) && (i + 1) < allLines.Length)
                    {
                        string nextRow = allLines[i + 1].Trim();

                        if (!nextRow.Contains("Informacije o kupcu:"))
                        {
                            tip = nextRow;
                        }
                        else
                        {
                            tip = "";
                        }
                    }
                }



            }
            orderDate = DateTime.Now;
            if (!string.IsNullOrEmpty(orderDateString))
            {
                orderDate = DateTime.Parse(orderDateString);
            }

            Order o1 = new Order(wncNumber, orderDate, delivery, payingWay, tip, customer, orderedItems);

            return o1;




        }


    }
}
