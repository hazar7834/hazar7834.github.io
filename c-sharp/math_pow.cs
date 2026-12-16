string text = "";
double fx = 0;
double x = 0;
double y = 0;
Console.WriteLine("f(x) = x ^ y");
Console.Write("x:");
text = Console.ReadLine();
x = Convert.ToDouble(text);
Console.Write("y:");
text = Console.ReadLine();
y = Convert.ToDouble(text);
fx = Math.Pow(x, y);
Console.WriteLine("{0} ^ {1} = {2}", x, y, fx);
Console.WriteLine("Press enter to close.");
Console.ReadKey();
/*
Output:
f(x) = x ^ y
x:(Input example : 5)
y:(Input example : 2)
5 ^ 2 = 25
Press enter to close.
*/
