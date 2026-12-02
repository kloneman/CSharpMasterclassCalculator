
Console.WriteLine("Enter a number!");

int myNumber = 0;
int myNumber2 = 0;

string userInput = Console.ReadLine();
myNumber = int.Parse(userInput);

Console.WriteLine("Enter another number!");

userInput = Console.ReadLine();
myNumber2 = int.Parse(userInput);

int sum = myNumber + myNumber2;

Console.WriteLine($"The result of {myNumber} + {myNumber2} is: {sum}");
Console.ReadKey();
