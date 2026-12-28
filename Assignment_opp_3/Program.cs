using System;
using System.Collections.Generic;

// =====================================================
// Exercise 1 - Student Grade Manager
// =====================================================

public class Exercise1
{
    public static void Run()
    {
        // 1. Create a Collection

        List<int> grades = new List<int>
        {
            85, 92, 78, 95, 88, 70, 100, 65
        };

        // 2. Print Collection, Count, First and Last

        Console.WriteLine("Grades:");

        foreach (int grade in grades)
        {
            Console.Write(grade + " ");
        }

        Console.WriteLine();

        Console.WriteLine($"Count: {grades.Count}");
        Console.WriteLine($"First Grade: {grades[0]}");
        Console.WriteLine($"Last Grade: {grades[grades.Count - 1]}");


        // 3. Sort Grades Ascending

        grades.Sort();

        Console.WriteLine("\nSorted Grades:");

        foreach (int grade in grades)
        {
            Console.Write(grade + " ");
        }

        Console.WriteLine();


        // 4. Get First Grade Above 90

        int firstAbove90 = grades.Find(g => g > 90);

        Console.WriteLine($"\nFirst Grade Above 90: {firstAbove90}");


        // 5. Get All Grades Below 75

        List<int> failingGrades = grades.FindAll(g => g < 75);

        Console.WriteLine("\nFailing Grades:");

        foreach (int grade in failingGrades)
        {
            Console.Write(grade + " ");
        }

        Console.WriteLine();


        // 6. Remove All Failing Grades

        grades.RemoveAll(g => g < 75);

        Console.WriteLine("\nGrades After Removing Failing Grades:");

        foreach (int grade in grades)
        {
            Console.Write(grade + " ");
        }

        Console.WriteLine();


        // 7. Check if Any Grade Equals 100

        bool has100 = grades.Contains(100);

        Console.WriteLine($"\nAny Grade Equals 100: {has100}");


        // 8. Create List<string>

        List<string> gradeStrings = new List<string>();

        foreach (int grade in grades)
        {
            gradeStrings.Add($"Grade: {grade}");
        }

        Console.WriteLine("\nGrade Strings:");

        foreach (string item in gradeStrings)
        {
            Console.WriteLine(item);
        }
    }
}


// =====================================================
// Exercise 2 - Leaderboard
// =====================================================

public class Exercise2
{
    public static void Run()
    {
        // 1. Create SortedList

        SortedList<int, string> leaderboard = new SortedList<int, string>();

        leaderboard.Add(500, "Ahmed");
        leaderboard.Add(200, "Sara");
        leaderboard.Add(800, "Ali");
        leaderboard.Add(350, "Mona");


        // 2. Print All Entries

        Console.WriteLine("Leaderboard:");

        foreach (var player in leaderboard)
        {
            Console.WriteLine($"{player.Key} = {player.Value}");
        }


        // 3. Access First Key and First Value

        Console.WriteLine($"\nFirst Key: {leaderboard.Keys[0]}");
        Console.WriteLine($"First Value: {leaderboard.Values[0]}");


        // 4. Check if Score 500 Exists

        bool exists = leaderboard.ContainsKey(500);

        Console.WriteLine($"\nScore 500 Exists: {exists}");


        // 5. Safely Get Player with Score 999

        if (leaderboard.TryGetValue(999, out string playerName))
        {
            Console.WriteLine($"Player: {playerName}");
        }
        else
        {
            Console.WriteLine("Player with score 999 not found.");
        }


        // 6. Remove Player with Score 200

        leaderboard.Remove(200);

        Console.WriteLine("\nUpdated Leaderboard:");

        foreach (var player in leaderboard)
        {
            Console.WriteLine($"{player.Key} = {player.Value}");
        }
    }
}


// =====================================================
// Exercise 3 - Phone Book
// =====================================================

public class Exercise3
{
    public static void Run()
    {
        // 1. Create Collection with 4 Contacts

        Dictionary<string, string> phoneBook = new Dictionary<string, string>();

        phoneBook.Add("Ahmed", "01011111111");
        phoneBook.Add("Sara", "01022222222");
        phoneBook.Add("Mona", "01033333333");
        phoneBook.Add("Ali", "01044444444");


        // 2. Add New Contact Using [] Syntax

        phoneBook["Omar"] = "01055555555";

        Console.WriteLine("Contact Omar Added.");


        // 3. Add Duplicate Using Add() and Catch Exception

        try
        {
            phoneBook.Add("Ahmed", "01099999999");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\nAdd Error: {ex.Message}");
        }


        // 4. Try Adding Duplicate Using TryAdd()

        bool added = phoneBook.TryAdd("Ahmed", "01099999999");

        Console.WriteLine($"\nTryAdd Succeeded: {added}");


        // 5. Search for Contact That Doesn't Exist

        bool found = phoneBook.ContainsKey("Khaled");

        Console.WriteLine($"\nKhaled Exists: {found}");


        // 6. Get Contact with Fallback

        string phone = phoneBook.GetValueOrDefault("Khaled", "Not Found");

        Console.WriteLine($"Khaled Phone: {phone}");


        // 7. Print All Keys on One Line

        Console.WriteLine("\nAll Names:");

        Console.WriteLine(string.Join(", ", phoneBook.Keys));


        // Print All Values on Another Line

        Console.WriteLine("\nAll Phone Numbers:");

        Console.WriteLine(string.Join(", ", phoneBook.Values));
    }
}


