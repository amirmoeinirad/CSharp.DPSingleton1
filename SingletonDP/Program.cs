
// Amir Moeini Rad
// September 2025

// Main Concept: The Singleton Design Pattern
// Version: 1.0

// In this pattern, a class has only one instance.
// This is useful when exactly one object is needed to coordinate actions across the application.
// Examples include database connections pool, logging manager, and configuration settings manager.

// Mechanisms to implement the Singleton Pattern:
// 1) Private static field: Holds the single instance of the Singleton class.
// 2) Private constructor: Prevents instantiation from outside the class.
// 3) Public static method/property: To access the instance.
// 4) Thread safety.
// 5) Lazy initialization: The instance is created only when it is first needed.
// 6) Global access point: The singleton instance can be accessed globally via a public method/property.
// 7) The singleton class is sealed to prevent modifications in inheriting (child) classes.


namespace SingletonDP
{
    public sealed class Singleton
    {                                    
        // Since the accessor method 'GetInstance()' is static, it cannot access an instance field.
        // It is private so that it cannot be accessed directly from outside the class.
        private static Singleton? _instance;


        // One fixed lock object for the entire application lifetime,
        // which is essential for correct thread-safe locking.
        private static readonly object _lock = new();


        // No one can create the Singleton object from outside the class.
        private Singleton() 
        {
            Console.WriteLine("Creating the Singleton instance...");            
        }

        
        // This method provides a global access point to the Singleton instance.        
        public static Singleton GetInstance()
        {
            // Singleton check for better performance
            if (_instance == null)
            {                
                // Thread Safety or Mutual Exclusion
                // The 'lock' keyword ensures that only one thread can enter this block at a time.
                lock (_lock)
                {                    
                    // Singleton check
                    if (_instance == null)
                    {
                        _instance = new Singleton();
                        Console.WriteLine("Singleton object created.");
                    }                    
                }
            }
            else
            {
                Console.WriteLine("The Singleton instance already exists!");
            }            
            return _instance;
        }

        
        public void ShowMessage() => Console.WriteLine("Hello from the Singleton object!\n");
    }

    
    ///////////////////////////////////////////
    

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
