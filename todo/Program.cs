using System;
using System.Linq;
using todo;

        AppDbContext context = new AppDbContext();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Vyberte akci:");
            Console.WriteLine("1. Zobrazit všechny úkoly");
            Console.WriteLine("2. Přidat nový úkol");
            Console.WriteLine("3. Upravit úkol");
            Console.WriteLine("4. Smazat úkol");
            Console.WriteLine("5. Konec");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowTasks(context);
                    break;

                case "2":
                    AddTask(context);
                    break;

                case "3":
                    EditTask(context);
                    break;

                case "4":
                    DeleteTask(context);
                    break;

                case "5":
                    return; // Ukončení aplikace

                default:
                    Console.WriteLine("Neplatná volba. Zkuste to znovu.");
                    break;
            }
        }
    

    // Zobrazí všechny úkoly
    static void ShowTasks(AppDbContext context)
    {
        Console.Clear();
        var tasks = context.Tasks.ToList();

        if (tasks.Count == 0)
        {
            Console.WriteLine("Nejsou žádné úkoly.");
        }
        else
        {
            foreach (var task in tasks)
            {
                Console.WriteLine($"Id: {task.Id}, Name: {task.Name}, Description: {task.Description}, Finished: {task.Finished}");
            }
        }

        Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat.");
        Console.ReadKey();
    }

    // Přidá nový úkol
    static void AddTask(AppDbContext context)
    {
        Console.Clear();
        Console.WriteLine("Zadejte název úkolu:");
        string name = Console.ReadLine();

        Console.WriteLine("Zadejte popis úkolu (nepovinné):");
        string description = Console.ReadLine();

        var task = new Ukol
        {
            Name = name,
            Description = string.IsNullOrWhiteSpace(description) ? null : description
        };

        context.Tasks.Add(task);
        context.SaveChanges();

        Console.WriteLine("Úkol byl přidán.");
        Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat.");
        Console.ReadKey();
    }

    // Upraví existující úkol
    static void EditTask(AppDbContext context)
    {
        Console.Clear();
        Console.WriteLine("Zadejte ID úkolu, který chcete upravit:");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var task = context.Tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                Console.WriteLine($"Název: {task.Name}");
                Console.WriteLine($"Popis: {task.Description}");
                Console.WriteLine($"Stav: {(task.Finished ? "Dokončeno" : "Nedokončeno")}");

                Console.WriteLine("\nZadejte nový název (nebo ponechte prázdné pro zachování):");
                string newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                    task.Name = newName;

                Console.WriteLine("Zadejte nový popis (nebo ponechte prázdné pro zachování):");
                string newDescription = Console.ReadLine();
                task.Description = string.IsNullOrWhiteSpace(newDescription) ? task.Description : newDescription;

                Console.WriteLine("Změnit stav úkolu na 'Dokončeno'? (y/n):");
                if (Console.ReadLine().ToLower() == "y")
                {
                    task.Finished = true;
                }

                context.SaveChanges();
                Console.WriteLine("Úkol byl upraven.");
            }
            else
            {
                Console.WriteLine("Úkol s tímto ID nebyl nalezen.");
            }
        }
        else
        {
            Console.WriteLine("Neplatné ID.");
        }

        Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat.");
        Console.ReadKey();
    }

    // Smaže úkol podle ID
    static void DeleteTask(AppDbContext context)
    {
        Console.Clear();
        Console.WriteLine("Zadejte ID úkolu, který chcete smazat:");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var task = context.Tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                context.Tasks.Remove(task);
                context.SaveChanges();
                Console.WriteLine("Úkol byl smazán.");
            }
            else
            {
                Console.WriteLine("Úkol s tímto ID nebyl nalezen.");
            }
        }
        else
        {
            Console.WriteLine("Neplatné ID.");
        }

        Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat.");
        Console.ReadKey();
    }