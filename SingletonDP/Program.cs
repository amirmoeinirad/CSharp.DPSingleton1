
// Amir Moeini Rad
// September 2025

// The Singleton Design Pattern
// Version: 1.0

// In this pattern, a class has only one instance.
// This is useful when exactly one object is needed to coordinate actions across the application.

// Mechanisms to implement the Singleton Pattern:
// 1) Private static field: Points to the single instance of the Singleton class.
// 2) Private constructor: Prevents instantiation from outside the class.
// 3) Public static method/property: To access the instance globally.
// 4) Thread safety.
// 5) Lazy initialization: The instance is created only when it is first needed.
// 6) The singleton class is sealed to prevent modifications in inheriting (child) classes.

namespace SingletonDP
{        
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("The Singleton Design Pattern in C#.NET.");
            Console.WriteLine("---------------------------------------\n");

            // We cannot create an instance of Singleton directly because its constructor is private.            
            Singleton s1 = Singleton.GetInstance();
            s1.ShowMessage();

            Singleton s2 = Singleton.GetInstance();            
            s2.ShowMessage();

            Console.WriteLine("Are s1 and s2 the same? " + (ReferenceEquals(s1, s2) ? "Yes" : "No"));
            Console.WriteLine("\nDone.");
        }
    }
}
