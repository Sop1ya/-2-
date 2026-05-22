namespace кр_за_2_сем
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string picture = @"
░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░
░░░░░░░░░░▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄░░░░░░░░░
░░░░░░░░▄▀░░░░░░░░░░░░▄░░░░░░░▀▄░░░░░░░
░░░░░░░░█░░▄░░░░▄░░░░░░░░░░░░░░█░░░░░░░
░░░░░░░░█░░░░░░░░░░░░▄█▄▄░░▄░░░█░▄▄▄░░░
░▄▄▄▄▄░░█░░░░░░▀░░░░▀█░░▀▄░░░░░█▀▀░██░░
░██▄▀██▄█░░░▄░░░░░░░██░░░░▀▀▀▀▀░░░░██░░
░░▀██▄▀██░░░░░░░░▀░██▀░░░░░░░░░░░░░▀██░
░░░░▀████░▀░░░░▄░░░██░░░▄█░░░░▄░▄█░░██░
░░░░░░░▀█░░░░▄░░░░░██░░░░▄░░░▄░░▄░░░██░
░░░░░░░▄█▄░░░░░░░░░░░▀▄░░▀▀▀▀▀▀▀▀░░▄▀░░
░░░░░░█▀▀█████████▀▀▀▀████████████▀░░░░
░░░░░░████▀░░███▀░░░░░░▀███░░▀██▀░░░░░░
░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░";
            Console.WriteLine(picture);
            Console.WriteLine();
            Console.WriteLine();
            string picture2 = @"
───────────────────────────────────────
───▐▀▄───────▄▀▌───▄▄▄▄▄▄▄─────────────
───▌▒▒▀▄▄▄▄▄▀▒▒▐▄▀▀▒██▒██▒▀▀▄──────────
──▐▒▒▒▒▀▒▀▒▀▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▀▄────────
──▌▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▄▒▒▒▒▒▒▒▒▒▒▒▒▀▄──────
▀█▒▒▒█▌▒▒█▒▒▐█▒▒▒▀▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▌─────
▀▌▒▒▒▒▒▒▀▒▀▒▒▒▒▒▒▀▀▒▒▒▒▒▒▒▒▒▒▒▒▒▒▐───▄▄
▐▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▌▄█▒█
▐▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒█▒█▀─
▐▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒█▀───
▐▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▌────
─▌▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▐─────
─▐▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▌─────
──▌▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▐──────
──▐▄▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▄▌──────
────▀▄▄▀▀▀▀▀▄▄▀▀▀▀▀▀▀▄▄▀▀▀▀▀▄▄▀────────";
            Console.WriteLine(picture2);
            Console.WriteLine();
            Console.WriteLine();

            Storage<Quest> questStorage = new Storage<Quest>();
            questStorage.OnItemAdded += ObrabotchikZagruzki;
            questStorage.OnItemSelected += ObrabotchikVybora; 

            Console.WriteLine("Загрузка квестов из файла quests.txt...");
            await LoadQuestsAsync("quests.txt", questStorage);
            Console.WriteLine("Загрузка завершена.\n");

            List<Quest> allQuests = questStorage.GetAll();

            //Console.WriteLine("Демонстрация ленивой выборки активных квестов ");

            ActiveQuestFilter activeFilter = new ActiveQuestFilter();
            LazyQuestEnumerable activeQuests = new LazyQuestEnumerable(allQuests, activeFilter, questStorage);


            Console.WriteLine("Создана ленивая выборка активных квестов.");
            Console.WriteLine("До перебора квесты ещё не выбраны.\n");

            Console.WriteLine("   Начинаем перебор активных квестов:");
            activeQuests.ProcessSelected();

            Console.WriteLine();

            Console.WriteLine("   Дорогие квесты  ");

            ExpensiveQuestFilter expensiveFilter = new ExpensiveQuestFilter();
            LazyQuestEnumerable expensiveQuests = new LazyQuestEnumerable(allQuests, expensiveFilter, questStorage);

            expensiveQuests.ProcessSelected();

            Console.WriteLine("\nНажмите энтр для выхода...");
            Console.ReadLine();
        }
        static void ObrabotchikZagruzki(Quest квест, string message)
        {
            Console.WriteLine($"  {message}");
        }

        static void ObrabotchikVybora(Quest квест, string message)
        {
            Console.WriteLine($"  {message}");
        }

        static async Task LoadQuestsAsync(string filePath, Storage<Quest> storage)
        {
            try
            {
                string[] lines = await File.ReadAllLinesAsync(filePath);

                foreach (string line in lines)
                {
                    string[] parts = line.Split(';');
             
                    if (parts.Length == 3)
                    {
                        string name = parts[0].Trim();
                        string status = parts[1].Trim();

                        if (int.TryParse(parts[2].Trim(), out int reward))
                        {
                            Quest quest = new Quest(name, status, reward);
                            storage.Add(quest); 
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}


