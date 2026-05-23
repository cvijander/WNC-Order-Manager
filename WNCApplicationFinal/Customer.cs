public class Customer
    {
        public string FirstLastName { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string PostalTNumber { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public Customer(string firstLastName, string adress, string city, string postalNumBer, string phoneNumber, string email)
        {
            this.FirstLastName = firstLastName;
            Address = adress;
            City = city;
            PostalTNumber = postalNumBer;
            PhoneNumber = phoneNumber;
            Email = email;
        }
        public void Show()
        {
            Console.WriteLine($"{FirstLastName}   ->  {Address}  -> {City}  -> {PostalTNumber} -> {PhoneNumber} -> {Email}");
        }
    }







