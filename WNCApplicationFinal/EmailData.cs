using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;
using MailKit.Net.Smtp;

namespace WNCApplicationFinal
{
    internal class EmailData
    {
        public static void SentEmailConfirmation(Order order, string senderEmail, string senderPassword)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("Borko Cvijanović", "borko@gembird.rs"));

            message.To.Add(new MailboxAddress(order.Customer.FirstLastName, order.Customer.Email));

            message.Bcc.Add(new MailboxAddress("Borko Arhiva", "borko@gembird.rs"));

            message.Subject = $"Fwd: Porudžbina {order.WNCNumber}";

            string vremeSlanja = TimeData.TimeOfSendingPackages(order.WNCNumber);

            string nasTekst = $@"
         <div style='font-family: Calibri, Arial, sans-serif; font-size: 15px; color: #333; line-height: 1.5;'>
             <p>Poštovani,</p>
             <p>Obaveštavamo Vas da će Vaša porudžbina biti poslata <b>{vremeSlanja}</b> putem kurirske službe Bex.</p>
             <p>Napominjemo da je dostava besplatna za sve porudžbine u iznosu od 3000 dinara i više. Za porudžbine ispod tog iznosa, trošak dostave iznosi 330 dinara.</p>
             <p>Hvala Vam na poverenju.</p>
             <br>
 
