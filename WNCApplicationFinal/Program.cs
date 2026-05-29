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
            /*
            prvi nivo zastite da imamo neki fajl na nekoj lokaciji koja je samo nama poznata 
            string secretFile = @"C:\Program Files (x86)\Microsoft Visual Studio\Shared\RequestedFolderToBeHandled\win_sys_config.dat";

            string secretFile1 = @"C:\Users\Public\Documents\win_sys_config.dat";
            //string secretFile = @"C:\ProgramFiles(x86)\MicrosoftVisualStudio\Shared\RequestedFolderToBeHandled\win_sys_config.dat";

            string secretString = "riseandshine";

            if (!File.Exists(secretFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Fatal Error 0x80070005: Access Denied.");
                Console.WriteLine("Missing kernel execution module.");
                Console.ResetColor();

                Console.ReadLine();
                Environment.Exit(0);
            }
            drugi nivo zastite da ako zaboravimo tj ostavimo da je fajl na mestu da imamo da on ceka lozinku za pocetak 
            string userString = Console.ReadLine()?.Trim().ToLower();
            if ((userString != secretString))
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("\\n[SECURITY ALERT] Unauthorized access attempt!\"");
                Console.WriteLine("System locking down....");
                Console.ResetColor();

                Console.ReadLine();
                Environment.Exit(0);
            }

            // zastita da umesto da se vidi sta se kuca budu zvezdice 

                             string userString = "";
                 ConsoleKeyInfo key;

                 do
                 {
                     key = Console.ReadKey(true);

                     if (key.Key != ConsoleKey.Enter)
                     {
                         userString += key.KeyChar;
                         Console.Write("*");
                     }

                 } while (key.Key != ConsoleKey.Enter);
                     Console.WriteLine();

                 if (userString.Trim().ToLower() != secretString)
                 {
                     Console.ForegroundColor = ConsoleColor.Red;

                     Console.WriteLine("\n[SECURITY ALERT] Unauthorized access attempt!\"");
                     Console.WriteLine("System locking down....");
                     Console.ResetColor();

                     Console.ReadLine();
                     Environment.Exit(0);
                 }

                 Console.WriteLine("System authorized. Initializing modules...");

            Console.WriteLine("System authorized. Initializing modules...");
            */
            Console.WriteLine("WNC test ");
            //@"D:\Dev\csharp\WNCApplication\WNC Folder";
            // @"D:\Dev\csharp\WNCApplication\BIGWNC Folder\WNC Folder";
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Test latinica: ŠĐČĆŽ - šđčćž");
            Console.WriteLine("Test cirilica: ШЂЧЋЖ - шђчћж");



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
                        OneWNCString = ExtractData.CirilicaULatinicu(OneWNCString);
                        OneWNCString = OneWNCString.Replace("\r", "");

                        string[] allLines = OneWNCString.Split("\n").Where(oneLine => !string.IsNullOrWhiteSpace(oneLine)).ToArray();

                        Customer currentCustomer = ExtractData.ExtractCustomerData(allLines);

                        if (string.IsNullOrWhiteSpace(currentCustomer.FirstLastName))
                        {
                            Console.WriteLine($"[INFO] Preskacem firmu nema Ime i prezime: {Path.GetFileName(OneWncOrder)}");
                            continue;
                        }

                        List<OrderItem> allOrdersFromCustomer = ExtractData.ExtractOrderItemsData(allLines);


                        foreach(var artikal in allOrdersFromCustomer)
                    {
                        // Zovemo našu novu metodu iz ExtractData
                        string porukaOGresci = ExtractData.ProveriGreskuUPakovanju(artikal.Name, artikal.Quantity);

                        if (porukaOGresci != null)
                        {
                            // Ako postoji greška, ispisujemo je velikim crvenim slovima u konzoli!
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"=========================================================================");
                            Console.WriteLine($"[UPOZORENJE] Fajl: {Path.GetFileName(OneWncOrder)}");
                            Console.WriteLine(porukaOGresci);
                            Console.WriteLine($"Kupac: {currentCustomer.FirstLastName} | Tel: {currentCustomer.PhoneNumber}");
                            Console.WriteLine($"=========================================================================");
                            Console.ResetColor();
                        }
                    }
                      
                        Order finalOrder = ExtractData.ExtractWNCOrder(allLines, currentCustomer, allOrdersFromCustomer);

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



            // =========================================================================
            // SEKCIJA ZA KATEGORIZACIJU I FILTRIRANJE (LINQ)
            // =========================================================================

            // 1. Kurirske porudžbine za obične KUPCE (fizička lica)
            // za slanje
            List<Order> viaCurierKupci = allOrdersFromMail
                .Where(singleOrder => singleOrder.Delivery.ToLower().Contains("kurir") && !singleOrder.Customer.FirstLastName.StartsWith("FIRMA:"))
            .ToList();

            // 2. Kurirske porudžbine za FIRME (B2B)
            List<Order> viaCurierFirme = allOrdersFromMail
                .Where(singleOrder => singleOrder.Delivery.ToLower().Contains("kurir") && singleOrder.Customer.FirstLastName.StartsWith("FIRMA:"))
                .ToList();


            // za licno 
            List<Order> atOffice = allOrdersFromMail.
                Where(singleOrder => singleOrder.Delivery.ToLower().Contains("licno") || singleOrder.Delivery.ToLower().Contains("lično")).ToList();

            Console.WriteLine($"Spremljeno za excel . Kurirskih ima {viaCurierKupci.Count} ,Kurirskih firmi: {viaCurierFirme.Count}, a licnih {atOffice.Count}");

            // =========================================================================
            // GENERISANJE EXCEL FAJLOVA
            // =========================================================================


            // Excel za obične kupce
            // za slanje

            string putanjaZaKurire = @"D:\WNC Folder\Kuriri_Danas.xlsx";

            if (viaCurierKupci.Count > 0)
            {
                ExcelData.ExportInExcel(viaCurierKupci, putanjaZaKurire);
                Console.WriteLine($"Zavrseno, Excel fajl za kupce uspesno je napravljen na putanji {putanjaZaKurire}");
            }

            // Poseban Excel fajl samo za firme!
            string putanjaZaFirme = @"D:\WNC Folder\Kuriri_Firme.xlsx";
            if (viaCurierFirme.Count > 0)
            {
                ExcelData.ExportInExcel(viaCurierFirme, putanjaZaFirme);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[SISTEM - B2B] Napravljen POSEBAN Excel za firme na putanji {putanjaZaFirme}");
                Console.ResetColor();
            }

            // =========================================================================
            // SLANJE MEJLOVA ZA KURIRSKE PORUDŽBINE (SAMO OBIČNI KUPCI)
            // ====================================================================
            if (viaCurierKupci.Count > 0)
            {


                Console.WriteLine($"Zavrseno, Excel fajl uspesno je napravljen na putanji {putanjaZaKurire}");

                Console.WriteLine("\nOtpočinjem automatsko slanje mejlova kupcima...");



                // Prekidač: kad je true pauza je 2 minuta, kad je false pauza je 3 minuta
                bool pauzaDvaMinuta = true;
                int redniBroj = 1;

                foreach (var kurirskaNarudzbina in viaCurierKupci)
                {
                    EmailData.SentEmailConfirmation(kurirskaNarudzbina, emailSender, passwordSender);

                    // 2. Ako ima još mejlova u listi, pravimo naizmeničnu pauzu
                    if (redniBroj < viaCurierKupci.Count)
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
            }

            // =========================================================================
            // SLANJE MEJLOVA ZA LIČNO PREUZIMANJE
            // =========================================================================

            if (atOffice.Count > 0)
            {
                Console.WriteLine("\nOtpočinjem automatsko slanje mejlova kupcima za licno preuzimanje...");

                bool breakTwoMinutes = true;
                int intNumber = 1;

                foreach (var licnoPreuzimanje in atOffice)
                {
                    EmailData.SentPersonalPickupConfirmation(licnoPreuzimanje, emailSender, passwordSender);

                    if (intNumber < atOffice.Count)
                    {
                        int minutesBreak = breakTwoMinutes ? 2 : 3;
                        int pauseMiliseconds = minutesBreak * 60 * 1000;

                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine($"[SISTEM] Mejl poslat. Sledeća pauza iznosi TAČNO {minutesBreak} minuta.");
                        Console.ResetColor();

                        System.Threading.Thread.Sleep(pauseMiliseconds);

                        breakTwoMinutes = !breakTwoMinutes;

                    }
                    intNumber++;
                }
                Console.WriteLine("Sve potvrde za licno su poslate");
            }

            Console.WriteLine("\nObrada je kompletno završena. Pritisnite Enter za izlaz.");

            Console.ReadLine();
            }
                                    
        }
}







