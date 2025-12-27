using System;
using Domain;

namespace Infrastructure;

public class Book :AbstarctBook, Readable,Borrowable
{
  
	public void Read()
	{
     System.Console.WriteLine($"Book - {Title} by {Author} is reading");
	}

	public void Borrow()
	{
     System.Console.WriteLine($"Book - {Title} by {Author} was keeped by time to readding");
	}

	public void ReturnBook()
	{
		System.Console.WriteLine($"Book - {Title} by {Author} was gived to library again.");
	}
}