             <div style='font-family: Arial, sans-serif; font-size: 14px; color: #333333; line-height: 1.6;'>
                 <strong style='font-size: 16px;'>Borko Cvijanović</strong><br>
                 <strong>Sektor maloprodaje</strong> | <em>Gembird d.o.o.</em><br>
                 <hr style='border: none; border-top: 1px solid #cccccc; margin: 10px 0; width: 100%; max-width: 400px;'>
                 <strong>
                 <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-telephone' viewBox='0 0 16 16'>
                     <path d='M3.654 1.328a.678.678 0 0 0-1.015-.063L1.605 2.3c-.483.484-.661 1.169-.45 1.77a17.6 17.6 0 0 0 4.168 6.608 17.6 17.6 0 0 0 6.608 4.168c.601.211 1.286.033 1.77-.45l1.034-1.034a.678.678 0 0 0-.063-1.015l-2.307-1.794a.68.68 0 0 0-.58-.122l-2.19.547a1.75 1.75 0 0 1-1.657-.459L5.482 8.062a1.75 1.75 0 0 1-.46-1.657l.548-2.19a.68.68 0 0 0-.122-.58zM1.884.511a1.745 1.745 0 0 1 2.612.163L6.29 2.98c.329.423.445.974.315 1.494l-.547 2.19a.68.68 0 0 0 .178.643l2.457 2.457a.68.68 0 0 0 .644.178l2.189-.547a1.75 1.75 0 0 1 1.494.315l2.306 1.794c.829.645.905 1.87.163 2.611l-1.034 1.034c-.74.74-1.846 1.065-2.877.702a18.6 18.6 0 0 1-7.01-4.42 18.6 18.6 0 0 1-4.42-7.009c-.362-1.03-.037-2.137.703-2.877z'/>
                 </svg>
                 </strong> 011/4340503 <br>
                 <strong>
                 <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-envelope-at' viewBox='0 0 16 16'>
                     <path d='M2 2a2 2 0 0 0-2 2v8.01A2 2 0 0 0 2 14h5.5a.5.5 0 0 0 0-1H2a1 1 0 0 1-.966-.741l5.64-3.471L8 9.583l7-4.2V8.5a.5.5 0 0 0 1 0V4a2 2 0 0 0-2-2zm3.708 6.208L1 11.105V5.383zM1 4.217V4a1 1 0 0 1 1-1h12a1 1 0 0 1 1 1v.217l-7 4.2z'/>
                     <path d='M14.247 14.269c1.01 0 1.587-.857 1.587-2.025v-.21C15.834 10.43 14.64 9 12.52 9h-.035C10.42 9 9 10.36 9 12.432v.214C9 14.82 10.438 16 12.358 16h.044c.594 0 1.018-.074 1.237-.175v-.73c-.245.11-.673.18-1.18.18h-.044c-1.334 0-2.571-.788-2.571-2.655v-.157c0-1.657 1.058-2.724 2.64-2.724h.04c1.535 0 2.484 1.05 2.484 2.326v.118c0 .975-.324 1.39-.639 1.39-.232 0-.41-.148-.41-.42v-2.19h-.906v.569h-.03c-.084-.298-.368-.63-.954-.63-.778 0-1.259.555-1.259 1.4v.528c0 .892.49 1.434 1.26 1.434.471 0 .896-.227 1.014-.643h.043c.118.42.617.648 1.12.648m-2.453-1.588v-.227c0-.546.227-.791.573-.791.297 0 .572.192.572.708v.367c0 .573-.253.744-.564.744-.354 0-.581-.215-.581-.8Z'/>
                 </svg>
                 </strong>
                 <a href='mailto:borko@gembird.rs' style='color: #0056b3; text-decoration: none;'>borko@gembird.rs</a>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;  <strong><svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-globe' viewBox='0 0 16 16'>
                 <path d='M0 8a8 8 0 1 1 16 0A8 8 0 0 1 0 8m7.5-6.923c-.67.204-1.335.82-1.887 1.855A8 8 0 0 0 5.145 4H7.5zM4.09 4a9.3 9.3 0 0 1 .64-1.539 7 7 0 0 1 .597-.933A7.03 7.03 0 0 0 2.255 4zm-.582 3.5c.03-.877.138-1.718.312-2.5H1.674a7 7 0 0 0-.656 2.5zM4.847 5a12.5 12.5 0 0 0-.338 2.5H7.5V5zM8.5 5v2.5h2.99a12.5 12.5 0 0 0-.337-2.5zM4.51 8.5a12.5 12.5 0 0 0 .337 2.5H7.5V8.5zm3.99 0V11h2.653c.187-.765.306-1.608.338-2.5zM5.145 12q.208.58.468 1.068c.552 1.035 1.218 1.65 1.887 1.855V12zm.182 2.472a7 7 0 0 1-.597-.933A9.3 9.3 0 0 1 4.09 12H2.255a7 7 0 0 0 3.072 2.472M3.82 11a13.7 13.7 0 0 1-.312-2.5h-2.49c.062.89.291 1.733.656 2.5zm6.853 3.472A7 7 0 0 0 13.745 12H11.91a9.3 9.3 0 0 1-.64 1.539 7 7 0 0 1-.597.933M8.5 12v2.923c.67-.204 1.335-.82 1.887-1.855q.26-.487.468-1.068zm3.68-1h2.146c.365-.767.594-1.61.656-2.5h-2.49a13.7 13.7 0 0 1-.312 2.5m2.802-3.5a7 7 0 0 0-.656-2.5H12.18c.174.782.282 1.623.312 2.5zM11.27 2.461c.247.464.462.98.64 1.539h1.835a7 7 0 0 0-3.072-2.472c.218.284.418.598.597.933M10.855 4a8 8 0 0 0-.468-1.068C9.835 1.897 9.17 1.282 8.5 1.077V4z'/>
                 </svg></strong> <a href='http://www.gembird.rs' style='color: #0056b3; text-decoration: none;'>www.gembird.rs</a><br>
                 <strong>
                 <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-pin-map' viewBox='0 0 16 16'>
                     <path fill-rule='evenodd' d='M3.1 11.2a.5.5 0 0 1 .4-.2H6a.5.5 0 0 1 0 1H3.75L1.5 15h13l-2.25-3H10a.5.5 0 0 1 0-1h2.5a.5.5 0 0 1 .4.2l3 4a.5.5 0 0 1-.4.8H.5a.5.5 0 0 1-.4-.8z'/>
                     <path fill-rule='evenodd' d='M8 1a3 3 0 1 0 0 6 3 3 0 0 0 0-6M4 4a4 4 0 1 1 4.5 3.969V13.5a.5.5 0 0 1-1 0V7.97A4 4 0 0 1 4 3.999z'/>
                 </svg>
                 </strong> Ljubice Đorđević 2 (Zrenjaninski put 103B) , 11210 Beograd<br>
                 <strong>
                 <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-linkedin' viewBox='0 0 16 16'>
                     <path d='M0 1.146C0 .513.526 0 1.175 0h13.65C15.474 0 16 .513 16 1.146v13.708c0 .633-.526 1.146-1.175 1.146H1.175C.526 16 0 15.487 0 14.854zm4.943 12.248V6.169H2.542v7.225zm-1.2-8.212c.837 0 1.358-.554 1.358-1.248-.015-.709-.52-1.248-1.342-1.248S2.4 3.226 2.4 3.934c0 .694.521 1.248 1.327 1.248zm4.908 8.212V9.359c0-.216.016-.432.08-.586.173-.431.568-.878 1.232-.878.869 0 1.216.662 1.216 1.634v3.865h2.401V9.25c0-2.22-1.184-3.252-2.764-3.252-1.274 0-1.845.7-2.165 1.193v.025h-.016l.016-.025V6.169h-2.4c.03.678 0 7.225 0 7.225z'/>
                 </svg>
                 </strong><a href='https://www.linkedin.com/in/borko-cvijanovic/' style='color: #0077b5; text-decoration: none; font-weight: bold;'>LinkedIn </a>
             </div>
             <br />
             <p>-------- Forwarded Message --------</p>
             <table style='font-family: Calibri, Arial, sans-serif; font-size: 14px; color: #333; line-height: 1.3;'>
                 <tr><td><b>Subject:</b></td><td>Porudžbina {order.WNCNumber}</td></tr>
                 <tr><td><b>Date:</b></td><td>{order.OrderDate.ToString("yyyy-MM-dd HH:mm:ss")}</td></tr>
                 <tr><td><b>From:</b></td><td>Gembird d.o.o. &lt;web.admin@gembird.rs&gt;</td></tr>
                 <tr><td><b>Reply-To:</b></td><td>office@gembird.rs</td></tr>
                 <tr><td><b>To:</b></td><td>office@gembird.rs</td></tr>
             </table>
             <br />
         </div>";

