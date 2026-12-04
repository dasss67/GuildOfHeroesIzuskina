Console.WriteLine("Hello, World!");
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

yaroslav.Health = 75;

Console.WriteLine(">>> Герой 1 <<<");
Console.WriteLine($"Имя: {yaroslav.Name}");
Console.WriteLine($"Здоровье: {yaroslav.Health}");
Console.WriteLine($"Уровень: {yaroslav.Level}");
Console.WriteLine($"Опыт: {yaroslav.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 2 <<<");
Console.WriteLine($"Имя: {anastasia.Name}");
Console.WriteLine($"Здоровье: {anastasia.Health}");
Console.WriteLine($"Уровень: {anastasia.Level}");
Console.WriteLine($"Опыт: {anastasia.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 3 <<<");
Console.WriteLine($"Имя: {artem.Name}");
Console.WriteLine($"Здоровье: {artem.Health}");
Console.WriteLine($"Уровень: {artem.Level}");
Console.WriteLine($"Опыт: {artem.Experience}");
Console.WriteLine();
Console.WriteLine("========== КАТАЛОГ НАСТОЛЬНЫХ ИГР ==========");
Console.WriteLine();

BoardGame carcassonne = new BoardGame("Каркассон", 2, 5, 45);
BoardGame uno = new BoardGame("Уно", 2, 10, 20);
BoardGame gloomhaven = new BoardGame("Gloomhaven", 1, 4, 120);

carcassonne.Rating = 7.8;
gloomhaven.Rating = 8.9;
Console.WriteLine(">>> Игра 1 <<<");
Console.WriteLine($"Название: {carcassonne.Title}");
Console.WriteLine($"Игроков: {carcassonne.MinPlayers}-{carcassonne.MaxPlayers}");
Console.WriteLine($"Время партии: {carcassonne.PlayTimeMinutes} мин");
Console.WriteLine($"Рейтинг: {carcassonne.Rating}");

Console.WriteLine();

Console.WriteLine(">>> Игра 2 <<<");
Console.WriteLine($"Название: {uno.Title}");
Console.WriteLine($"Игроков: {uno.MinPlayers}-{uno.MaxPlayers}");
Console.WriteLine($"Время партии: {uno.PlayTimeMinutes} мин");
Console.WriteLine($"Рейтинг: {uno.Rating}");

Console.WriteLine();

Console.WriteLine(">>> Игра 3 <<<");
Console.WriteLine($"Название: {gloomhaven.Title}");
Console.WriteLine($"Игроков: {gloomhaven.MinPlayers}-{gloomhaven.MaxPlayers}");
Console.WriteLine($"Время партии: {gloomhaven.PlayTimeMinutes} мин");
Console.WriteLine($"Рейтинг: {gloomhaven.Rating}");