// =====================================================
// Exercise 4 - Unique Email Validator
// =====================================================

public class Exercise4
{
    public static void Run()
    {
        // 1. Create HashSet with Case-Insensitive Comparer

        HashSet<string> emails = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);


        // 2. Add Emails

        emails.Add("ahmed@test.com");
        emails.Add("AHMED@test.com");
        emails.Add("sara@test.com");
        emails.Add("Sara@Test.Com");


        // 3. Print Count

        Console.WriteLine($"Unique Emails Count: {emails.Count}");

        Console.WriteLine("Stored Emails:");

        foreach (string email in emails)
        {
            Console.WriteLine(email);
        }


        // 4. Create Set A and Set B

        HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };

        HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };


        // 5. UnionWith

        HashSet<int> unionSet = new HashSet<int>(setA);

        unionSet.UnionWith(setB);

        Console.WriteLine("\nUnion:");

        foreach (int n in unionSet)
        {
            Console.Write(n + " ");
        }

        Console.WriteLine();


        // IntersectWith

        HashSet<int> intersectSet = new HashSet<int>(setA);

        intersectSet.IntersectWith(setB);

        Console.WriteLine("\nIntersection:");

        foreach (int n in intersectSet)
        {
            Console.Write(n + " ");
        }

        Console.WriteLine();


        // ExceptWith

        HashSet<int> exceptSet = new HashSet<int>(setA);

        exceptSet.ExceptWith(setB);

        Console.WriteLine("\nExcept:");

        foreach (int n in exceptSet)
        {
            Console.Write(n + " ");
        }

        Console.WriteLine();


        // 6. IsSubsetOf

        HashSet<int> smallSet = new HashSet<int> { 1, 2 };

        bool isSubset = smallSet.IsSubsetOf(setA);

        Console.WriteLine($"\nIs {1,2} a Subset of Set A? {isSubset}");
    }
}


// =====================================================
// Exercise 5 - Print Queue Simulator
// =====================================================

public class Exercise5
{
    public static void Run()
    {
        // Create Queue and Enqueue 5 Documents

        Queue<string> documents = new Queue<string>();

        documents.Enqueue("Report.pdf");
        documents.Enqueue("Invoice.pdf");
        documents.Enqueue("Letter.docx");
        documents.Enqueue("Resume.pdf");
        documents.Enqueue("Photo.jpg");


        // 1. Print Queue Contents and Count

        Console.WriteLine("Print Queue:");

        foreach (string document in documents)
        {
            Console.WriteLine(document);
        }

        Console.WriteLine($"Count: {documents.Count}");


        // 2. Peek - See Next Document Without Removing

        Console.WriteLine($"\nNext Document: {documents.Peek()}");

        Console.WriteLine($"Count After Peek: {documents.Count}");


        // 3. Process Queue Using Dequeue

        Console.WriteLine("\nPrinting Documents:");

        while (documents.Count > 0)
        {
            string document = documents.Dequeue();

            Console.WriteLine($"Printing: {document}");
        }


        // 4. TryDequeue on Empty Queue

        bool success = documents.TryDequeue(out string nextDocument);

        Console.WriteLine($"\nTryDequeue Success: {success}");

        Console.WriteLine($"Document: {nextDocument ?? "No Documents"}");
    }
}


// =====================================================
// Exercise 6 - Browser History (Undo)
// =====================================================

public class Exercise6
{
    public static void Run()
    {
        // 1. Create Stack and Push 5 URLs

        Stack<string> history = new Stack<string>();

        history.Push("google.com");
        history.Push("github.com");
        history.Push("stackoverflow.com");
        history.Push("youtube.com");
        history.Push("claude.ai");


        // 2. Peek - Current Page

        Console.WriteLine($"Current Page: {history.Peek()}");


        // 3. Press Back 3 Times Using Pop

        Console.WriteLine("\nGoing Back:");

        for (int i = 0; i < 3; i++)
        {
            string page = history.Pop();

            Console.WriteLine($"Leaving: {page}");
        }


        // 4. Print Current Page After Going Back

        Console.WriteLine($"\nCurrent Page After Back: {history.Peek()}");


        // 5. TryPop on Empty Stack

        Stack<string> emptyStack = new Stack<string>();

        bool success = emptyStack.TryPop(out string pageResult);

        Console.WriteLine($"\nTryPop Success: {success}");

        Console.WriteLine($"Page: {pageResult ?? "No Page"}");
    }
}


// =====================================================
// Main Method
// =====================================================

class Program
{
    static void Main()
    {
        // Exercise 1

        Console.WriteLine("========== Exercise 1 ==========");

        Exercise1.Run();


        // Exercise 2

        Console.WriteLine("\n========== Exercise 2 ==========");

        Exercise2.Run();


        // Exercise 3

        Console.WriteLine("\n========== Exercise 3 ==========");

        Exercise3.Run();


        // Exercise 4

        Console.WriteLine("\n========== Exercise 4 ==========");

        Exercise4.Run();


        // Exercise 5

        Console.WriteLine("\n========== Exercise 5 ==========");

        Exercise5.Run();


        // Exercise 6

        Console.WriteLine("\n========== Exercise 6 ==========");

        Exercise6.Run();


        // Assignment Completed

        Console.WriteLine("\nAll Exercises Completed!");
    }
}