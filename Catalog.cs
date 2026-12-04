public class Catalog {
    private List<BoardGame> _games = new List<BoardGame>();

    public string Name { get; private set; }

    public int GameCount {
        get { return _games.Count; }
    }

    public Catalog(string name) {
        Name = name;
    }

    public bool AddGame(BoardGame game) {
        if (FindGameByTitle(game.Title) != null) {
            return false;
        }
        _games.Add(game);
        return true;
    }

    public BoardGame? FindGameByTitle(string title) {
        if (string.IsNullOrWhiteSpace(title)) {
            return null;
        }
        string searchTitle = title.Trim();
        foreach (BoardGame game in _games) {
            if (string.Equals(game.Title, searchTitle, StringComparison.OrdinalIgnoreCase)) {
                return game;
            }
        }
        return null;
    }

    public bool RemoveGame(string title) {
        BoardGame? game = FindGameByTitle(title);
        if (game == null) {
            return false;
        }
        return _games.Remove(game);
    }

    public List<BoardGame> GetGames() {
        List<BoardGame> result = new List<BoardGame>();
        foreach (BoardGame game in _games) {
            result.Add(game);
        }
        return result;
    }

    public int CountLongGames(int minimum) {
        int count = 0;
        foreach (BoardGame game in _games) {
            if (game.PlayTimeMinutes >= minimum) {
                count += 1;
            }
        }
        return count;
    }
}