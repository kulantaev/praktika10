using System;
abstract class Animal
{
    public string Name { get; set; }
    public abstract void Speak();
}
class Cat : Animal
{
    public Cat() => Name = "Кошка";
    public override void Speak() => Console.WriteLine("Мяу");
}
class BankAccount
{
    private decimal _balance;
    public void Deposit(decimal amount) => _balance += amount;
    public decimal GetBalance() => _balance;
}
class Program
{
    static void Main()
    {
        Animal cat = new Cat();
        cat.Speak();
        BankAccount acc = new BankAccount();
        acc.Deposit(500);
        Console.WriteLine($"Баланс: {acc.GetBalance()}");
    }
}