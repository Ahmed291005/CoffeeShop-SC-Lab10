using System;

public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
}

public class PaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine("Processing payment of " + amount);
    }
}

public class Menu
{
    public double CoffeePrice { get; private set; }
    public double SandwichPrice { get; private set; }

    public void UpdatePrices(double coffeePrice, double sandwichPrice)
    {
        CoffeePrice = coffeePrice;
        SandwichPrice = sandwichPrice;
    }
}

public class CoffeeShop
{
    private readonly Menu _menu = new Menu();
    private readonly IPaymentProcessor _paymentProcessor = new PaymentProcessor();

    public void UpdateMenu(double coffeePrice, double sandwichPrice)
    {
        _menu.UpdatePrices(coffeePrice, sandwichPrice);
    }

    public double CalculateTotal(bool wantsCoffee, bool wantsSandwich)
    {
        double total = 0;
        if (wantsCoffee) total += _menu.CoffeePrice;
        if (wantsSandwich) total += _menu.SandwichPrice;
        return total;
    }

    public void ProcessOrder(string customerName, bool wantsCoffee, bool wantsSandwich)
    {
        double total = CalculateTotal(wantsCoffee, wantsSandwich);
        Console.WriteLine("Order processed for " + customerName);
        Console.WriteLine("Total amount to pay: " + total);
        _paymentProcessor.ProcessPayment(total);
    }
}

public class Program
{
    public static void Main()
    {
        CoffeeShop shop = new CoffeeShop();
        shop.UpdateMenu(350, 500);
        shop.ProcessOrder("Ahmed", true, true);
        shop.ProcessOrder("Rana", true, false);
    }
}
