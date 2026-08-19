//// READLINE() Practice ////

//Console.Write("Enter your name ");
//string name = Console.ReadLine();
//Console.WriteLine("Hello " + name);


//// READLINE() Practice ////

//Console.Write("Enter Your Name: ");
//string name = Console.ReadLine();
//Console.WriteLine("Hello " + name);


//// READLINE() Practice ////

//Console.Write("Enter Your Name ");
//string name = Console.ReadLine();
//Console.Write("Enter Your City ");
//string city = Console.ReadLine();
//Console.Write("Enter Your Age ");
//int age = int.Parse(Console.ReadLine());
//Console.WriteLine($"Welcome to {city} Mr {name}, Age is: {age}");

//Console.Write("Enter any character ");
//string x = Console.ReadLine();
//Console.WriteLine(x);

//Console.WriteLine("press any key...");
//Console.ReadKey();
//Console.WriteLine(" you pressed a key!!");


//// Currency Converter App Practice ////

//Console.WriteLine("Currency Converter App");
//Console.Write("Enter USD amount: ");
//int usd = int.Parse(Console.ReadLine());
//int rate = 280;
//int pkr = 280 * usd;
//Console.WriteLine($"PKR {pkr}");


//// Unit Converter App Practice ////

//Console.WriteLine("Meter to Ft unit CONVERTER");
//Console.Write("Enter Meter Value: ");
//int MeterValue = int.Parse(Console.ReadLine());
//double footValue = 3.2808;
//double ConvertedValue = MeterValue * footValue;
//Console.WriteLine($"In ft the value will be: {ConvertedValue:F4}");


//// Unit Converter App Practice ////

//Console.WriteLine("Hours to Minutes Converter");
//Console.Write("Enter Hours: ");
//double hours = double.Parse(Console.ReadLine());
//double minutes = 60;
//double HoursToMinutes = hours * minutes;
//Console.WriteLine($"There are {HoursToMinutes} In {hours} Hours");


//// Unit Converter App Practice ////

//Console.WriteLine("Percentage Finder");

//Console.Write("Enter Total Marks: ");
//double TotalMarks = double.Parse(Console.ReadLine());
//Console.Write("Enter Obtained Marks: ");
//double ObtMarks = double.Parse(Console.ReadLine());
//double Percentage = (ObtMarks * 100) / TotalMarks;
//Console.WriteLine($"{Percentage:F2}%");



//using System.Diagnostics;

//Console.WriteLine("Multi Currency Converter");
//Console.WriteLine("1. USD to PKR");
//Console.WriteLine("2. EUR to PKR");
//Console.WriteLine("3. GBP to PKR");
//Console.WriteLine("4. EUD to PKR");

//int key = int.Parse(Console.ReadLine());

//if(key == 1)
//{
//    Console.Write("Enter USD Amount: ");
//    double USD = double.Parse(Console.ReadLine());
//    double UsdToPkr = USD * 280;
//    Console.WriteLine($"{USD} USD to PKR is {UsdToPkr}");
//}
//else if (key == 2)
//{
//    Console.Write("Enter EUR Amount: ");
//    double EUR = double.Parse(Console.ReadLine());
//    double EurToPkr = EUR * 321.27;
//    Console.WriteLine($"{EUR} EUR to PKR is {EurToPkr}");
//}else if (key == 3)
//{
//    Console.Write("Enter GBP Amount: ");
//    double GBP = double.Parse(Console.ReadLine());
//    double GbpToPkr = GBP * 375.75;
//    Console.WriteLine($"{GBP} GBP to PKR is {GbpToPkr}");
//}else if (key == 4)
//{
//    Console.Write("Enter EUD Amount: ");
//    double EUD = double.Parse(Console.ReadLine());
//    double EudToPkr = EUD * 75.59;
//    Console.WriteLine($"{EUD} EUD to PKR is {EudToPkr}");
//}
//else
//{
//    Console.WriteLine("Please Enter a Valid Number!!");
//}
