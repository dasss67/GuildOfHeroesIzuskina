public class BoardGame {
    public string Title;
    public int MinPlayers;
    public int MaxPlayers;
    public int PlayTimeMinutes;
    private double _rating;

public double Rating {
    get {
        return _rating;
    }

    private set {
        if (value < 0 || value > 10) {
            return;
        }

        _rating = value;
    }
}

    public BoardGame(string title, int minPlayers, int maxPlayers, int playTimeMinutes) {
        Title = title;
        MinPlayers = minPlayers;
        MaxPlayers = maxPlayers;
        PlayTimeMinutes = playTimeMinutes;
        Rating = 0.0;
    }
    public BoardGame(string title, int minPlayers, int maxPlayers, int playTimeMinutes) {
    Rating = 0.0;   // задаётся автоматически
}
public void SetRating(double rating) {
    if (rating < 0 || rating > 10) {
        return;
    }

    Rating = rating;
}
}