using System;

namespace LawOfDemeter.GoodExamples.OrderProcessing
{
    // Domain Models - Now with proper encapsulation
    public class Address
    {
        private string _street;
        private string _city;
        private string _state;
        private string _zipCode;

        public Address(string street, string city, string state, string zipCode)
        {
            _street = street;
            _city = city;
            _state = state;
            _zipCode = zipCode;
        }

        public string GetState() => _state;
        public string GetZipCode() => _zipCode;

        public string GetFormattedAddress()
        {
            return $"{_street}, {_city}, {_state} {_zipCode}";
        }
    }

    public class ContactInfo
    {
        private string _email;
        private string _phone;

        public ContactInfo(string email, string phone)
        {
            _email = email;
            _phone = phone;
        }

        public string GetEmail() => _email;
        public string GetPhone() => _phone;
    }

    public class PersonalInfo
    {
        private string _firstName;
        private string _lastName;

        public PersonalInfo(string firstName, string lastName)
        {
            _firstName = firstName;
            _lastName = lastName;
        }

        public string GetFullName() => $"{_firstName} {_lastName}";
    }

    // Customer now provides delegation methods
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

        // ✅ GOOD: Delegation methods hide internal structure
        public string GetShippingState() => _address.GetState();
        public string GetShippingZipCode() => _address.GetZipCode();
        public string GetEmail() => _contactInfo.GetEmail();
        public string GetFullName() => _personalInfo.GetFullName();
        public string GetFormattedAddress() => _address.GetFormattedAddress();
    }

    // Order now provides delegation methods
    public class Order
    {
        private Customer _customer;
        public int OrderId { get; private set; }
        public decimal TotalAmount { get; private set; }

        public Order(int orderId, Customer customer, decimal totalAmount)
        {
            OrderId = orderId;
            _customer = customer;
            TotalAmount = totalAmount;
        }

        // ✅ GOOD: Order provides meaningful operations
        public string GetDeliveryState() => _customer.GetShippingState();
        public string GetDeliveryZipCode() => _customer.GetShippingZipCode();
        public string GetCustomerEmail() => _customer.GetEmail();
        public string GetCustomerName() => _customer.GetFullName();
        public string GetDeliveryAddress() => _customer.GetFormattedAddress();
    }

    // Service that FOLLOWS Law of Demeter
    public class OrderService
    {
        // ✅ GOOD: Only talks to Order directly
        public decimal CalculateShippingCost(Order order)
        {
            var state = order.GetDeliveryState();

            Console.WriteLine($"Accessing state through proper delegation: {state}");

            if (state == "CA" || state == "NY")
            {
                return 15.99m;
            }
            return 9.99m;
        }

        // ✅ GOOD: Clear, direct access
        public void SendOrderConfirmation(Order order)
        {
            var email = order.GetCustomerEmail();
            var name = order.GetCustomerName();

            Console.WriteLine($"\nFollowing LoD: Accessing {name} at {email}");
            Console.WriteLine("Sending confirmation email...");
        }

        // ✅ GOOD: Single method call for formatted data
        public void PrintShippingLabel(Order order)
        {
            var name = order.GetCustomerName();
            var address = order.GetDeliveryAddress();

            Console.WriteLine($"\n--- Shipping Label (GOOD APPROACH) ---");
            Console.WriteLine($"To: {name}");
            Console.WriteLine(address);
            Console.WriteLine("Notice how we only talk to Order, not its internals!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== GOOD EXAMPLE: Following Law of Demeter ===\n");

            // Setup test data
            var address = new Address("123 Main St", "San Francisco", "CA", "94102");
            var contactInfo = new ContactInfo("john.doe@example.com", "555-0123");
            var personalInfo = new PersonalInfo("John", "Doe");
            var customer = new Customer(address, contactInfo, personalInfo);
            var order = new Order(1001, customer, 299.99m);

            var orderService = new OrderService();

            // Demonstrate proper approach
            Console.WriteLine("1. Calculating shipping cost (proper delegation):");
            var shippingCost = orderService.CalculateShippingCost(order);
            Console.WriteLine($"Shipping Cost: ${shippingCost}");

            Console.WriteLine("\n2. Sending order confirmation (no train wreck):");
            orderService.SendOrderConfirmation(order);

            Console.WriteLine("\n3. Printing shipping label (clean interface):");
            orderService.PrintShippingLabel(order);

            Console.WriteLine("\n=== BENEFITS OF THIS APPROACH ===");
            Console.WriteLine("1. OrderService only knows about Order interface");
            Console.WriteLine("2. Internal changes to Customer/Address don't affect OrderService");
            Console.WriteLine("3. Easy to test - just mock Order");
            Console.WriteLine("4. Clear method names express intent");
            Console.WriteLine("5. Loose coupling enables safe refactoring");
            Console.WriteLine("6. Each class manages its own complexity");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
