// Probe.Run();

Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);

Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
Console.WriteLine();

QuestBoard board = new QuestBoard(guild);

Quest floatQuest = new Quest(101, "Вернуть поплавок", 100, 30);
Console.WriteLine($"Поручение добавлено: {board.AddQuest(floatQuest)}");
Console.WriteLine($">>> №{floatQuest.Id}: {floatQuest.Title} <<<");

BoardGame carcassonne = new BoardGame("Каркассон", 2, 5, 45);
BoardGame uno = new BoardGame("Уно", 2, 10, 20);
BoardGame gloomhaven = new BoardGame("Gloomhaven", 1, 4, 120);

Catalog catalog = new Catalog("Каталог настольных игр");
catalog.AddGame(carcassonne);
catalog.AddGame(uno);
catalog.AddGame(gloomhaven);

Loan loan = new Loan(1);
Console.WriteLine($"Выдача: {loan.TryStart(carcassonne)}");
Console.WriteLine($"Завершение: {loan.TryFinish()}");
Console.WriteLine($"Повтор: {loan.TryFinish()}");

BoardGame newGame = new BoardGame("Монополия", 2, 6, 120);
catalog.AddGame(newGame);

List<BoardGame> games = catalog.GetGames();

Console.WriteLine($">>> {catalog.Name}: {catalog.GameCount} игр <<<");
if (games.Count > 0) {
    Console.WriteLine($"Первая: {games[0].Title}");
    Console.WriteLine($"Последняя: {games[games.Count - 1].Title}");
}

foreach (BoardGame game in games) {
    Console.WriteLine($"{game.Title}: {game.MinPlayers}-{game.MaxPlayers}, {game.PlayTimeMinutes} мин, рейтинг {game.Rating}");
}

Console.WriteLine($"Долгих игр (от 60 мин): {catalog.CountLongGames(60)}");

BoardGame? foundGame = catalog.FindGameByTitle("каркассон");
if (foundGame != null) {
    Console.WriteLine($"Найдена игра: {foundGame.Title}");
} else {
    Console.WriteLine("Игра не найдена.");
}

Console.WriteLine($"Удалён отсутствующий: {catalog.RemoveGame("Шашки")}");
Console.WriteLine($"Игр после проверок: {catalog.GameCount}");

carcassonne.SetRating(9.0);
Console.WriteLine($"Каркассон через список: {games[0].Rating}");
Console.WriteLine($"Назначение Сергея: {board.TryAssign(101, " сЕрГеЙ ")}");
Hero? assigned = floatQuest.AssignedHero;
if (assigned != null) {
    Console.WriteLine($"Исполнитель: {assigned.Name}");
}
Console.WriteLine($"Опыт после назначения: {sergey.Experience}");
Console.WriteLine($"Завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после завершения: {sergey.Experience}");
Console.WriteLine($"Повторное завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после повтора: {sergey.Experience}");
Console.WriteLine();
Console.WriteLine(floatQuest.GetInfo());
Console.WriteLine(sergey.GetInfo());