//int[] numbers = [1, 2, 3, 4, 5];
//var query=from number in numbers
//		  where number>2
//		  select number;

//foreach (var number in query)
//{
//	Console.WriteLine(number);
//}

//string[] names = ["Mehmet", "Mesut", "Mert", "Ali", "Veli"];

//var query=from name in names
//		  where name.StartsWith("Me")
//		  select name;
//foreach (var name in query)
//{
//	Console.WriteLine(name);
//}

//lambda expression

int[] numbers = [1, 2, 3, 4, 5];
var query = numbers.Where(x => x > 2).Select(y => y * y);
foreach (var item in query)
{
	Console.WriteLine(item);
}