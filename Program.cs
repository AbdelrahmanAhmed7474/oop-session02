//Question 1
//Answer the following questions:


//a) What is the difference between a class and a struct?

//A class is a reference type, while a struct is a value type.
// A class variable refers to an object, while assigning a struct copies its value.
//    Classes support inheritance; structs do not inherit from other structs or classes.


//b) Why are classes more suitable than structs for large applications?
//Classes support inheritance and are useful for representing objects with shared data and behavior.
//    They also make it easier to organize and extend larger programs.

//Question 2
//a) Which class is the parent class?
//Shipment is the parent class.

//b) Which class is the child class?
//ExpressShipment is the child class.

//c) What members are inherited by ExpressShipment?
//It inherits the TrackingCode property from Shipment. In the full assignment, 
//it also inherits the other shipment properties and methods defined in Shipment.

//d) Why is inheritance better than duplicating the same code in multiple classes?
//Inheritance keeps shared code in one place, reducing duplication and making future updates easier.


using System;

namespace SmartDeliveryManagement
{
    public struct DeliveryAddress
    {
        public string Street { get; }
        public string City { get; }
        public string PostalCode { get; }

        public DeliveryAddress(string street, string city, string postalCode)
        {
            Street = RequireText(street, nameof(street));
            City = RequireText(city, nameof(city));
            PostalCode = RequireText(postalCode, nameof(postalCode));
        }

        public override string ToString() => $"{Street}, {City} ({PostalCode})";

        private static string RequireText(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value cannot be empty or whitespace.", name);
            return value.Trim();
        }
    }

    public class Shipment
    {
        public string TrackingCode { get; }
        public string Description { get; }
        public decimal Weight { get; }
        public decimal DeliveryFee { get; private set; }
        public DeliveryAddress Destination { get; }

        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

