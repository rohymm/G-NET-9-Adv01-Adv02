using System;
using System.Collections.Generic;

namespace G_NET_9_Adv01_and_Adv02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("G-NET-9-Adv01&&Adv02 - Rohym");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("Remove the /* and */ around the assignment you want to run.\n");

            /*
            // =================================================================
            // ADV 01: GENERICS ASSIGNMENT TEST
            // =================================================================
            Console.WriteLine(">>> RUNNING ADV 01: GENERICS <<<");

            // Testing Q2: Container
            Adv01_Generics.Container<string> nameContainer = new Adv01_Generics.Container<string>();
            nameContainer.Add("Rohym");
            Console.WriteLine("Container holds: " + nameContainer.Get());

            // Testing Q4: Swap
            int a = 10, b = 20;
            Adv01_Generics.GenericMethods.Swap(ref a, ref b);
            Console.WriteLine($"Swap: a={a}, b={b}");

            // Testing Q5: FindMax
            int[] numbers = { -10, -5, -30 };
            Console.WriteLine("Max is: " + Adv01_Generics.GenericMethods.FindMax(numbers)); 

            // Testing Q14: SafeList
            Adv01_Generics.SafeList<string> myList = new Adv01_Generics.SafeList<string>();
            myList.Add("Apple");
            Console.WriteLine("Item at index 5: " + (myList.Get(5) ?? "NULL"));

            // Testing Q20: Cache
            Adv01_Generics.Cache<int, string> userCache = new Adv01_Generics.Cache<int, string>();
            userCache.Add(1, "Admin", TimeSpan.FromSeconds(2));
            Console.WriteLine("Cache Contains 1? " + userCache.Contains(1));
            Console.WriteLine("Cache Get 1: " + userCache.Get(1));
            Console.WriteLine("\n\n");
            */


            /*
            // =================================================================
            // ADV 02: DELEGATES ASSIGNMENT TEST (ShopMaster)
            // =================================================================
            Console.WriteLine(">>> RUNNING ADV 02: DELEGATES <<<");

            List<Adv02_Delegates.Product> catalog = new List<Adv02_Delegates.Product>()
            {
                new Adv02_Delegates.Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
                new Adv02_Delegates.Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Adv02_Delegates.Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Adv02_Delegates.Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Adv02_Delegates.Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Adv02_Delegates.Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Adv02_Delegates.Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Adv02_Delegates.Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Adv02_Delegates.Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                new Adv02_Delegates.Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
            };

            // Task 01: Smart Product Search
            Console.WriteLine("--- Electronics ---");
            var electronics = Adv02_Delegates.StoreMethods.SearchProducts(catalog, p => p.Category == "Electronics");
            foreach (var p in electronics) Console.WriteLine($"{p.Name} - ${p.Price}");

            Console.WriteLine("\n--- Under $50 ---");
            var cheap = Adv02_Delegates.StoreMethods.SearchProducts(catalog, p => p.Price < 50);
            foreach (var p in cheap) Console.WriteLine($"{p.Name} - ${p.Price}");

            Console.WriteLine("\n--- In Stock ---");
            var inStock = Adv02_Delegates.StoreMethods.SearchProducts(catalog, p => p.Stock > 0);
            foreach (var p in inStock) Console.WriteLine($"{p.Name} ({p.Stock} available)");

            Console.WriteLine("\n--- Clothing Under $100 ---");
            var clothingCheap = Adv02_Delegates.StoreMethods.SearchProducts(catalog, p => p.Category == "Clothing" || p.Price < 100);
            foreach (var p in clothingCheap) Console.WriteLine($"{p.Name} - ${p.Price}");

            // Task 03: Custom Report Generator
            Console.WriteLine("\n--- Short Report ---");
            Adv02_Delegates.StoreMethods.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine("\n--- Detailed Report ---");
            Adv02_Delegates.StoreMethods.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

            Console.WriteLine("\n--- Summary List ---");
            var summaries = Adv02_Delegates.StoreMethods.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (var s in summaries) Console.WriteLine(s);

            Console.WriteLine("\n--- Price Labels ---");
            var labels = Adv02_Delegates.StoreMethods.TransformProducts(catalog, p => $"{p.Name}: " + (p.Price > 50 ? "Expensive!" : "Affordable"));
            foreach (var l in labels) Console.WriteLine(l);

            Console.WriteLine("\n--- Low-Stock Alert ---");
            var lowStock = Adv02_Delegates.StoreMethods.FilterProducts(catalog, p => p.Stock < 20);
            foreach (var p in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: {p.Stock} left!");
            }
            */
        }
    }

    // =================================================================
    // ADV 01: GENERICS
    // =================================================================
    namespace Adv01_Generics
    {
        #region Theoretical Answers
        /*
        Q1: What is a generic class? Why use generics?
        Ans: A generic class uses a placeholder <T> for data types instead of a specific type. We use generics for Code Reusability and Type Safety.

        Q13: What does the 'default' keyword do in generics?
        Ans: 'default' returns the default value for the type. For classes it returns null, for numbers it returns 0.

        Q15: What is covariance? Explain the 'out' keyword.
        Ans: Covariance allows you to use a more derived type (child) than specified. It uses the 'out' keyword and is only for return types (outputs).

        Q16: What is contravariance? Explain the 'in' keyword.
        Ans: Contravariance allows you to use a more generic type (parent) than specified. It uses the 'in' keyword and is only for method parameters (inputs).

        Q17: Difference between covariance and contravariance?
        Ans: Covariance is for OUTPUTS, Contravariance is for INPUTS.

        Q18: How do static members work in generic types?
        Ans: Static members are shared per closed type, not globally. (e.g. MyClass<int>.Count and MyClass<string>.Count are separate).

        Q19: How can you inherit from a generic class?
        Ans: You can inherit by keeping it generic (class MyList<T> : List<T>) or by closing the type (class StringList : List<string>).
        */
        #endregion

        #region Generic Classes & Interfaces
        public class Container<T>
        {
            private T item;
            public void Add(T newItem) { item = newItem; }
            public T Get() { return item; }
        }

        public class Pair<TKey, TValue>
        {
            public TKey Key { get; set; }
            public TValue Value { get; set; }
        }

        public interface IRepository<T>
        {
            void Add(T item);
            T GetById(int id);
        }

        public class SafeList<T>
        {
            private List<T> list = new List<T>();

            public void Add(T item) { list.Add(item); }

            public T Get(int index)
            {
                if (index < 0 || index > list.Count)
                {
                    return default;
                }
                return list[index];
            }
        }
        #endregion

        #region Generic Methods
        public static class GenericMethods
        {
            public static void Swap<T>(ref T first, ref T second)
            {
                T temp = first;
                first = second;
                second = temp;
            }

            public static T FindMax<T>(T[] array) where T : IComparable<T>
            {
                if (array == null || array.Length == 0) return default;

                T max = default;

                foreach (T item in array)
                {
                    if (item.CompareTo(max) > 0)
                    {
                        max = item;
                    }
                }
                return max;
            }
        }
        #endregion

        #region Constraints Examples
        public class MathCalc<T> where T : struct { }
        public class ObjectManager<T> where T : class { }
        public class Factory<T> where T : new() { public T Create() { return new T(); } }
        public class Logger<T> where T : IDisposable { }
        public class Animal { }
        public class Zoo<T> where T : Animal { }
        public class DataProcessor<T> where T : class, IDisposable, new() { }
        #endregion

        #region Cache Class (Q20)
        public class CacheItem<TValue>
        {
            public TValue Data { get; set; }
            public DateTime ExpiryDate { get; set; }
        }

        public class Cache<TKey, TValue>
        {
            private Dictionary<TKey, CacheItem<TValue>> store = new Dictionary<TKey, CacheItem<TValue>>();

            public void Add(TKey key, TValue value, TimeSpan lifespan)
            {
                CacheItem<TValue> item = new CacheItem<TValue>();
                item.Data = value;
                item.ExpiryDate = DateTime.Now.Add(lifespan);
                store[key] = item;
            }

            public TValue Get(TKey key)
            {
                if (store.ContainsKey(key))
                {
                    if (DateTime.Now < store[key].ExpiryDate)
                    {
                        return store[key].Data;
                    }
                    else
                    {
                        store.Remove(key);
                    }
                }
                return default;
            }

            public bool Contains(TKey key)
            {
                return store.ContainsKey(key);
            }

            public void Remove(TKey key)
            {
                if (store.ContainsKey(key))
                {
                    store.Remove(key);
                }
            }
        }
        #endregion
    }

    // =================================================================
    // ADV 02: DELEGATES (ShopMaster)
    // =================================================================
    namespace Adv02_Delegates
    {
        #region Product Model
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public double Price { get; set; }
            public int Stock { get; set; }
        }
        #endregion

        #region Delegate Methods
        public static class StoreMethods
        {
            // Task 01
            // I used Func<Product, bool> here because the search condition needs to evaluate a Product and return a true/false result.
            public static List<Product> SearchProducts(List<Product> list, Func<Product, bool> condition)
            {
                List<Product> result = new List<Product>();
                foreach (Product p in list)
                {
                    if (condition(p))
                    {
                        result.Add(p);
                    }
                }
                return result;
            }

            // Task 03.1
            // I used Action<Product> because we just want to print/execute code on the product, we don't need to return any value back.
            public static void PrintReport(List<Product> list, Action<Product> action)
            {
                foreach (Product p in list)
                {
                    action(p);
                }
            }

            // Task 03.2
            // I used Func<Product, string> because we need to take a Product as an input, transform it, and return a completely new string.
            public static List<string> TransformProducts(List<Product> list, Func<Product, string> transformer)
            {
                List<string> resultList = new List<string>();
                foreach (Product p in list)
                {
                    resultList.Add(transformer(p));
                }
                return resultList;
            }

            // Task 03.3
            // I used Predicate<Product> because its whole purpose is to check a condition and return a boolean, which is perfect for filtering lists.
            public static List<Product> FilterProducts(List<Product> list, Predicate<Product> condition)
            {
                List<Product> filteredList = new List<Product>();
                foreach (Product p in list)
                {
                    if (condition(p))
                    {
                        filteredList.Add(p);
                    }
                }
                return filteredList;
            }
        }
        #endregion
    }
}