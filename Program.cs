namespace Banking
{
    interface IBank
    {
        public double Bank { get; set; }
        public double Debt { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName();
        public void DisplayInfo();
    }
    internal class Program
    {
        class Account : IBank
        {
            public double Bank { get; set; }
            public double Debt { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }

            public Account()
            {
                Bank = 0;
                Debt = 0;
                FirstName = string.Empty;
                LastName = string.Empty;

            }
            public Account(string First, string Last, double bank, double debt)
            {
                FirstName = First;
                LastName = Last;
                Bank = bank;
                Debt = debt;

            }
            public string FullName()
            {
                return FirstName + " " + LastName;
            }
            public void DisplayInfo()
            {
                Console.WriteLine("--------------");
                Console.WriteLine($"Account: {FullName()}");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Bank: {Bank}");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Debt: {Debt}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("--------------");
            }

        }
        static void Main(string[] args)
        {
            Account John = new Account("John", "Doe", 10000, 1000);
            John.DisplayInfo();
        }
    }
}