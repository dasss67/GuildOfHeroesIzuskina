public class Loan {
    public int Id { get; private set; }
    public BoardGame? Game { get; private set; }
    public bool IsFinished { get; private set; }

    public Loan(int id) {
        Id = id;
        Game = null;
        IsFinished = false;
    }

    public bool TryStart(BoardGame game) {
        if (IsFinished) {
            return false;
        }
        if (Game != null) {
            return false;
        }
        Game = game;
        return true;
    }

    public bool TryFinish() {
        if (IsFinished) {
            return false;
        }
        if (Game == null) {
            return false;
        }
        IsFinished = true;
        return true;
    }
}