        public Shipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = RequireText(trackingCode, nameof(trackingCode));
            Description = RequireText(description, nameof(description));
            if (weight <= 0) throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be greater than 0.");
            if (deliveryFee < 0) throw new ArgumentOutOfRangeException(nameof(deliveryFee), "Delivery fee cannot be negative.");
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public Shipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, string street, string city, string postalCode)
            : this(trackingCode, description, weight, deliveryFee,
                  new DeliveryAddress(street, city, postalCode))
        { }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee < 0) throw new ArgumentOutOfRangeException(nameof(newFee), "Delivery fee cannot be negative.");
            DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight:0.##} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
            Console.WriteLine($"Destination   : {Destination}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        protected static string RequireText(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value cannot be empty or whitespace.", name);
            return value.Trim();
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) { }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
    }

    public class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; }
        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0) throw new ArgumentOutOfRangeException(nameof(extraFee), "Extra fee cannot be negative.");
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; }
        public decimal CustomsFee { get; }
        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = RequireText(destinationCountry, nameof(destinationCountry));
            if (customsFee < 0) throw new ArgumentOutOfRangeException(nameof(customsFee), "Customs fee cannot be negative.");
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee:0.##} EGP");
        }
    }

    public class DeliveryCenter
    {
        private const int Capacity = 20;
        private readonly Shipment[] _shipments = new Shipment[Capacity];
        private int _count;

        public string CenterName { get; }
        public int Count => _count;

        public Shipment this[int index] =>
            index >= 0 && index < _count ? _shipments[index] : throw new IndexOutOfRangeException("No shipment at this index.");

        public Shipment this[string trackingCode] => FindShipment(trackingCode);

        public DeliveryCenter(string centerName)
        {
            if (string.IsNullOrWhiteSpace(centerName))
                throw new ArgumentException("Center name cannot be empty or whitespace.", nameof(centerName));
            CenterName = centerName.Trim();
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            if (_count == Capacity || FindShipment(shipment.TrackingCode) != null) return false;
            _shipments[_count++] = shipment;
            return true;
        }

        public Shipment FindShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode)) return null;
            for (int i = 0; i < _count; i++)
                if (string.Equals(_shipments[i].TrackingCode, trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    return _shipments[i];
            return null;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
            {
                if (!string.Equals(_shipments[i].TrackingCode, trackingCode?.Trim(), StringComparison.OrdinalIgnoreCase))
                    continue;
                for (int j = i; j < _count - 1; j++) _shipments[j] = _shipments[j + 1];
                _shipments[--_count] = null;
                return true;
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"\nDelivery Center: {CenterName}");
            Console.WriteLine(new string('=', 50));
            if (_count == 0) { Console.WriteLine("No shipments stored."); return; }
            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment(); 
                Console.WriteLine(new string('-', 50));
            }
        }
    }

    internal static class Program
    {
        private static void Main()
        {
            try
            {
                Console.Write("Enter Delivery Center Name: ");
                var center = new DeliveryCenter(ReadText());

                Console.WriteLine("\nEnter Standard Shipment data");
                Shipment standard = ReadShipmentData("SH001", 1);
                Console.WriteLine("\nEnter Express Shipment data");
                Shipment express = ReadShipmentData("SH002", 2);
                decimal extraFee = ReadNonNegativeDecimal("Extra fee: ");
                express = new ExpressShipment(express.TrackingCode, express.Description, express.Weight,
                    express.DeliveryFee, express.Destination, extraFee);

                Console.WriteLine("\nEnter International Shipment data");
                Shipment internationalBase = ReadShipmentData("SH003", 3);
                string country = ReadText("Destination country: ");
                decimal customsFee = ReadNonNegativeDecimal("Customs fee: ");
                Shipment international = new InternationalShipment(internationalBase.TrackingCode,
                    internationalBase.Description, internationalBase.Weight, internationalBase.DeliveryFee,
                    internationalBase.Destination, country, customsFee);

                AddAndReport(center, standard);
                AddAndReport(center, express);
                AddAndReport(center, international);
                center.PrintAllShipments();

                Console.Write("\nEnter Tracking Code to search: ");
                string searchCode = ReadText();
                Shipment found = center[searchCode];
                Console.WriteLine(found == null ? "Shipment not found." : $"Found shipment: {found.TrackingCode}");

                Console.Write("\nEnter Tracking Code to remove: ");
                string removeCode = ReadText();
                Console.WriteLine(center.RemoveShipment(removeCode)
                    ? "Shipment Removed Successfully."
                    : "Shipment was not found.");
                Console.WriteLine("\nRemaining Shipments");
                center.PrintAllShipments();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message}");
            }
        }

        private static Shipment ReadShipmentData(string defaultCode, int type)
        {
            string code = ReadText($"Tracking code (Enter for {defaultCode}): ");
            if (code.Length == 0) code = defaultCode;
            string description = ReadText("Description: ");
            decimal weight = ReadPositiveDecimal("Weight in KG: ");
            decimal fee = ReadNonNegativeDecimal("Delivery fee: ");
            var address = new DeliveryAddress(ReadText("Street: "), ReadText("City: "), ReadText("Postal code: "));
            if (type == 1) return new StandardShipment(code, description, weight, fee, address);
            return new Shipment(code, description, weight, fee, address);
        }

        private static void AddAndReport(DeliveryCenter center, Shipment shipment)
        {
            Console.WriteLine(center.AddShipment(shipment)
                ? "Shipment Added Successfully."
                : "Could not add shipment (duplicate code or center is full).");
        }

        private static string ReadText(string prompt = "")
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }

        private static decimal ReadPositiveDecimal(string prompt)
        {
            decimal value;
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out value) && value > 0) return value;
                Console.WriteLine("Enter a number greater than 0.");
            }
        }

        private static decimal ReadNonNegativeDecimal(string prompt)
        {
            decimal value;
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out value) && value >= 0) return value;
                Console.WriteLine("Enter a number greater than or equal to 0.");
            }
        }
    }
}
