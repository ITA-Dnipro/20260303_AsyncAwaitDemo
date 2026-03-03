namespace _20260303_AsyncAwaitDemo
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //DateTime res = await ShowTime(35);

            Task<DateTime> timeTask = ShowTime(35);

            while (!Console.KeyAvailable)
            {
                Console.Write(".");
                Thread.Sleep(500); // Simulate work
            }
            Console.ReadKey();

            Console.WriteLine();
            DateTime res = await timeTask;
            Console.WriteLine($"Filnal time: {res.ToString()}");
            Console.Write("End of Main. Press any key to continue...");

            
            Console.ReadKey();


            Stream s1;
        }

        public static async Task<DateTime> ShowTime(int k)
        {
            DateTime result = DateTime.Now;

            for (int i = 0; i<k; i++)
            {
                int oldX = Console.CursorLeft;
                int oldY = Console.CursorTop;

                int id = Thread.CurrentThread.ManagedThreadId;
                Console.SetCursorPosition(60, 4);
                Console.Write($"                                          ");
                Console.SetCursorPosition(60, 4);
                result = DateTime.Now;
                Console.Write($"{result.ToString()}, TheadId: {id}");

                Console.SetCursorPosition(oldX, oldY);

                //Thread.Sleep(1000); // Simulate work
                await Task.Delay(1000); // Simulate work
            }

            return result;
        }

    }
}
