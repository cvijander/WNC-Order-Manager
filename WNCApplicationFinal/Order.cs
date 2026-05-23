public class Order
    {
        public string WNCNumber { get; set; }

        public DateTime OrderDate { get; set; }

        public string Delivery { get; set; }

        public string PayingWay { get; set; }

        public string Tip { get; set; }

        public Customer Customer { get; set; }

        public List<OrderItem> OrderItems { get; set; }

        public string OriginalHtml { get; set; }

        public Order(string wncNumber, DateTime orderDate, string delivery, string payingWay, string tip, Customer customer, List<OrderItem> orderItems)
        {
            WNCNumber = wncNumber;
            OrderDate = orderDate;
            Delivery = delivery;
            PayingWay = payingWay;
            Tip = tip;
            Customer = customer;
            OrderItems = orderItems;
        }

        public void Show()
        {
            Console.WriteLine($"\n=== NARUDŽBINA: {WNCNumber} ===");
            Console.WriteLine($"Datum: {OrderDate}");
            Console.WriteLine($"Isporuka: {Delivery}");
            Console.WriteLine($"Plaćanje: {PayingWay}");
            Console.WriteLine($"Napomena: {Tip}");

            Console.WriteLine("\n--- PODACI O KUPCU ---");
            Customer.Show();

            Console.WriteLine("\n--- NARUČENI ARTIKLI ---");
            // Order sam izvrti svoje artikle!
            foreach (var item in OrderItems)
            {
                item.Show();
            }

            Console.WriteLine("=====================================\n");

        }
    }







