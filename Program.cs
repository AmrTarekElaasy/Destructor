using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parameterized_Constructor
{
    class clsPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public string PhoneNumber { get; set; }

        public clsPerson()
        {
            Name = "Unknown";
            Age = 0;
            PhoneNumber = "000-000-000-000";
        }
        public clsPerson(string Name, int Age, string PhoneNumber)
        {
            this.Name = Name;
            this.Age = Age;
            this.PhoneNumber = PhoneNumber;
        }
        ~clsPerson()
        {
            Console.WriteLine("Destructor Called.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            clsPerson Person1 = new clsPerson("Amr", 20, "123-456-7890");
            clsPerson Person2 = new clsPerson();

            Console.WriteLine($"Name: {Person1.Name}, Age: {Person1.Age}, Phone Number: {Person1.PhoneNumber}");
            Console.WriteLine($"Name: {Person2.Name}, Age: {Person2.Age}, Phone Number: {Person2.PhoneNumber}");
        }
    }
}
