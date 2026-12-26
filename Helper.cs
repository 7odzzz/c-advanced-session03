using System;
using System.Collections.Generic;
using System.Text;

namespace Lec3_AdvC__Solution
{
    internal class Helper
    {
        public static void PrintList<T>(string listName, List<T> values) // o(n)
        {
            if (values is null || string.IsNullOrWhiteSpace(listName) ) return;

            Console.WriteLine($"List Name --- {listName} ---  \n{string.Join("\n",values)}"); 
        }

        public static void PrintDicitonary<TKey,TValue> (string dictName ,SortedDictionary<TKey,TValue> valuePairs) // o(n)
        {
            if (valuePairs is null || string.IsNullOrWhiteSpace(dictName)) return;

            Console.WriteLine($"List Name --- {dictName} --- ");

            //Console.WriteLine($"{string.Join("\n", valuePairs)}"); // because KeyValuePairs (key+value) overrides the (ToString)

            foreach (KeyValuePair<TKey, TValue> keys in valuePairs) // or using (Var)
                Console.WriteLine($"Key: [ {keys.Key} ]  --- Value: [ {keys.Value} ]"); // Customized format
        }

        public static void  PrintHashSet<T>(string hashName , HashSet<T> values)
        {
            if (values is null || hashName is null) return;

            Console.WriteLine($"Set: {hashName} -- {string.Join("," , values) } ");



        }
        
        
        public static void  PrintQueue<T>(string queueName , Queue<T> values)
        {
            if (values is null || queueName is null) return;

            Console.WriteLine($" Name: {queueName} -- {string.Join("," , values) } ");



        }

        public static List<string> TransformToString<T>(List<T> ts)
        {
            if (ts is null) return null!;

            List<string> values = new();
            //string result;

            foreach (T item in ts)
                values.Add(item?.ToString() ?? string.Empty);
            
            ///for (int i = 0; i <= ts.Count-1; i++)
            ///{
            ///    result = ts[i]?.ToString() ?? string.Empty; // law ts[i] b null? no propagation and assign string as empty
            ///    values.Add(result);
             
           
            return values;
        }

        public static void Seperaator() => Console.WriteLine("\n====================================================\n");
    }
}
