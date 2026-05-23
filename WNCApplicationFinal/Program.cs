namespace WNCApplicationFinal
{
   
        using ClosedXML.Excel;
        using MailKit;
        using MailKit.Net.Imap;
        using MailKit.Net.Smtp;
        using MimeKit;
        using System.IO;
        using System.Linq;


        internal class Program
        {

           static string pathToWNCFolder = @"D:\WNC Folder";
           static  string putanjaZaKurire = @"D:\WNC Folder\Kuriri_Danas.xlsx";
           static  string emailSender = "borko@gembird.rs";
           static  string passwordSender = "Password";


        static void Main(string[] args)
            {
                Console.WriteLine("WNC test ");
                //@"D:\Dev\csharp\WNCApplication\WNC Folder";
                // @"D:\Dev\csharp\WNCApplication\BIGWNC Folder\WNC Folder";
              

            string[] allFiles = Directory.GetFiles(pathToWNCFolder);

                Console.WriteLine($"Pronasao sam {allFiles.Length} majlova. Krecemo obradu istih ");
                Console.WriteLine("=========================");


                List<Order> allOrdersFromMail = new List<Order>();



                foreach (string OneWncOrder in allFiles)
                {
                    try
                    {

                        // NOVI KOD: Ako je fajl Excel tabela, preskoči ga!
                        if (OneWncOrder.EndsWith(".xlsx")) continue;

                        // string OneWNCString = File.ReadAllText(OneWncOrder);
                        var mailObject = MimeKit.MimeMessage.Load(OneWncOrder);

                        string OneWNCString = mailObject.TextBody;

                        if (string.IsNullOrEmpty(OneWNCString) && !string.IsNullOrEmpty(mailObject.HtmlBody))
                        {
                            string html = mailObject.HtmlBody;

                            html = html.Replace("<br>", "\n").Replace("<br/>", "\n").Replace("<tr>", "\n");
                            OneWNCString = System.Text.RegularExpressions.Regex.Replace(html, "<[^>]*>", " ");
                            OneWNCString = System.Net.WebUtility.HtmlDecode(OneWNCString);
                        }

                        // secenje teksta na linije 
                        OneWNCString = OneWNCString.Replace("\r", "");

                        string[] allLines = OneWNCString.Split("\n").Where(oneLine => !string.IsNullOrWhiteSpace(oneLine)).ToArray();

                        Customer currentCustomer = WNCParser.ExtractCustomerData(allLines);

                        if (string.IsNullOrWhiteSpace(currentCustomer.FirstLastName))
                        {
                            Console.WriteLine($"[INFO] Preskacem firmu nema Ime i prezime: {Path.GetFileName(OneWncOrder)}");
                            continue;
                        }

                        List<OrderItem> allOrdersFromCustomer = WNCParser.ExtractOrderItemsData(allLines);

                      
                        Order finalOrder = WNCParser.ExtractWNCOrder(allLines, currentCustomer, allOrdersFromCustomer);

                        finalOrder.OriginalHtml = mailObject.HtmlBody;

                        allOrdersFromMail.Add(finalOrder);
                        finalOrder.Show();


                    }

                    catch (Exception ex)
                    {
                        Console.WriteLine($"Doslo je do greske sa fajlom {pathToWNCFolder}");
                        Console.WriteLine($"[Greska] Fajl: {OneWncOrder}  |  Poruka {ex.Message}");
                    }
                }

                Console.WriteLine("======================");
                Console.WriteLine("Svi mejlovi su uspesno iseceni");

                // za slanje
                List<Order> viaCurier = allOrdersFromMail
                    .Where(singleOrder => singleOrder.Delivery.ToLower().Contains("kurir"))
                .ToList();

                // za licno 
                List<Order> atOffice = allOrdersFromMail.
                    Where(singleOrder => singleOrder.Delivery.ToLower().Contains("licno") || singleOrder.Delivery.ToLower().Contains("lično")).ToList();

                Console.WriteLine($"Spremljeno za excel . Kurirskih ima {viaCurier.Count} , a licnih {atOffice.Count}");

                
                ExcelManager.ExportInExcel(viaCurier, putanjaZaKurire);

                Console.WriteLine($"Zavrseno, Excel fajl uspesno je napravljen na putanji {putanjaZaKurire}");

                Console.WriteLine("\nOtpočinjem automatsko slanje mejlova kupcima...");

                // Prekidač: kad je true pauza je 2 minuta, kad je false pauza je 3 minuta
                bool pauzaDvaMinuta = true;
                int redniBroj = 1;

                foreach (var kurirskaNarudzbina in viaCurier)
                {
                   EmailManager.SentEmailConfirmation(kurirskaNarudzbina,emailSender,passwordSender);

                    // 2. Ako ima još mejlova u listi, pravimo naizmeničnu pauzu
                    if (redniBroj < viaCurier.Count)
                    {
                        // Ako je prekidač true uzmi 2 minuta, u suprotnom uzmi 3 minuta
                        int minutiPauze = pauzaDvaMinuta ? 2 : 3;
                        int pauzaUMilisekundama = minutiPauze * 60 * 1000; // Pretvaramo minute u milisekunde

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"[SISTEM] Mejl poslat. Sledeća pauza iznosi TAČNO {minutiPauze} minuta.");
                        Console.ResetColor();

                        // Komanda koja uspavljuje program
                        System.Threading.Thread.Sleep(pauzaUMilisekundama);

                        // KLJUČNI DEO: Okrećemo prekidač za sledeći krug! 
                        // Ako je bio true, postaje false (sledeći put će biti 3 minuta) i obrnuto.
                        pauzaDvaMinuta = !pauzaDvaMinuta;
                    }

                    redniBroj++;
                }
                Console.WriteLine("Sve potvrde su poslate!");

                Console.ReadLine();
            }
                                    
        }
}







