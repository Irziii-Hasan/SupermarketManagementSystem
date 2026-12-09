

using System.Text.Json.Serialization;

namespace SupermarketManagementSystem.Models
{
    internal class Customer
    {
        private static int _counter = 1;
        private int _id;
        private string _name;
        private string _phoneNumber;

        public Customer()
        {
        }

        public Customer(string name, string phoneNumber)
        {
            _id = _counter;
            Name = name;
            PhoneNumber = phoneNumber;
            _counter++;
        }

        [JsonInclude]
        public int Id { get { return _id; }
            private set
            {
                _id = value;

                if (_counter <= value)
                {
                    _counter = value + 1;
                }
            }
        }
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) { throw new ArgumentException("Customer name cannot be empty"); }
                _name = value;
            }
        }

        public string PhoneNumber
        {
            get
            {
                return _phoneNumber;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) { throw new ArgumentException("Phone number cannot be empty"); }
                _phoneNumber = value;
            }
        }

        public override string ToString()
        {
            return $"Id: {Id}\n" +
                $"Name: {Name}\n" +
                $"Phone No.: {PhoneNumber}";
        }
    }
}
