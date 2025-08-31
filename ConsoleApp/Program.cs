using static ConsoleApp.ListGenerator;
namespace ConsoleApp
{
    internal class Program
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        static void Main(string[] args)
        {
            #region Question (1)
            //int num1 = 10, num2 = 20;
            //Console.WriteLine("Before Swap (int): num1 = {0}, num2 = {1}", num1, num2);
            //Swap<int>(ref num1, ref num2);
            //Console.WriteLine("After Swap  (int): num1 = {0}, num2 = {1}", num1, num2);

            //Console.WriteLine();


            //string str1 = "Hello", str2 = "World";
            //Console.WriteLine("Before Swap (string): str1 = {0}, str2 = {1}", str1, str2);
            //Swap<string>(ref str1, ref str2);
            //Console.WriteLine("After Swap  (string): str1 = {0}, str2 = {1}", str1, str2);
            #endregion

            #region Question (2)
            /* ======== (1) ========= */
            //var Result = ProductList.GroupBy(p => p.Category).Select(g => new
            //{
            //    category = g.Key,
            //    AveragePrice = g.Average(a => a.UnitPrice)
            //}).OrderByDescending(o => o.AveragePrice);

            //foreach(var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            /* ======== (2) ========= */
            //var Result = ProductList.Where(p => p.Category == "Seafood").OrderByDescending(p => p.Category).Take(5);

            //foreach (var result in Result)
            //{
            //    Console.WriteLine(result);
            //}
            /* ======== (3) ========= */
            //var Result = CustomerList.Select(c => new
            //{
            //    CustomerName = c.CustomerName,
            //    TotalSpent = c.Orders.Sum(o => o.Total)
            //}).OrderByDescending(o => o.TotalSpent);

            //foreach(var result in Result)
            //{
            //    Console.WriteLine(result);
            //}
            /* ======== (4) ========= */
            //var Result = ProductList.Where(p => p.UnitsInStock == 0).OrderBy(p => p.ProductName).Select(p => p.ProductName);

            //foreach (var result in Result)
            //{
            //    Console.WriteLine(result);
            //}
            /* ======== (5) ========= */
            //var Result = CustomerList.Where(c => c.Orders.Count() > 10).Select(c => c.CustomerName);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            /* ======== (6) ========= */
            //var Result = ProductList.Where(p => p.Category == "Condiments");

            //foreach(var Product in Result)
            //{
            //    Console.WriteLine(Product);
            //}
            /* ======== (7) ========= */
            //var Result = ProductList.Where(p => p.ProductName.StartsWith("C"));

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item.ProductName);
            //}
            /* ======== (8) ========= */
            var Result = CustomerList.Where(c => c.Orders.Any(o => o.Total > 300));

            foreach(var item in Result)
            {
                Console.WriteLine(item);
            }
            #endregion
        }
    }
}
