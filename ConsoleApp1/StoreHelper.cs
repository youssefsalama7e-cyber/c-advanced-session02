public static class StoreHelper
{
    public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new List<Product>();
        foreach (Product p in products)
        {
            if (filter(p))
            {
                result.Add(p);
            }
        }
        return result;
    }

    public static void PrintReport(List<Product> products, Action<Product> printAction)
    {
        foreach (Product p in products)
        {
            printAction(p);
        }
    }

    public static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
    {
        List<string> result = new List<string>();
        foreach (Product p in products)
        {
            result.Add(transform(p));
        }
        return result;
    }

    public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
    {
        List<Product> result = new List<Product>();
        foreach (Product p in products)
        {
            if (condition(p))
            {
                result.Add(p);
            }
        }
        return result;
    }
}
