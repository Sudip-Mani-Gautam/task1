byte byteVar = 255;
short shortVar = 32000;
int intVar = 2147483647;
long longVar = 9223372036854775807;
float floatVar = 3.14f;
double doubleVar = 3.14159265359;
decimal decimalVar = 3.141592653589793238m;
char charVar = 'A';
bool boolVar = true;

string intToString = 42.ToString();
double stringToDouble = double.Parse("3.14");

Console.WriteLine($"byte: {byteVar}");
Console.WriteLine($"short: {shortVar}");
Console.WriteLine($"int: {intVar}");
Console.WriteLine($"long: {longVar}");
Console.WriteLine($"float: {floatVar}");
Console.WriteLine($"double: {doubleVar}");
Console.WriteLine($"decimal: {decimalVar}");
Console.WriteLine($"char: {charVar}");
Console.WriteLine($"bool: {boolVar}");
Console.WriteLine($"int to string: {intToString}");
Console.WriteLine($"string to double: {stringToDouble}");