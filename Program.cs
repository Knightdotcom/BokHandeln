using BokHandeln.MANAGER;
using BokHandeln.Model;

internal class Program
{
    static void Main(string[] args)
    {
        ConsoleKeyInfo cki;
        bool stayInMenu = true;
        bool programRunning = true;
        while (programRunning)
        {
            Console.Clear();
            User.Welcome();
            var menuChoice = InputReader.SingleKey(7);
            switch (menuChoice)
            {
                //1: Check stock 2: Update stock 3: Add data 4: Remove data 6: Close program"
                case '1':
                    Console.Clear();
                    using (var context = new BokHandelnContext())
                    {
                        int? storeIdOut;
                        Collector.StockStatus(context, "Please select which store to check stock status for.", out storeIdOut);
                        User.AnyKeyReturn();
                    }
                    break;
                case '2':
                    Console.Clear();
                    using (var context = new BokHandelnContext())
                    {
                        MenuFunction.UpdateStock(context);
                        User.AnyKeyReturn();
                    }
                    break;
                case '3':
                    Console.Clear();
                    using (var context = new BokHandelnContext())
                    {
                        MenuFunction.AddData(context);
                        User.AnyKeyReturn();
                    }
                    break;
                case '4':
                    Console.Clear();
                    using (var context = new BokHandelnContext())
                    {
                        MenuFunction.RemoveData(context);
                        User.AnyKeyReturn();
                    }
                    break;
                case '5':
                    Console.Clear();
                    using (var context = new BokHandelnContext())
                    {
                        MenuFunction.UpdateData(context);
                        User.AnyKeyReturn();
                    }
                    break;
                case '6':
                    Console.Clear();
                    using (var context = new BokHandelnContext())
                    {
                        Console.WriteLine("What do you want to list?\n1: Books\n2: Authors");
                        var choice = InputReader.SingleKey(2);
                        switch (choice)
                        {
                            case '1':
                                Console.Clear();
                                Collector.ListBooks(context);
                                break;
                            case '2':
                                Console.Clear();
                                Collector.ListAuthors(context);
                                break;
                        }
                        User.AnyKeyReturn();
                        Console.Clear();
                    }
                    break;
                case '7':
                    programRunning = false;
                    break;
            }
        }
    }
}