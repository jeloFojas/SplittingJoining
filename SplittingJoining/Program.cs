using System;
using System.Linq; // Required for LINQ extension methods like Skip()

public class SplittingJoining
{
	public static void Main(string[] args)
	{
		// --- Splitting a string ---
		string sourceString = "The quick brown fox jumps over the lazy dog";
		
		// Split the string into an array of substrings using a space ' ' as the delimiter
		char delimiter = ' ';
		string[] wordsArray = sourceString.Split(delimiter);

		Console.WriteLine("Original String: \"" + sourceString + "\"");
		Console.WriteLine("\nArray after Split:");
		foreach (string word in wordsArray)
		{
			Console.WriteLine($"- {word}");
		}

		// --- Joining an array of strings ---

		// Join the array elements back into a single string using a different separator, e.g., a hyphen "-"
		string separator = "-";
		string joinedString = String.Join(separator, wordsArray);

		Console.WriteLine("\nString after Join with hyphen:");
		Console.WriteLine(joinedString);

		// --- Selective Join (e.g., joining all but the first element) ---
		// This often requires LINQ to select specific parts of the array
		string restOfString = String.Join(" ", wordsArray.Skip(1));
		Console.WriteLine("\nString after joining all but the first word:");
		Console.WriteLine(restOfString);
	}
}
