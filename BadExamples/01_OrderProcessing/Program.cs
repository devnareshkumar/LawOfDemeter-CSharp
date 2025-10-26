using System;

namespace LawOfDemeter.BadExamples.OrderProcessing
{
    // Domain Models
    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }

        public Address(string street, string city, string state, string zipCode)
        {
            Street = street;
            City = city;
            State = state;
            ZipCode = zipCode;
        }
    }

    public class ContactInfo
    {
        public string Email { get; set; }
        public string Phone { get; set; }

        public ContactInfo(string email, string phone)
        {
            Email = email;
            Phone = phone;
        }
    }

    public class PersonalInfo
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public PersonalInfo(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public string GetFullName() => $"{FirstName} {LastName}";
    }

    public class Customer
    {
        private Address _address;
        private ContactInfo _contactInfo;
        private PersonalInfo _personalInfo;

        public Customer(Address address, ContactInfo contactInfo, PersonalInfo personalInfo)
        {
            _address = address;
            _contactInfo = contactInfo;
            _personalInfo = personalInfo;
        }

        public Address GetAddress() => _address;
        public ContactInfo GetContactInfo() => _contactInfo;
        public PersonalInfo GetPersonalInfo() => _personalInfo;
    }

    public class Order
    {
        private Customer _customer;
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }

        public Order(int orderId, Customer customer, decimal totalAmount)
        {
            OrderId = orderId;
            _customer = customer;
            TotalAmount = totalAmount;
        }

        public Customer GetCustomer() => _customer;
    }

    // Service that VIOLATES Law of Demeter
    public class OrderService
    {
        // ❌ BAD: Reaching through multiple object layers
        public decimal CalculateShippingCost(Order order)
        {
            // Violating LoD - reaching into customer's address
            var zipCode = order.GetCustomer().GetAddress().GetZipCode();
            var state = order.GetCustomer().GetAddress().GetState();

            Console.WriteLine($"Accessing address through chain: {state}, {zipCode}");

            if (state == "CA" || state == "NY")
            {
                return 15.99m;
            }
            return 9.99m;
        }

        // ❌ BAD: Multiple train wrecks
        public void SendOrderConfirmation(Order order)
        {
            // Violating LoD - reaching through customer to contact info
            var email = order.GetCustomer().GetContactInfo().GetEmail();
            var name = order.GetCustomer().GetPersonalInfo().GetFullName();

            Console.WriteLine($"\nViolating LoD: Accessing {name} at {email}");
            Console.WriteLine("Sending confirmation email...");
        }

        // ❌ BAD: Even more train wrecks
        public void PrintShippingLabel(Order order)
        {
            var street = order.GetCustomer().GetAddress().GetStreet();
            var city = order.GetCustomer().GetAddress().GetCity();
            var state = order.GetCustomer().GetAddress().GetState();
            var zipCode = order.GetCustomer().GetAddress().GetZipCode();
            var name = order.GetCustomer().GetPersonalInfo().GetFullName();

            Console.WriteLine($"\n--- Shipping Label (BAD APPROACH) ---");
            Console.WriteLine($"To: {name}");
            Console.WriteLine($"{street}");
            Console.WriteLine($"{city}, {state} {zipCode}");
            Console.WriteLine("Notice how we accessed customer's internals multiple times!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BAD EXAMPLE: Violating Law of Demeter ===\n");

            // Setup test data
            var address = new Address("123 Main St", "San Francisco", "CA", "94102");
            var contactInfo = new ContactInfo("john.doe@example.com", "555-0123");
            var personalInfo = new PersonalInfo("John", "Doe");
            var customer = new Customer(address, contactInfo, personalInfo);
            var order = new Order(1001, customer, 299.99m);

            var orderService = new OrderService();

            // Demonstrate violations
            Console.WriteLine("1. Calculating shipping cost (train wreck!):");
            var shippingCost = orderService.CalculateShippingCost(order);
            Console.WriteLine($"Shipping Cost: ${shippingCost}");

            Console.WriteLine("\n2. Sending order confirmation (train wreck!):");
            orderService.SendOrderConfirmation(order);

            Console.WriteLine("\n3. Printing shipping label (multiple train wrecks!):");
            orderService.PrintShippingLabel(order);

            Console.WriteLine("\n=== PROBLEMS WITH THIS APPROACH ===");
            Console.WriteLine("1. OrderService knows too much about Customer's internal structure");
            Console.WriteLine("2. If Address changes, OrderService must change");
            Console.WriteLine("3. Testing requires creating entire object graph");
            Console.WriteLine("4. Same chains repeated multiple times (DRY violation too!)");
            Console.WriteLine("5. Tight coupling makes refactoring dangerous");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
