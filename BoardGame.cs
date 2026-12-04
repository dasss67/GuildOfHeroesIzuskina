public class BoardGame {
    public string Title;
    public int MinPlayers;
    public int MaxPlayers;
    public int PlayTimeMinutes;
    public double Rating;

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