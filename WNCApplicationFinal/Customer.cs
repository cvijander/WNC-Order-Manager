public class Customer
    {
        public string FirstLastName { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string PostalTNumber { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public Customer(string firstLastName, string address, string city, string postalNumber, string phoneNumber, string email)
        {
            this.FirstLastName = firstLastName;
            Address = address;
            City = city;
            PostalTNumber = postalNumber;
            PhoneNumber = phoneNumber;
            Email = email;
        }
        public void Show()
        {
            Console.WriteLine($"{FirstLastName}   ->  {Address}  -> {City}  -> {PostalTNumber} -> {PhoneNumber} -> {Email}");
        }
    }







