using Microsoft.VisualBasic;
using System.Collections;
using System.Drawing;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using System.Timers;
using System.Xml;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lec3_AdvC__Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {
       


            #region Exercise 1

            //List<int> numbers = [85, 92, 78, 95, 88, 70, 100, 65]; // Collection expression in list 
            //Helper.PrintList("Numbers", numbers);
            //Console.WriteLine($"Count: {numbers.Count} ---- Fisrt: {numbers[0]} ---- Last: {numbers[numbers.Count - 1] }  " );


            //Helper.Seperaator();


            //numbers.Sort(); // because int implements IComparable and it knows how to sort [default] ascending 
            //Helper.PrintList("Sorted Numbers List", numbers);


            //int result = numbers.Find(n => n > 90); // Return First occurance that matches the condition
            //Console.WriteLine($"Result -----> {result}");


            //Helper.Seperaator();


            //List<int> resultList =  numbers.FindAll( n => n < 75 );
            //Helper.PrintList(" All elements below 75 ", resultList);

            //Helper.Seperaator();


            //int resultList02 =  numbers.RemoveAll( n => n < 75 );
            //Console.WriteLine($"Removed [ {resultList02} ] Elements");
            //Helper.PrintList(" Numbers List After Removal", numbers);


            ////bool resultAny= numbers.Any(n => n == 100);
            ////Console.WriteLine($"Does numbers has elemnt equals to [100] ? {resultAny}");

            //bool resultExist = numbers.Exists(n => n == 100);
            //Console.WriteLine($"Does numbers has elemnt equals to [100] ? {resultExist}");


            //Helper.Seperaator();


            //List<string> numbersStrings = Helper.TransformToString(numbers);
            //Helper.PrintList(" Numbers After Transformation", numbersStrings);




            #endregion

            #region Exercise 2

            //SortedDictionary<int, string> leaderboard = new()
            //{
            //    {500,"Ahmed"},
            //    {200,"Sara"},
            //    {800,"Ali"},
            //    {350,"Mona"},
            //};



            //Helper.PrintDicitonary("Sorted Dict", leaderboard);

            //Helper.Seperaator();

            //// HardCoded way
            ////Console.WriteLine($"Value of the Key [ {scores[200]} ]  "); // HardCoded



            ////// Dynamic way 
            //foreach (var score in leaderboard) // KeyValuePairs<TKey,TValue> hya hya
            //{
            //    Console.WriteLine($"First Key: [ {score.Key} ] ---- Value of the Key [ {score.Value} ]  ");
            //    break;
            //}


            //bool result = leaderboard.ContainsKey(500);
            //Console.WriteLine($"\nDoes leaderboard Contain 500? {result}"); // true it contains this key


            //Helper.Seperaator();
            //bool resultValue = leaderboard.TryGetValue(999, out string? value); // Assign the default to (value) if key doesnt exist
            //Console.WriteLine($"\nValue of this Key? {value}");
            //Console.WriteLine($"\nResult: {resultValue}");


            //bool isRemoved = leaderboard.Remove(200);
            //Console.WriteLine($"\nDoes key: 200 removed? {isRemoved}");
            //Helper.PrintDicitonary("Updated Dict", leaderboard);

            #endregion

            #region Exercise 3



            // Init with indexer
            //Dictionary<int, string> contacts = new();
            ////{
            //        // First way
            ////    [10] = "Mahmoud",
            ////    [11] = "Mohamed",
            ////    [12] = "Omar",
            ////    [15] = "Ammar"
            ////};


            //// Second way (Adding)
            //contacts[10] = "Mahmoud"; // Add
            //contacts[11] = "Mohamed";
            //contacts[12] = "Omar";
            //contacts[15] = "Ammar";

            //contacts[11] = "Asmar"; // Update


            //try // if exception occurs it throws this exception and continue executing the program
            //{ 
            //    contacts.Add(10,"ali"); // Exception go to catch block immediately
            //    contacts.Add(12,"lol");
            //    contacts.Add(13,"pollyy"); // Not Added

            //}
            //catch (Exception message)
            //{
            //    Console.WriteLine($"Error Cannot add Duplicate [KEYS] ");
            //}


            //bool isAdded = contacts.TryAdd(011, "Metwally");
            //Console.WriteLine($"Contact [11] IsAdded? {isAdded}"); // False key is already exist


            //bool isAdded02 = contacts.TryAdd(19, "Metwally");
            //Console.WriteLine($"Contact [19] IsAdded? {isAdded02}"); // True this Key is Free


            //bool isExist = contacts.ContainsKey(89);
            //Console.WriteLine($"Key [89] Exist?? {isExist}");


            //string? result = contacts.GetValueOrDefault(29);
            //Console.WriteLine($"29: { result ?? "Not Found" } ");

            //Helper.Seperaator();


            //Console.Write($"Keys: ");
            //foreach(var key in contacts )
            //    Console.Write($"{key.Key},");

            //Helper.Seperaator();


            //Console.Write($"Values: ");
            //foreach(var value in contacts )
            //      Console.Write($"{value.Value} ,"); 



            #endregion

            #region Exercise 4




            //HashSet<string> emailAddress = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //// if email is duplicated when adding hashset ignore it and doesnt added
            ////emailAddress.Add("ahmed@test.com");
            ////emailAddress.Add("AHMED@test.com");
            ////emailAddress.Add("sara@test.com");
            ////emailAddress.Add("Sara@Test.Com");

            //Console.WriteLine($"Count ---> {emailAddress.Count}"); // 2 :: Because we ignore the Senstive cases so hashset see it as a duplicate


            //HashSet<int> setA = [ 1, 2, 3, 4, 5 ];
            //HashSet<int> setB = [4, 5, 6, 7, 8 ];

            ////setA.UnionWith(setB); // btgma3 el 2 sets w btshel el duplicates
            ////Helper.PrintHashSet("UnionWith", setA); 1,2,3,4,5,6,7,8

            ////setA.IntersectWith(setB);
            ////Helper.PrintHashSet("IntersectWith", setA); // 4,5


            ////setA.ExceptWith(setB);
            ////Helper.PrintHashSet("ExceptWith", setA); // 1,2,3

            ////HashSet<int> setC = [1, 2];
            ////bool result = setC.IsSubsetOf(setA);
            ////Console.WriteLine($"Is [1,2] subset of setA ---> {result}"); // True
            #endregion

            #region Exercise 5

            //Queue<string> items = new(); // FIFO (first in first out)

            //items.Enqueue("Report.pdf");
            //items.Enqueue("Invoice.pdf");
            //items.Enqueue("Letter.docx");
            //items.Enqueue("Resume.pdf");
            //items.Enqueue("Photo.jpg");

            ////Console.WriteLine($"Count ---> {items.Count}");
            ////Helper.PrintQueue("Queue Collection", items);
            ////Console.WriteLine($"Peek ---> {items.Peek()}" ); // Report 


            //Helper.Seperaator();
            //while(items.Count > 0)
            //{
            //    Console.WriteLine($"Prinitng: {items.Peek()}");
            //    items.Dequeue();
            //}

            //bool value = items.TryDequeue(out string? result);
            //Console.WriteLine($"Dequeued? {value} With result: {result?? " NULL " }"); // False , null Because TryDequeue cannot remove element from empty Queue


            #endregion

            #region Exercise 6


            //Stack<string> items = new(); // LIFO (Last in first out)

            //items.Push("Google.com");
            //items.Push("gitHub.com");
            //items.Push("stackoverflow.com");
            //items.Push("youtube.com");
            //items.Push("claude.ai");

            //Console.WriteLine($"Peek ---> {items.Peek()}"); // Claude.ai 
            //Helper.Seperaator();

            //for (int i = 0; i < 3 ; i++)
            //{
            //    Console.WriteLine($"prinitng: {items.Peek()}");
            //    items.Pop();
            //}
            //Helper.Seperaator();
            //Console.WriteLine($"Page: {items.Peek()}"); // Github.com


            //items.Clear(); // Clears all elements in the stack
            //bool value = items.TryPop(out string? result);
            //Console.WriteLine($"Poped? {value} With result: {result ?? " Stack Is Empty "}"); // False , Stack Is Empty Because Pop cannot remove element from empty Stack



            #endregion




        }
    }
}