            var bodyBuilder = new BodyBuilder();

            bodyBuilder.HtmlBody = nasTekst + order.OriginalHtml;
            message.Body = bodyBuilder.ToMessageBody();


            using (var client = new SmtpClient())
            {
                try
                {
                    client.Connect("mail.gembird.rs", 465, true);

                    // Ovde unosiš korisničko ime i šifru tog mejla (isto kao za Thunderbird)
                    client.Authenticate("borko@gembird.rs", "Borko!1234532");

                    client.Send(message);

                    Console.WriteLine($"[MEJL] Uspešno poslat kupcu: {order.Customer.FirstLastName} ({order.WNCNumber})");

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[GREŠKA MEJL] Neuspešno slanje za {order.WNCNumber}: {ex.Message}");
                }
                finally
                {
                    client.Disconnect(true);
                }
            }
        }


        public static void SentPersonalPickupConfirmation(Order order, string senderEmail, string senderPassword)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Borko Cvijanović", "borko@gembird.rs"));

            message.To.Add(new MailboxAddress(order.Customer.FirstLastName, order.Customer.Email));

            message.Bcc.Add(new MailboxAddress("Borko Arhiva Licno", "borko@gembird.rs"));

            message.Subject = $"Fwd: Porudžbina {order.WNCNumber} - licno preuzimanje";

            string vremeSlanja = TimeData.TimeOfSendingPackages(order.WNCNumber);



            string nasTekst = $@"
         <div style='font-family: Calibri, Arial, sans-serif; font-size: 15px; color: #333; line-height: 1.5;'>
             <p>Poštovanje {order.Customer.FirstLastName},</p>
    
         <p>Pošto lično dolazite, radno vreme radnim danima je od <strong>09:00 do 16:45h</strong> sa strankama. <br>
         <strong>Napomena:</strong> Nemamo aparat za kartice.</p>
    
         <p>Naša adresa je <strong>Ljubice Đorđević 2</strong> (stari naziv - Zrenjaninski put 103b).</p>
    
         <p>Vidimo se!</p>
         <br>
         </div>
 
             <div style='font-family: Arial, sans-serif; font-size: 14px; color: #333333; line-height: 1.6;'>
                 <strong style='font-size: 16px;'>Borko Cvijanović</strong><br>
                 <strong>Sektor maloprodaje</strong> | <em>Gembird d.o.o.</em><br>
                 <hr style='border: none; border-top: 1px solid #cccccc; margin: 10px 0; width: 100%; max-width: 400px;'>
                 <strong>
                 <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-telephone' viewBox='0 0 16 16'>
                     <path d='M3.654 1.328a.678.678 0 0 0-1.015-.063L1.605 2.3c-.483.484-.661 1.169-.45 1.77a17.6 17.6 0 0 0 4.168 6.608 17.6 17.6 0 0 0 6.608 4.168c.601.211 1.286.033 1.77-.45l1.034-1.034a.678.678 0 0 0-.063-1.015l-2.307-1.794a.68.68 0 0 0-.58-.122l-2.19.547a1.75 1.75 0 0 1-1.657-.459L5.482 8.062a1.75 1.75 0 0 1-.46-1.657l.548-2.19a.68.68 0 0 0-.122-.58zM1.884.511a1.745 1.745 0 0 1 2.612.163L6.29 2.98c.329.423.445.974.315 1.494l-.547 2.19a.68.68 0 0 0 .178.643l2.457 2.457a.68.68 0 0 0 .644.178l2.189-.547a1.75 1.75 0 0 1 1.494.315l2.306 1.794c.829.645.905 1.87.163 2.611l-1.034 1.034c-.74.74-1.846 1.065-2.877.702a18.6 18.6 0 0 1-7.01-4.42 18.6 18.6 0 0 1-4.42-7.009c-.362-1.03-.037-2.137.703-2.877z'/>
                 </svg>
                 </strong> 011/4340503 <br>
                 <strong>
                 <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-envelope-at' viewBox='0 0 16 16'>
                     <path d='M2 2a2 2 0 0 0-2 2v8.01A2 2 0 0 0 2 14h5.5a.5.5 0 0 0 0-1H2a1 1 0 0 1-.966-.741l5.64-3.471L8 9.583l7-4.2V8.5a.5.5 0 0 0 1 0V4a2 2 0 0 0-2-2zm3.708 6.208L1 11.105V5.383zM1 4.217V4a1 1 0 0 1 1-1h12a1 1 0 0 1 1 1v.217l-7 4.2z'/>
                     <path d='M14.247 14.269c1.01 0 1.587-.857 1.587-2.025v-.21C15.834 10.43 14.64 9 12.52 9h-.035C10.42 9 9 10.36 9 12.432v.214C9 14.82 10.438 16 12.358 16h.044c.594 0 1.018-.074 1.237-.175v-.73c-.245.11-.673.18-1.18.18h-.044c-1.334 0-2.571-.788-2.571-2.655v-.157c0-1.657 1.058-2.724 2.64-2.724h.04c1.535 0 2.484 1.05 2.484 2.326v.118c0 .975-.324 1.39-.639 1.39-.232 0-.41-.148-.41-.42v-2.19h-.906v.569h-.03c-.084-.298-.368-.63-.954-.63-.778 0-1.259.555-1.259 1.4v.528c0 .892.49 1.434 1.26 1.434.471 0 .896-.227 1.014-.643h.043c.118.42.617.648 1.12.648m-2.453-1.588v-.227c0-.546.227-.791.573-.791.297 0 .572.192.572.708v.367c0 .573-.253.744-.564.744-.354 0-.581-.215-.581-.8Z'/>
                 </svg>
                 </strong>
                 <a href='mailto:borko@gembird.rs' style='color: #0056b3; text-decoration: none;'>borko@gembird.rs</a>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;  <strong><svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-globe' viewBox='0 0 16 16'>
                 <path d='M0 8a8 8 0 1 1 16 0A8 8 0 0 1 0 8m7.5-6.923c-.67.204-1.335.82-1.887 1.855A8 8 0 0 0 5.145 4H7.5zM4.09 4a9.3 9.3 0 0 1 .64-1.539 7 7 0 0 1 .597-.933A7.03 7.03 0 0 0 2.255 4zm-.582 3.5c.03-.877.138-1.718.312-2.5H1.674a7 7 0 0 0-.656 2.5zM4.847 5a12.5 12.5 0 0 0-.338 2.5H7.5V5zM8.5 5v2.5h2.99a12.5 12.5 0 0 0-.337-2.5zM4.51 8.5a12.5 12.5 0 0 0 .337 2.5H7.5V8.5zm3.99 0V11h2.653c.187-.765.306-1.608.338-2.5zM5.145 12q.208.58.468 1.068c.552 1.035 1.218 1.65 1.887 1.855V12zm.182 2.472a7 7 0 0 1-.597-.933A9.3 9.3 0 0 1 4.09 12H2.255a7 7 0 0 0 3.072 2.472M3.82 11a13.7 13.7 0 0 1-.312-2.5h-2.49c.062.89.291 1.733.656 2.5zm6.853 3.472A7 7 0 0 0 13.745 12H11.91a9.3 9.3 0 0 1-.64 1.539 7 7 0 0 1-.597.933M8.5 12v2.923c.67-.204 1.335-.82 1.887-1.855q.26-.487.468-1.068zm3.68-1h2.146c.365-.767.594-1.61.656-2.5h-2.49a13.7 13.7 0 0 1-.312 2.5m2.802-3.5a7 7 0 0 0-.656-2.5H12.18c.174.782.282 1.623.312 2.5zM11.27 2.461c.247.464.462.98.64 1.539h1.835a7 7 0 0 0-3.072-2.472c.218.284.418.598.597.933M10.855 4a8 8 0 0 0-.468-1.068C9.835 1.897 9.17 1.282 8.5 1.077V4z'/>
                 </svg></strong> <a href='http://www.gembird.rs' style='color: #0056b3; text-decoration: none;'>www.gembird.rs</a><br>
                 <strong>
                 <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-pin-map' viewBox='0 0 16 16'>
                     <path fill-rule='evenodd' d='M3.1 11.2a.5.5 0 0 1 .4-.2H6a.5.5 0 0 1 0 1H3.75L1.5 15h13l-2.25-3H10a.5.5 0 0 1 0-1h2.5a.5.5 0 0 1 .4.2l3 4a.5.5 0 0 1-.4.8H.5a.5.5 0 0 1-.4-.8z'/>
                     <path fill-rule='evenodd' d='M8 1a3 3 0 1 0 0 6 3 3 0 0 0 0-6M4 4a4 4 0 1 1 4.5 3.969V13.5a.5.5 0 0 1-1 0V7.97A4 4 0 0 1 4 3.999z'/>
                 </svg>
                 </strong> Ljubice Đorđević 2 (Zrenjaninski put 103B) , 11210 Beograd<br>
                 <strong>
                 <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-linkedin' viewBox='0 0 16 16'>
                     <path d='M0 1.146C0 .513.526 0 1.175 0h13.65C15.474 0 16 .513 16 1.146v13.708c0 .633-.526 1.146-1.175 1.146H1.175C.526 16 0 15.487 0 14.854zm4.943 12.248V6.169H2.542v7.225zm-1.2-8.212c.837 0 1.358-.554 1.358-1.248-.015-.709-.52-1.248-1.342-1.248S2.4 3.226 2.4 3.934c0 .694.521 1.248 1.327 1.248zm4.908 8.212V9.359c0-.216.016-.432.08-.586.173-.431.568-.878 1.232-.878.869 0 1.216.662 1.216 1.634v3.865h2.401V9.25c0-2.22-1.184-3.252-2.764-3.252-1.274 0-1.845.7-2.165 1.193v.025h-.016l.016-.025V6.169h-2.4c.03.678 0 7.225 0 7.225z'/>
                 </svg>
                 </strong><a href='https://www.linkedin.com/in/borko-cvijanovic/' style='color: #0077b5; text-decoration: none; font-weight: bold;'>LinkedIn </a>
             </div>
             <br />
             <p>-------- Forwarded Message --------</p>
             <table style='font-family: Calibri, Arial, sans-serif; font-size: 14px; color: #333; line-height: 1.3;'>
                 <tr><td><b>Subject:</b></td><td>Porudžbina {order.WNCNumber}</td></tr>
                 <tr><td><b>Date:</b></td><td>{order.OrderDate.ToString("yyyy-MM-dd HH:mm:ss")}</td></tr>
                 <tr><td><b>From:</b></td><td>Gembird d.o.o. &lt;web.admin@gembird.rs&gt;</td></tr>
                 <tr><td><b>Reply-To:</b></td><td>office@gembird.rs</td></tr>
                 <tr><td><b>To:</b></td><td>office@gembird.rs</td></tr>
             </table>
             <br />
         </div>";

            var bodyBuilder = new BodyBuilder();

            bodyBuilder.HtmlBody = nasTekst + order.OriginalHtml;
            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                try
                {
                    client.Connect("mail.gembird.rs", 465, true);
                    client.Authenticate("borko@gembird.rs", "Borko!1234532");
                    client.Send(message);
                    client.Disconnect(true);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Greška pri slanju mejla za lično preuzimanje kupcu {order.Customer.FirstLastName}: {ex.Message}");
                }
            }

        }
    }
}
