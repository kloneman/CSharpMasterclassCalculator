
//Prints out whatever is in the parentheses to the console
Console.WriteLine("Hello, World!");

//Keeps the console window open until the user presses enter
//Variable with the name "userInput" and the data type "string"
string userInput = Console.ReadLine();
Console.WriteLine("You entered: " + userInput);

string petName;

petName = "Fluffy";
Console.WriteLine($"Pet name is {petName}");

petName = "Spot";
Console.WriteLine($"New Pet name is {petName}");

Console.WriteLine("Press any key to exit...");

Console.ReadKey();