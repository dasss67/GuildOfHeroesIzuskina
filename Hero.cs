public void TakeDamage(int damage) {
    if (damage <= 0) {
        return;
    }

    Health -= damage;

    if (Health < 0) {
        Health = 0;
    }
    public void Heal(int amount) {
    if (amount <= 0) {
        return;
    }

    Health += amount;
}
public void GainExperience(int amount) {
    if (amount <= 0) {
        return;
    }

    Experience += amount;
}
public bool IsAlive() {
    return Health > 0;
}
public string GetInfo() {
    return $">>> {Name} <<<\n" +
           $"Здоровье: {Health}\n" +
           $"Уровень: {Level}\n" +
           $"Опыт: {Experience}";
}
}