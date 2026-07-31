Console.Write("First Input: ");
var First = Convert.ToDouble(Console.ReadLine());
Console.Write("Second Input: ");
var Second = Convert.ToDouble(Console.ReadLine());
var Multiple = First * Second;
Console.Write("Multiplied Value: " + Multiple);
File.WriteAllText("calc.txt" , First + " * " + Second + " = " + Multiple);