using Linq_Aggregration_Querying;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqAssignment
{
    class Program
    {
        static void Main(string[] args)
        {

            var people = new List<Person>
            {
                new Person{Id=1, Name="Alice",  Age=30, Email="alice@example.com"},
                new Person{Id=2, Name="Bob",    Age=25, Email=null},
                new Person{Id=3, Name="Charlie",Age=35, Email="charlie@example.com"},
                new Person{Id=4, Name="Diana",  Age=40, Email="diana@example.com"}
            };

            var orders = new List<Order>
            {
                new Order{OrderId=1, PersonId=1, Amount=100m, OrderDate=DateTime.Parse("2025-01-15")},
                new Order{OrderId=2, PersonId=2, Amount=50m,  OrderDate=DateTime.Parse("2025-02-20")},
                new Order{OrderId=3, PersonId=1, Amount=75m,  OrderDate=DateTime.Parse("2025-03-05")},
                new Order{OrderId=4, PersonId=3, Amount=120m, OrderDate=DateTime.Parse("2025-03-15")},
                new Order{OrderId=5, PersonId=4, Amount=200m, OrderDate=DateTime.Parse("2025-04-10")}
            };

            // 1) Aggregation Operations
            Console.WriteLine("1) Aggregation Operations\n");

            // Total orders and sum of amounts per person
            Console.WriteLine("Total orders and sum of amounts per person:");
            var ordersByPerson = from p in people
                                 join o in orders on p.Id equals o.PersonId into grp
                                 select new
                                 {
                                     Person = p.Name,
                                     OrderCount = grp.Count(),
                                     TotalAmount = grp.Sum(x => x.Amount)
                                 };

            foreach (var item in ordersByPerson)
            {
                // format amounts to 2 decimal places
                Console.WriteLine($"{item.Person}: Orders={item.OrderCount}, TotalAmount={item.TotalAmount:F2}");
            }

            Console.WriteLine();

            // Average order amount for people older than 30
            var peopleOver30Ids = people.Where(p => p.Age > 30).Select(p => p.Id).ToList();
            var avgForOver30 = orders.Where(o => peopleOver30Ids.Contains(o.PersonId))
                                     .Select(o => o.Amount)
                                     .DefaultIfEmpty(0m)
                                     .Average();
            Console.WriteLine($"Average order amount for people older than 30: {avgForOver30:F2}\n");

            // Min, Max, Avg order amount per person
            Console.WriteLine("Min, Max, Avg order amount per person:");
            var statsPerPerson = from p in people
                                 join o in orders on p.Id equals o.PersonId into grp
                                 select new
                                 {
                                     Person = p.Name,
                                     Count = grp.Count(),
                                     Min = grp.Any() ? grp.Min(x => x.Amount) : 0m,
                                     Max = grp.Any() ? grp.Max(x => x.Amount) : 0m,
                                     Avg = grp.Any() ? grp.Average(x => x.Amount) : 0m
                                 };

            foreach (var s in statsPerPerson)
            {
                Console.WriteLine($"{s.Person}: Count={s.Count}, Min={s.Min:F2}, Max={s.Max:F2}, Avg={s.Avg:F2}");
            }

            Console.WriteLine("\n------------------------------------------------\n");

            // 2) Element Operators
            Console.WriteLine("2) Element Operators\n");

            // single order on March 5, 2025
            var targetDate = DateTime.Parse("2025-03-05").Date;
            var ordersOnDate = orders.Where(o => o.OrderDate.Date == targetDate).ToList();
            if (ordersOnDate.Count == 1)
            {
                var o = ordersOnDate.Single();
                Console.WriteLine($"Single order on {targetDate:dd-MM-yyyy}: OrderId={o.OrderId}, PersonId={o.PersonId}, Amount={o.Amount:F2}");
            }
            else if (ordersOnDate.Count == 0)
            {
                Console.WriteLine($"No order found on {targetDate:dd-MM-yyyy}");
            }
            else
            {
                Console.WriteLine($"Multiple orders found on {targetDate:dd-MM-yyyy} (not a single).");
            }

            // first order with amount > 150 or message
            var firstGt150 = orders.FirstOrDefault(o => o.Amount > 150m);
            if (firstGt150 != null)
            {
                Console.WriteLine($"First order with amount > 150: OrderId={firstGt150.OrderId}, Amount={firstGt150.Amount:F2}");
            }
            else
            {
                Console.WriteLine("No order with amount > 150 found.");
            }

            Console.WriteLine("\n------------------------------------------------\n");

            // 3) Quantifier Operators
            Console.WriteLine("3) Quantifier Operators\n");

            // check if all people have placed at least one order
            bool allHaveOrders = people.All(p => orders.Any(o => o.PersonId == p.Id));
            Console.WriteLine($"All people have placed at least one order: {allHaveOrders}");

            // check if any order amount > 250
            bool anyGt250 = orders.Any(o => o.Amount > 250m);
            Console.WriteLine($"Any order amount > 250: {anyGt250}");

            Console.WriteLine("\n------------------------------------------------\n");

            // 4) Collection Conversion
            Console.WriteLine("4) Collection Conversion\n");

            // Convert list of orders into Dictionary<string, List<Order>> where key = person's name
            var ordersDict = orders
                .GroupBy(o => o.PersonId)
                .ToDictionary(
                    g => people.First(p => p.Id == g.Key).Name,
                    g => g.ToList()
                );

            // Display number of orders each person has
            foreach (var p in people)
            {
                int count = ordersDict.ContainsKey(p.Name) ? ordersDict[p.Name].Count : 0;
                Console.WriteLine($"{p.Name}: {count} order(s)");
            }

            Console.WriteLine("\n(Press Enter to exit)");
            Console.ReadLine();
        }
    }
}
