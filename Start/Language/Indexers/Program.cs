// LinkedIn Learning Course exercise file for Advanced C# Programming by Joe Marini
// Example file for using class indexers

// Create a new sample data set
StockRecord stock1 = new StockRecord();

// Access a couple of the properties
// Console.WriteLine($"Average: {stock1.Average:C}");
// Console.WriteLine($"High: {stock1.High:C}");
// Console.WriteLine($"Low: {stock1.Low:C}");

// Use the indexer method
// Console.WriteLine($"Days: {stock1.Length}");


// Index using a different value
// for (int i = 0; i < stock1.Length; i++)
// {
//   decimal val = stock1[i];
//   Console.WriteLine($"Val: {val:C}");
// }

Console.WriteLine($"Val: {stock1["mon"]:C}");
Console.WriteLine($"Val: {stock1["tus"]:C}");
Console.WriteLine($"Val: {stock1["blarg"]:C}");
