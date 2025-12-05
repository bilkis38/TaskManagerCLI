// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


//id++ => dia ngeprint 1 lalu nambahin id jadi 2
//++id =>
//while itu karena harus adaa kondisi yang berhenti
//kalua pilihan nya lebih dari 2 (3,4) pakai while kalau pakai if else pilihan nya cuman 2


using TaskManagerCLI;


public class Program
{
   public static void Main(string[] args)
    {
        List<TaskItem> tasks = new List<TaskItem>();
        int id = 1;
        bool running = true;

        while (running)
        {
            Console.WriteLine("1. Add | 2. List | 3. Complete | 4. Exit ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Title: ");
                        tasks.Add(new TaskItem { Id = id++, Title = Console.ReadLine() });
                break;
                case"2":
                foreach (var t in tasks)
                    Console.WriteLine($"{t.Id}, {t.Title} - {(t.IsCompleted ? "Done" : "pending")}");
                break;
                    case "3":
                    Console.Write("Enter ID:");
                    int markId = int.Parse(Console.ReadLine());
                    tasks.Find(tasks => tasks.Id == markId)?.MarkComplete();
                break;
            case "4": running = false; break;
            }
        }
    }
}
