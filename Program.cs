using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using static ASSLINQ.ListGenerators;
namespace CS_LINQ_A02;

internal class Program
{
    static void Main()
    {
        #region LINQ - Element Operators
        /* 1 */
        //ProductList.FirstOrDefault(p => p.UnitsInStock == 0)?.Print();
        /* 2 */
        //ProductList.FirstOrDefault(p => p.UnitPrice > 1000)?.Print();
        /* 3 */
        //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //Arr.Where(x => x > 5).Skip(1).FirstOrDefault().Print();
        #endregion

        #region LINQ - Aggregate Operators
        /* 1 */
        //int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //Arr2.Count(n => n % 2 != 0).Print();
        /* 2 */
        //CustomerList.Select(c => new { c.CustomerID, NumberOfOrders = c.Orders.Length }).Print();
        /* 3 */
        //ProductList.GroupBy(p => p.Category).Select(c => new { Category = c.Key, CountOfProducts = c.Count() }).Print();
        /* 4 */
        //int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //Arr3.Sum().Print();
        /* 5 */
        //dictionary_english.Select(line => line.Length).Sum().Print();
        /* 6 */
        //dictionary_english.Select(line => line.Length).Min().Print();
        /* 7 */
        //dictionary_english.Select(line => line.Length).Max().Print();
        /* 8 */
        //dictionary_english.Select(line => line.Length).Average().Print();
        /* 9 */
        //ProductList.AggregateBy(obj => obj.Category, g => 0m, (acc, next) => acc + next.UnitsInStock).Print();
        /* 10 */
        //ProductList.AggregateBy(obj => obj.Category, g => decimal.MaxValue, (curr, next) => curr < next.UnitPrice ? curr : next.UnitPrice).Print();
        /* 11 */
        //var result = from p in ProductList
        //             group p by p.Category into g
        //             let output = new 
        //             {
        //                 Category = g.Key,
        //                 MinPrice = g.Min(p => p.UnitPrice)
        //             } 
        //             select output;
        //result.Print();
        /* 12 */
        //ProductList.AggregateBy(obj => obj.Category, g => 0m, (curr, next) => curr > next.UnitPrice ? curr : next.UnitPrice).Print();
        /* 13 */
        //ProductList.GroupBy(p => p.Category)
        //        .SelectMany(g =>
        //        {
        //            var maxPrice = g.Max(p => p.UnitPrice);
        //            return g.Where(p => p.UnitPrice == maxPrice);
        //        }).Print();
        /* 14 */
        //ProductList.GroupBy(p => p.Category)
        //        .Select(p => new { Category = p.Key, AveragePrice = p.Average(p => p.UnitPrice) }).Print();
        #endregion

        #region LINQ - Set Operators
        /* 1 */
        //ProductList.Select(p => p.Category).Distinct().Print();
        /* 2 */
        //ProductList.Select(p => p.ProductName.First()).Union(CustomerList.Select(c=>c.CustomerName.First())).Print();
        /* 3 */
        //ProductList.Select(p => p.ProductName.First()).Intersect(CustomerList.Select(c => c.CustomerName.First())).Print();
        /* 4 */
        //ProductList.Select(p => p.ProductName.First()).Except(CustomerList.Select(c => c.CustomerName.First())).Print();
        /* 5 */
        //ProductList.Select(p => p.ProductName.TakeLast(3).ToString()).Concat(CustomerList.Select(c => c.CustomerName.TakeLast(3).ToString())).Print();
        //ProductList.Select(p => p.ProductName.Substring(p.ProductName.Length - 3))
        //    .Concat(CustomerList.Select(c => c.CustomerName.Substring(c.CustomerName.Length - 3))).Print();
        #endregion

        #region LINQ - Partitioning Operators
        /* 1 */
        //CustomerList.Where(c => c.Region == "WA").SelectMany(o => o.Orders).Take(3).Print();
        /* 2 */
        //CustomerList.Where(c => c.Region == "WA").SelectMany(o => o.Orders).Skip(2).Print();
        /* 3 */
        //int[] numbers1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //numbers1.TakeWhile((n, i) => n > i).Print();
        /* 4 */
        //int[] numbers2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //numbers2.SkipWhile(n => n % 3 != 0).Print();
        /* 5 */
        //int[] numbers3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //numbers3.SkipWhile((n, i) => n > i).Print();
        #endregion

        #region LINQ - Quantifiers
        /* 1 */
        //dictionary_english.Any(w => w.Contains("ei")).Print();
        /* 2 */
        //var res = ProductList.GroupBy(p => p.Category).Where(g => g.Any(p => p.UnitsInStock == 0));
        //foreach (var item in res)
        //{
        //    Console.WriteLine($"Category: {item.Key}");
        //    item.Print();
        //}
        /* 3 */
        //var res = ProductList.GroupBy(p => p.Category).Where(g => g.All(p => p.UnitsInStock != 0));
        //foreach (var item in res)
        //{
        //    Console.WriteLine($"Category: {item.Key}");
        //    item.Print();
        //}
        #endregion

        #region LINQ – Grouping Operators
        /* 1 */
        //List<int> numbers = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15];
        //var result = numbers.GroupBy(n=>n%5).Select(g => new
        //{
        //    Remainder = g.Key,
        //    Numbers = g.ToList()
        //});

        //foreach (var group in result)
        //{
        //    Console.WriteLine($"Remainder: {group.Remainder}");
        //    group.Numbers.Print();
        //}
        /* 2 */
        //var reslut = dictionary_english.GroupBy(x => char.ToUpper(x.First())).Select(g => new
        //{
        //    FirstLetter = g.Key,
        //    Words = g.ToList()
        //});
        //foreach (var group in reslut)
        //{
        //    Console.WriteLine($"First Letter: {group.FirstLetter}");
        //    group.Words.Print();
        //}
        /* 3 */
        //string[] Arr = { "from", "salt", "earn", "last", "near", "form" };
        //var result = Arr.GroupBy(w => w, new StringComparer());
        //foreach (var item in result)
        //{
        //    item.Print();
        //    Console.WriteLine("....");
        //}
        #endregion

        #region LINQ – Transformation Operators
        /* 1 */
        //ProductList.Select(p => p.ProductName).Print();
        /* 2 */
        //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
        //words.Select(w => new { Upercase = w.ToUpper(), Lowercase = w.ToLower() }).Print();
        /* 3 */
        //ProductList.Select(p => new
        //{
        //    p.ProductID,
        //    p.ProductName,
        //    Price = p.UnitPrice,
        //    p.UnitsInStock,
        //    p.Category,
        //}).Print();
        /* 4 */
        //int[] Arr5 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //Arr5.Select((v, i) => new
        //{
        //    value = v,
        //    MatcheIndex = v == i
        //}).Print();
        #endregion

        Console.ReadKey();
    }
}

class StringComparer : IEqualityComparer<string>
{
    public bool Equals(string x, string y)
    {
        if (x == null || y == null) return false;
        var sortedX = String.Concat(x.Trim().OrderBy(c => c));
        var sortedY = String.Concat(y.Trim().OrderBy(c => c));
        return sortedX == sortedY;
    }

    public int GetHashCode(string obj)
    {
        if (obj == null) return 0;
        return String.Concat(obj.Trim().OrderBy(c => c)).GetHashCode();
    }

}
static class Helper
{
    public static void Print<T>(this IEnumerable<T> collection)
    {
        if(collection is string str) Console.WriteLine(str);
        else
            foreach (var item in collection)
                Console.WriteLine(item);
    }
    public static void Print(this object item) => Console.WriteLine(item);
}
