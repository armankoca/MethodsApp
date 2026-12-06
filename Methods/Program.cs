using Methods;

string name = ConsoleMessages.GetUsersName();
ConsoleMessages.SayHi(name);

Console.WriteLine($"The result of adding 5 and 10 is: {MathShortcuts.Add(5, 10)}");

double[] numbers = { 1, 2, 3, 4, 5 };
MathShortcuts.AddAll(numbers);

ConsoleMessages.SayBye(name);

(string firstName, string lastName) fullName = ConsoleMessages.GetFullName();
Console.WriteLine($"Your full name is {fullName.firstName} {fullName.lastName}");

