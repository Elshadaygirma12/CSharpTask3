// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(palindromeCheck("radar"));
        
    }

    static string palindromeCheck(string word)
    {
        string cleanWord = "";
        foreach (char c in word)
        {
            if (char.IsLetter(c))
            {
                cleanWord += char.ToLower(c);
            }
        }

        int left = 0;
        int right = cleanWord.Length - 1;

        while (left < right)
        {
            if (cleanWord[left] != cleanWord[right])
            {
                return "Not a palindrome";
            }
            left++;
            right--;
        }

        return "Is a palindrome";
    }
}

