
Console.WriteLine("Enter a number!");

double myNumber = 0;
double myNumber2 = 0;

string userInput = Console.ReadLine();
myNumber = double.Parse(userInput);

Console.WriteLine("Enter another number!");

userInput = Console.ReadLine();
myNumber2 = double.Parse(userInput);

double sum = myNumber + myNumber2;

Console.WriteLine($"The result of {myNumber} + {myNumber2} is: {sum}");
Console.ReadKey();
