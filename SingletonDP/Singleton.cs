namespace SingletonDP
{
    public sealed class Singleton
    {
        private static Singleton? _instance;
        private static readonly object _lock = new();
        
        private Singleton()
        {
            Console.WriteLine("Creating the Singleton instance...");
        }
        
        public static Singleton GetInstance()
        {
            // Singleton check for better performance
            if (_instance == null)
            {
                // Thread Safety or Mutual Exclusion                
                lock (_lock)
                {
                    // Singleton double check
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

        public void ShowMessage() => Console.WriteLine("\nHello from the Singleton object!\n");
    }
}
