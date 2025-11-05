DateTime birthdate = new DateTime(2004, 4, 25);
DateTime currentDate = DateTime.Now;

TimeSpan ageSpan = currentDate - birthdate;
int age = (int)(ageSpan.Days / 365.25);

Console.WriteLine($"Birthdate: {birthdate.ToShortDateString()}");
Console.WriteLine($"Current date: {currentDate.ToShortDateString()}");
Console.WriteLine($"Age: {age} years");

DateTime newDate = birthdate.AddDays(10);
Console.WriteLine($"Birthdate + 10 days: {newDate.ToShortDateString()}");