List<string> fruits = new List<string> { "Apple", "Banana", "Orange" };

fruits.Add("Grapes");
fruits.Remove("Banana");

foreach (string fruit in fruits)
{
    Console.WriteLine(fruit);
}

Dictionary<int, string> fruitDict = new Dictionary<int, string>
{
    { 1, "Apple" },
    { 2, "Banana" },
    { 3, "Orange" }
};

fruitDict.Add(4, "Grapes");

foreach (var item in fruitDict)
{
    Console.WriteLine($"ID: {item.Key}, Fruit: {item.Value}");
}