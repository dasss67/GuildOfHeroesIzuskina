// Probe.Run();

Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.Heroes.Add(yaroslav);
guild.Heroes.Add(anastasia);
guild.Heroes.Add(artem);
guild.Heroes.Add(alexander);
guild.Heroes.Add(sergey);

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.Heroes.Count}");

if (guild.Heroes.Count > 0) {
    Console.WriteLine($"Первый: {guild.Heroes[0].Name}");
    Console.WriteLine($"Последний: {guild.Heroes[guild.Heroes.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in guild.Heroes) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

int strongCount = 0;
foreach (Hero hero in guild.Heroes) {
    if (hero.Health >= 120) {
        strongCount += 1;
    }
}
Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {strongCount}");

if (guild.Heroes.Count > 0) {
    Hero strongest = guild.Heroes[0];
    foreach (Hero hero in guild.Heroes) {
        if (hero.Health > strongest.Health) {
            strongest = hero;
        }
    }
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}


BoardGame carcassonne = new BoardGame("Каркассон", 2, 5, 45);
BoardGame uno = new BoardGame("Уно", 2, 10, 20);
BoardGame gloomhaven = new BoardGame("Gloomhaven", 1, 4, 120);

List<BoardGame> games = new List<BoardGame>();
games.Add(carcassonne);
games.Add(uno);
games.Add(gloomhaven);

Console.WriteLine();
Console.WriteLine($">>> Каталог: {games.Count} игр <<<");
if (games.Count > 0) {
    Console.WriteLine($"Первая: {games[0].Title}");
    Console.WriteLine($"Последняя: {games[games.Count - 1].Title}");
}

foreach (BoardGame game in games) {
    Console.WriteLine($"{game.Title}: {game.MinPlayers}-{game.MaxPlayers}, {game.PlayTimeMinutes} мин, рейтинг {game.Rating}");
}

BoardGame newGame = new BoardGame("Монополия", 2, 6, 120);
games.Add(newGame);

int longGames = 0;
foreach (BoardGame game in games) {
    if (game.PlayTimeMinutes >= 60) {
        longGames += 1;
    }
}
Console.WriteLine($"Долгих игр (от 60 мин): {longGames}");

carcassonne.SetRating(9.0);
Console.WriteLine($"Каркассон через список: {games[0].Rating}");