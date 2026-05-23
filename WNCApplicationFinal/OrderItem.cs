public class OrderItem
    {
        public string Name { get; set; }

        public string Eancode { get; set; }

        public string PackagingPlace { get; set; }

        public int PricePerPiece { get; set; }

        public int Quantity { get; set; }

        public int TotalItemPrice
        {
            get { return PricePerPiece * Quantity; }
        }



        public OrderItem(string name, string eancode, string packagingPlace, int pricePerPiece, int quantity)
        {
            Name = name;
            Eancode = eancode;
            PackagingPlace = packagingPlace;
            PricePerPiece = pricePerPiece;
            Quantity = quantity;
        }

        public void Show()
        {
            Console.WriteLine($"{Name}  | {Eancode}  |  {PackagingPlace}  |  {PricePerPiece}  |  {Quantity}  | {TotalItemPrice}");
        }
    }







