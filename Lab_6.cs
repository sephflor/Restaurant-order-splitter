using System;
using System.Collections.Generic;
using System.Linq;

public class MenuItem
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    public MenuItem(string name, decimal price)
    {
        Name = name;
        if (price < 0)
        {
            throw new ArgumentException("Price cannot be negative.");
        }
        Price = price;
    }
}

public class Diner
{
    public string Name { get; set; }
    public List<MenuItem> Items { get; set; } = new List<MenuItem>();
    public decimal TipPercentage { get; set; } = 0;

    public Diner(string name)
    {
        Name = name;
    }

    public decimal Subtotal()
    {
        return Items.Sum(item => item.Price);
    }

    public decimal Total()
    {
        decimal subtotal = Subtotal();
        decimal tipAmount = subtotal * (TipPercentage / 100);
        return subtotal + tipAmount;
    }
}

public class RestaurantOrderSplitter
{
    public static void Main(string[] args)
    {
        List<MenuItem> menu = new List<MenuItem>();
        List<Diner> diners = new List<Diner>();

        // Input Menu Items
        Console.WriteLine("Enter menu items (name, price). Type 'done' when finished.");
        while (true)
        {
            Console.Write("Enter item name (or 'done'): ");
            string name = Console.ReadLine();
            if (name.ToLower() == "done")
                break;

            decimal price = GetValidDecimal("Enter item price: ");
            try
            {
                menu.Add(new MenuItem(name, price));
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        // Input Diners
        Console.WriteLine("\nEnter diner names. Type 'done' when finished.");
        while (true)
        {
            Console.Write("Enter diner name (or 'done'): ");
            string name = Console.ReadLine();
            if (name.ToLower() == "done")
                break;

            diners.Add(new Diner(name));
        }

        // Input Items for each Diner
        Console.WriteLine("\nAssign items to diners.  Enter diner name, then item name. Type 'done' when finished.");
        while (true)
        {
            Console.Write("Enter diner name (or 'done'): ");
            string dinerName = Console.ReadLine();
            if (dinerName.ToLower() == "done")
                break;

            Diner diner = diners.FirstOrDefault(d => d.Name.ToLower() == dinerName.ToLower());
            if (diner == null)
            {
                Console.WriteLine("Diner not found.");
                continue;
            }

            Console.Write("Enter item name: ");
            string itemName = Console.ReadLine();
            MenuItem item = menu.FirstOrDefault(m => m.Name.ToLower() == itemName.ToLower());
            if (item == null)
            {
                Console.WriteLine("Item not found.");
                continue;
            }

            diner.Items.Add(item);
        }

        // Handle shared items
        Console.Write("\nEnter shared item names (or 'done'): ");
        List<MenuItem> sharedItems = new List<MenuItem>();
        while (true)
        {
            Console.Write("Enter shared item name (or 'done'): ");
            string itemName = Console.ReadLine();
            if (itemName.ToLower() == "done")
                break;

            MenuItem item = menu.FirstOrDefault(m => m.Name.ToLower() == itemName.ToLower());
            if (item == null)
            {
                Console.WriteLine("Item not found.");
                continue;
            }
            sharedItems.Add(item);
        }
        AllocateSharedItems(diners, sharedItems);

        // Input Service Charge Percentage
        decimal serviceChargePercentage = GetValidDecimal("\nEnter service charge percentage: ");

        // Input Tip Percentage for each Diner
        foreach (var diner in diners)
        {
            diner.TipPercentage = GetValidDecimal($"Enter tip percentage for {diner.Name}: ");
        }

        // Calculate and Display Totals
        Console.WriteLine("\n--- Bill Summary ---");
        decimal totalBill = 0;
        foreach (var diner in diners)
        {
            decimal dinerSubtotal = diner.Subtotal();
            decimal serviceChargeAmount = dinerSubtotal * (serviceChargePercentage / 100);
            decimal dinerTotal = diner.Total() + serviceChargeAmount;

            Console.WriteLine($"{diner.Name}: Subtotal: ${dinerSubtotal:F2}, Service Charge: ${serviceChargeAmount:F2}, Tip: ${diner.Subtotal() * (diner.TipPercentage / 100):F2}, Total: ${dinerTotal:F2}");
            totalBill += dinerTotal;
        }

        Console.WriteLine($"\nTotal Bill: ${totalBill:F2}");
    }

    static decimal GetValidDecimal(string prompt)
    {
        decimal value;
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
    }

    static void AllocateSharedItems(List<Diner> diners, List<MenuItem> sharedItems)
    {
        if (diners.Count == 0)
        {
            Console.WriteLine("No diners to allocate shared items to.");
            return;
        }
        decimal pricePerDiner = 0;
        if (sharedItems.Count > 0)
        {
            pricePerDiner = sharedItems.Sum(item => item.Price) / diners.Count;
        }

        //Create a "Shared Item" to represent the split cost
        MenuItem splitItem = new MenuItem("Shared Items", pricePerDiner);

        foreach (var diner in diners)
        {
            //Add the split item to each diner's list
            for (int i = 0; i < sharedItems.Count; i++)
            {
                diner.Items.Add(splitItem);
            }
        }
    }
}
