class Program
{
    static void Main(string[] args)
    {
        List<Product> catalog = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 15 },
            new Product { Id = 2, Name = "Mouse", Category = "Electronics", Price = 25, Stock = 50 },
            new Product { Id = 3, Name = "Keyboard", Category = "Electronics", Price = 75, Stock = 0 },
            new Product { Id = 4, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 40 },
            new Product { Id = 5, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 10 },
            new Product { Id = 6, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 5 }
        };

        // Task 01: Using Func<Product, bool> to pass dynamic filter conditions that return true/false
        Console.WriteLine("Electronics Products:");
        var electronics = StoreHelper.SearchProducts(catalog, p => p.Category == "Electronics");
        foreach (var p in electronics) Console.WriteLine($"{p.Name} - ${p.Price}");

        Console.WriteLine("\nCheaper than $50:");
        var cheap = StoreHelper.SearchProducts(catalog, p => p.Price < 50);
        foreach (var p in cheap) Console.WriteLine($"{p.Name} - ${p.Price}");

        Console.WriteLine("\nIn Stock:");
        var inStock = StoreHelper.SearchProducts(catalog, p => p.Stock > 0);
        foreach (var p in inStock) Console.WriteLine($"{p.Name} (Stock: {p.Stock})");

        Console.WriteLine("\nClothing under $100:");
        var cheapClothing = StoreHelper.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
        foreach (var p in cheapClothing) Console.WriteLine($"{p.Name} - ${p.Price}");

        // Task 3.1: Using Action<Product> because we only print product details without returning a value
        Console.WriteLine("\nShort Report:");
        StoreHelper.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

        Console.WriteLine("\nDetailed Report:");
        StoreHelper.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

        // Task 3.2: Using Func<Product, string> to transform each Product object into a formatted string
        Console.WriteLine("\nSummary List:");
        var summaries = StoreHelper.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
        foreach (var s in summaries) Console.WriteLine(s);

        Console.WriteLine("\nPrice Labels:");
        var labels = StoreHelper.TransformProducts(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
        foreach (var l in labels) Console.WriteLine(l);

        // Task 3.3: Using Predicate<Product> as a built-in delegate for boolean condition checking
        Console.WriteLine("\nLow-Stock Alert:");
        var lowStock = StoreHelper.FilterProducts(catalog, p => p.Stock < 20);
        foreach (var p in lowStock) Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
    }
}