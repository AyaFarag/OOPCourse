
//See https://aka.ms/new-console-template for more information


// input / output

//Console.WriteLine("Welcome " + Console.ReadLine());

using JulyApp;
using JulyApp.OOP;
using System.Collections;
using System.Collections.Generic;

Console.WriteLine("Hello, World!.....................");

#region Content


// 
//  -  - , bool, 

// short ,int,long

//short age = 31;
//int number = 200;
//long count = 3000;

//Console.WriteLine("short");
//Console.WriteLine(sizeof(short));
//Console.WriteLine(short.MinValue);
//Console.WriteLine(short.MaxValue);
//Console.WriteLine("----------------------------");



//Console.WriteLine("int");
//Console.WriteLine(sizeof(int));
//Console.WriteLine(int.MinValue);
//Console.WriteLine(int.MaxValue);
//Console.WriteLine("----------------------------");



//Console.WriteLine("long");
//Console.WriteLine(sizeof(long));
//Console.WriteLine(long.MinValue);
//Console.WriteLine(long.MaxValue);
//Console.WriteLine("----------------------------");



// float,double, decimal

//float GPA = 3.5f;
//double price = 500.5d;
//decimal transaction = 2541.25345m;

//Console.WriteLine("float");
//Console.WriteLine(sizeof(float));
//Console.WriteLine(float.MinValue);
//Console.WriteLine(float.MaxValue);
//Console.WriteLine("----------------------------");


//Console.WriteLine("double");
//Console.WriteLine(sizeof(double));
//Console.WriteLine(double.MinValue);
//Console.WriteLine(double.MaxValue);
//Console.WriteLine("----------------------------");


//Console.WriteLine("decimal");
//Console.WriteLine(sizeof(decimal));
//Console.WriteLine(decimal.MinValue);
//Console.WriteLine(decimal.MaxValue);
//Console.WriteLine("----------------------------");


//bool isMale = true;

//char CT = 'A';
//string str = "This is csharp session for data types";

//Console.WriteLine(isMale);
//Console.WriteLine(CT);
//Console.WriteLine(str);


// struct , enum , var , dynamic  , object 
// array , list , dictionary , tuple , 



//var name = "Ahmed";

//name = "Amr";
//name = "Mina";
////name = 10; // type casting 

//Console.WriteLine(name);

//var num =10;
//num = 100;

//var s = 10;
//s = 20;


//dynamic keyward;

//keyward = "Mina";
//keyward = 10;
//keyward = true;
//keyward = false;
//keyward = 5;

//dynamic students = "";

//object obj;
//obj = "Ahmed";
//obj = 222;
//obj = 5.2d;
//obj = 100;

//Console.WriteLine(obj);

// Explicit casting
//decimal numxx = (decimal) obj;
//int numx = Convert.ToInt32(obj);
//var strx = int.Parse(""); //
//var sss = Convert.ToInt32(""); //

// Implicit casting 
//int x2 = num; // var

//int x3 =  (int) obj; // explicit casting

//int x4 = keyward; // implicit casting 
//string sss2 = keyward;



//short sh1 = 0;
//int sh2 = 0;
//long sh3 = 0;

//sh2 = sh1; // implicit casting
//sh2 = (int) sh3; // explicit casting

//float f1 = 0.0f;
//double d2 = 0.0d;
//decimal dc = 0.0m;

//d2 = f1; // implicit
//d2 = (double) dc; // explicit 



// explicit casting

// larg to small
// different data types

//decimal dc2 = 0.0m;
//int int1 = (int) dc2;

// int a - 10
// int b
//void Calculate(ref int a, out int b)
//{
//    a = a + 10; // ref: read & write
//    b = 100; // out: must assign
//}


//Console.WriteLine(numx);




// Operators : 
// Arithmetic Operators

// + - * / %

//int x = 10 + 10;
//x = 10 - 2;
//x = 10 * 2;
//x = 10 / 2; //5
//x = 10 % 2; //0
//Console.WriteLine(x);

// Assignment Operators

//int x1 = 100;
//x1 += 2;
//x1 += 5;
//x1 += 3;
//x1 -= 10;
//x1 *= 2;
//x1 /= 5;
//x1 %= 2;
//Console.WriteLine(x1);

//  Comparison Operators

//var result =  (x == x1);
//result = (x != x1);
//result = (x > x1);
//result = (x < x1);
//result = (x >= x1);
//result = (x <= x1);

//Console.WriteLine(result);
// Logical Operators
// &&  ||  !

//        true      true  = true
//        true      false = false
//        false     true  = false
//        false     false = false
//var r = (x == x1 && x >= x1);
//    r = (x == x1 & x >= x1);


//     true    true  = true
//     true    false = true
//     false   true  = true
//     false   false = false
//r = !(x > 10 || x == 10);
//r = (x > 10 | x == 10);

// increment ++ 
// decrement --

//int y = 0;
//Console.WriteLine(y++); // 10  // 11
//Console.WriteLine(y++); // 11 // 12
//Console.WriteLine(y++); // 12 // 13
//Console.WriteLine(y++); // 13 // 14

//Console.WriteLine(++y); // 11 
//Console.WriteLine(++y); // 12

//Console.WriteLine(y--); // 10  // 9
//Console.WriteLine(y--); // 9  // 8
//Console.WriteLine(y--); //8   // 7

//Console.WriteLine(--y); // 9
//Console.WriteLine(--y); // 8
//Console.WriteLine(--y); // 7


//Console.WriteLine(r);


// Conditions 
// if else - nested if - switch - terminal if


//var x = 10;
//x = 2;
//x = 14;
//x = 100;

//var re = x > 500 && x > 400 || x < 4;
//Console.WriteLine(re);

//if (x > 500 && x > 400 || x < 4)
//{
//    Console.WriteLine("x > 5 " + x);
//}
//else if (x == 200)
//{
//    Console.WriteLine("x == 200 " + x);
//}
//else if (x < 100)
//{
//    Console.WriteLine("x < 100 " + x);
//}
//else if (x == 100) 
//{
//    Console.WriteLine("x == 100");
//}
//else
//{
//    Console.WriteLine("x is " + x);
//}

//var total = "B+";

//var degree = "A";

//if (degree == "A+")
//{
//    Console.WriteLine("Great Job");
//}
//if (degree == "A") 
//{
//    Console.WriteLine("Good Job");
//}
//if (total == "B+")
//{
//    Console.WriteLine("Nice Job");
//}
//if(degree == "C")
//{
//    Console.WriteLine("You should do better");
//}



//var email = "amr@gmail.com";
//var password = "123456";



//if(email == "amr@gmail.com")
//{
//    if (password == "123456")
//    { 
//        Console.WriteLine("you have logged in successfully");
//    }
//    else 
//    {
//        Console.WriteLine("Invalid email or password");
//    }

//}
//else
//{
//    Console.WriteLine("Email is invalid");
//}

// wite a program to send schedule for each day in the week
// ..............................

// Switch case 
//var day = "Sunday";
//day = "Monday";

//switch (day)
//{
//    case "Sunday":
//        Console.WriteLine("Schedule for sunday");
//        break;
//    case "Monday":
//        Console.WriteLine("Schedule for Monday");
//        break;
//    case "Tuesday":
//        Console.WriteLine("Schedule for tuesday");
//        break;
//    case "Wednesday":
//        Console.WriteLine("Schedule for Wednesday");
//        break;
//    case "Thursday":
//        Console.WriteLine("Schedule for thursday");
//        break;
//    case "Friday":
//    case "Saturday":
//        Console.WriteLine("No schedule in weekends");
//        break;
//}

//x = 20;

//var result = (x == 20) ? x : 0;
//Console.WriteLine(result);



// db
// code
// end user

// loops: for - foreach - while - do while 

//int x = 0;

//x++;  // 0
//x++; //1
//x++; //2
// iteration 
// [0 - 1 - 2 - 3 - 4 - 5 - 6 - 7 - 8 - 9 - 10]

// intialize value  => start point   0
// end point (expression)            10
// change value                      y++
//Console.WriteLine("For until 10");
//              true
//for (int y=0; y <= 10; y++) // 0 1 2 3 4 5 6 7 8 9 10
//{
//Console.WriteLine("yyyyyyyyyyyyyy");
//Console.WriteLine(y);
//}

// start point = 0
// end point = n <= 6
// n++


//              0           1          2        3          4          5
// students = ["Ahmed" - "Ibrahim" - "Mina" - "Ahmed" - "Ibrahim" - "Mina"]
//for (// int n=0; // n <= student.lenght ; n++ )
//{

//}


//                        0    1    2    3     // position 3
//var chars = new char[] { 'a', 'b', 'c', 'd' }; // length < 4 

//Console.WriteLine(chars.Length);

//for (int c=0; c < chars.Length; c++)
//{
//    Console.WriteLine( c  );
//    Console.WriteLine(chars[c] );
//    Console.WriteLine("----------------------------" );
//}
//                                   0
//var students = new List<string>() { "Ahmed" , "Mina", "Amr", "Mohamed" };

//foreach (var name in students)
//{
//    Console.WriteLine(name);
//    Console.WriteLine("--------------------------------");
//}


// start point
// end point
// change variable

//int w = 0;
//var students = new List<string>() { "Ahmed", "Mina", "Amr", "Mohamed" };


//Console.WriteLine("Student count" + students.Count);


////     true

//while (w < students.Count)
//{
//    Console.WriteLine(w);
//    Console.WriteLine(students[w]);
//    w++;
//}


// start point
// end point (expression)
// change variable

//int d = 0;



//do
//{
//    Console.WriteLine(d);
//    d++;
//} while (d <= 10);



// got to , break , continue 
//x = 0;
//FirstLoop:


//if (x <= 10)
//{
//    Console.WriteLine(x++);
//    //Console.WriteLine("break");
//    goto FirstLoop;
//}


// iteration 
// break => if( x == 5 ) valid => break xxxxxxxxxxxxx no next iteration
// continue => if(x == 6 ) valid => skip this iteration => go to next iteration

//for (int y = 0; y < 10; y++)
//{
//    if (y % 2 == 0)   // even
//    {
//        continue; // skip this iteration
//    }
//    if (y * 2 == 6)
//    {
//        break;  // excute the iteration = complete = finish
//    }
//    Console.WriteLine("y = " + y);
//}

// data type = data structure 
// array = list = object
// problem statemts => 



// Data Structure

// Array Vs List


// Declare 
// intialize value
// Add - update - remove - retrive
// built in functions

// O(1)
// array same value same data type
//                                        0 1 2 3 4
//int[] numbers = new int[5];           //[ 0 0 100 0 400 ]
//numbers[2] = 2;
//numbers[3] = 3;
//numbers[0] = 0;
//numbers[4] = 4;
//numbers[1] = 1;
//numbers[4] = 0;

//int[] number2 = new int[10];
//number2[0] = numbers[0];
//number2[1] = numbers[1];
//number2[2] = numbers[2];
//number2[3] = numbers[3];
//number2[4] = numbers[4];
//number2[5] = 100;
//number2[6] = 200;
//number2[7] = 300;
//number2[8] = 400;
//number2[9] = 500;

//int[,] numers3 = new int[5, 5];


//numers3[0, 0] = 1;
//numers3[0, 1] = 2;
//numers3[0, 2] = 3;
//numers3[0, 3] = 4;
//numers3[0, 4] = 5;
//numers3[1, 0] = 6;
//numers3[1, 1] = 7;
//numers3[1, 2] = 8;
//numers3[1, 3] = 9;
//numers3[1, 4] = 10;



//Console.WriteLine();



//Console.WriteLine(numbers[0]);
//Console.WriteLine(numbers[1]);
//Console.WriteLine(numbers[2]);
//Console.WriteLine(numbers[3]);
//Console.WriteLine(numbers[4]);


//string[] names = new string[5];
//names[0] = "Mina";
//names[4] = "Aya";
//names[0] = "Amr";
//names[4] = " ";
//Console.WriteLine(names[0]);
//Console.WriteLine(names[1]);
//Console.WriteLine(names[2]);
//Console.WriteLine(names[3]);
//Console.WriteLine(names[4]);




// O(n)
//List<int> ages = new List<int>();

//ages.Add(1);
//ages.Add(2);
//ages.Add(3);
//ages.Add(4); // O(1) O(n) 
//ages.Add(5);
//ages.Add(6);
//ages.Add(3);
//ages.Add(8);
//ages.Add(9);
//ages.Add(10);

//ages.Remove(3);
//ages[0] = 100;
//foreach (var item in ages)
//{
//    Console.WriteLine(item);
//}





// start point // program

// main function //
// user 

// Steps : namespace -> class -> function

// User defined function
// definition [ name - params ]
// business logic 
// call 

// call create user function
// Two ways: 
// 1- create object from it's class
// 2- static function : from class name directly

// Two types of return function
// 1- void
// 2- return data type [ string - int - bool]


// main

//User v1 = new User();   // create object from class

//Product pr = new Product();

//User.Register("mina@gmail.com", "123456789");


//v1.create("Mina", 23);
//v1.create("Amr", 25);

//v1.insert("Aya", 31);
//v1.add("Mona", 25);

//var r1 = v1.fullname("Aya", "Farag");
//Console.WriteLine(r1);

//var ag = v1.calacAge(1994);
//Console.WriteLine(ag);

//int[] arrx = new int[6];
//int[] newArr = new int[5];

// newArr.Length
//for (int i = 0; i < newArr.Length; i++)
//newArr[0] = 100;
//newArr[1] = 20;
//newArr[2] = 3;
//newArr[3] = 5;
//newArr[4] = 10000;

//Array.Sort(newArr);
//Array.Reverse(newArr);
//var r = Array.IndexOf(newArr, 10000);
//Array.Clear(newArr, 1, 3);
//Array.Copy(newArr, arrx, newArr.Length);
//Array.Resize(ref newArr, 10);

//Array.ForEach(newArr, n => Console.WriteLine(n));

//foreach (int x in newArr)
//{
//    Console.WriteLine(x);
//}

//Console.WriteLine(r);

//Console.WriteLine("---------------------");


//for (int i = 0; i < newArr.Length; i++)
//{
//    Console.WriteLine(newArr[i]);
//}

//List<int> newList = new List<int>();
//newList.Add(1);
//newList.Add(2);
//newList.Add(3);
//newList.Add(4);
//newList.Add(5);
//newList.Add(6);
//newList.Add(7);
//newList.Remove(1); // value
//newList.RemoveAt(2); // index
//newList.IndexOf(2); // index
////newList.Clear();
//newList.Contains(3); // value
//newList.Sort(); 
//newList.Reverse();
//newList.Insert(1, 1000000); // index , value
//newList.AddRange(newArr);

//newList.ForEach(x => Console.WriteLine(x));

//for (int i = 0; i < newList.Count; i++)

//Test t = new Test();

//t.hello( "Hi " + Console.ReadLine() );
//t.hello("Mina");
//t.hello("Mona");

//var ex = -1 + 4 * 6;
//t.SpecifiedOperationsResults(ref ex);
//int x = 10;
//int y = 20;

//t.swap1(ref x,ref y);

//t.swap2(1,2);

//int num1 = 1;
//int num2 = 2;
//int num3 = 4;
//int result;

//t.multiply(ref num1 , ref num2 , ref num3, out result);

//t.MultiplicationTable(5);

//t.RepeatNumberinRows(25);
//t.RectanglePatternwithNumber(5);

// 17, 18, 19, 20
//t.RemoveCharacterbyIndex("Aya Farag" , 2);
//t.SwapFirstandLastCharacters("AyaFarag");
//string txt = "The best Language";
//t.AddFirstCharactertoFrontandBack(ref txt);

//t.CheckPositiveandNegativePair(7 , -5);

//t.AbsoluteDifferenceorDoubleIt(10, 2);


//Test tt = new Test();

//string name = "Mina";
//tt.hello(name);
//tt.sumOfTwoNums(10, 20);
//tt.divideTwoNums(20,2);


//int exp1 = -1 + 4 * 6;  // 
//int exp2 = (35 + 5) % 7;
//int exp3 = 14 + -4 * 6 / 11;
//int exp4 = 2 + 15 / 6 * 1 - 7 % 2;
//tt.SpecifiedOperationsResults(ref exp1); // read value from memory + ref 
//tt.SpecifiedOperationsResults(ref exp2);
//tt.SpecifiedOperationsResults(ref exp3);
//tt.SpecifiedOperationsResults(ref exp4);

//Console.WriteLine("type x value");
//int x = int.Parse(Console.ReadLine());

//Console.WriteLine("type y value");
//int y = int.Parse(Console.ReadLine());

//tt.swap1(ref x, ref y);

//tt.swap2(int.Parse(Console.ReadLine()), int.Parse(Console.ReadLine()));

//tt.RepeatNumberinRows(25);

//tt.RectanglePatternwithNumber(5);

//int num1 = 10;
//int num2 = 20;
//int num3 = 30;
//int result = 50;
//tt.multiply(ref num1, ref num2 , ref num3, out result);

// 20
//tt.abslute(5 , 3);

// create new object

//string[] names = Enum.GetNames(typeof(Status));
//Console.WriteLine(string.Join(", ", names)); // Pending, Approved, Rejected

//// Get all values
//Array values = Enum.GetValues(typeof(Status));
//foreach (var val in values)
//    Console.WriteLine($"{val} = {(int)val}");

//// Parse string to enum
//Status s1 = (Status)Enum.Parse(typeof(Status), "Approved");
//Status s2 = Enum.Parse<Status>("Approved");

// TryParse (safe)
//if (Enum.TryParse("Rejected", out Status s3))
//    Console.WriteLine(s3); // Rejected

//// Check if value exists
//bool isDefined = Enum.IsDefined(typeof(Status), 1);  // True
//bool nameExists = Enum.IsDefined(typeof(Status), "Pending"); // True

//Category cat = new Category();

//cat.Id = 2;
//cat.Name = "Cat 1";
//cat.code = "1230";                                                                                
//cat.createCategory();
//cat.updateCategory();
//cat.deleteCategory();

//CreateUser cu = new CreateUser();
//cu.Name = "Aya";
//cu.Email = "aya@gmail.com";

//CreateUser cu2 = new CreateUser();
//cu2.Name = "Aya";
//cu2.Email = "aya@gmail.com";


//Cart ct = new Cart();
//ct.AddToCart();
//ct.Id = 4;
//ct.Total = 22.2m;


//User user = new User();

//user.Gender = (int) Gender.Male;
//user.Gender = (int) Gender.Male;

//user.Status = (int) Status.Rejected;

//user.Status = (int) Status.Approved;
//-------------------------------------------

//Brand.BrandName();
//Brand b = new Brand();
//b.Age(31);
//b.create();

//Test t1 = new Test();
//t1.hello("AHmed");

//Status s1 = (Status) Enum.Parse(typeof(Status), "Approved");
//string s2 = (string) Enum.Parse(typeof(Status), "Approved");
//Console.WriteLine(s2);

//Console.WriteLine(user.Status);

//if (Enum.IsDefined(typeof(Status) , "Approved"))
//{
//    user.Status = (int) Status.Approved;
//}
//else
//{
//    user.Status = (int) Status.Rejected;
//}


//string[] gender2 =  Enum.GetNames(typeof(Gender));
//// for
//var gender3 =  Enum.GetValues(typeof(Gender));
//// for


//string[] names = Enum.GetNames(typeof(Status));
//string[] gender = Enum.GetNames(typeof(Gender));
//// Gender : Male - female

//var Values =  Enum.GetValues(typeof(Status));

//for (int i = 0; i < gender.Length; i++)
//{
//    Console.WriteLine(gender[i]);
//}
//Console.WriteLine("------------------------");

//foreach (var val in Values)
//{
//    Console.WriteLine(val);
//}

//Enum.IsDefined(typeof(Status), 1);
//Enum.IsDefined(typeof(Status), "Approved");

//int[] arr = new int[5];
//List<int> lar = new List<int>();


//Hashtable ht1 = new Hashtable();

//Test t = new Test();

//t.blank();

// Mutable ValueTuple (int id,string name) tuple2 = (101, "Aya"); tuple2.name = "Farag"; Console.WriteLine(tuple2.name);

// ---------Advanced
// Generic 
// Extention Method
// Built in functions
// Delegate
// LINQ  IEnumerable - IQueryable

// OOP - Abstract - Interface 4
// Design Pattern : SOLID Principles 5

// Entity Framewok 
// ASP .NET Core Framework

// how to define data types for class members

//Brand<int , string , bool> b1 = new Brand<int, string, bool>();

//Brand<string, string , string> b2 = new Brand<string, string, string>();

//Brand<bool, bool ,int> b3 = new Brand<bool, bool, int>();


//Brand<string , int , int> brand1 = new Brand<string, int, int>();
//brand1.Id = 1;
//brand1.Logo = 22;
//brand1.edit(1);


//Brand<string , string, string> brand2 = new Brand<string, string, string>();


//User<int> user1 = new User<int>();

//User<string> user2 = new User<string>();

//User<bool> user3 = new User<bool>();



//List<string> ListStr = new List<string>();
//ListStr.Add("test");
//ListStr.Add("tttttt");
//ListStr.Add("rrrrrrr");


//List<int> ListInt = new List<int>();
//ListInt.Add(1);
//ListInt.Add(2);
//ListInt.Add(3);
//ListInt.Add(4);

// Class - Object - Struct - Record - Emun
// Data Stucture : Multi values : Array - List<int> - Hashtable - HashSet - Dictionary - Tuple - LinkedList - Queue - Stack
//                                IList<> - ICollection<> - IEnumerable<> - IQueryable<>
// Generic - <T>  int string bool object - user - product - order - cart
// Extention Method
// Delegate => pointer for the function 
// LINQ
// Task LINQ
// Task problem statement = 30 

// Array.sort(arr);

// string.Fullname();
// int.CalacAge();
// 


// calling function 
// object - normal 
// class name - static

//User<string>.Register("e@gmail.com", "123456789");

//User<string> u1 = new User<string>();
//u1.fullname("Ahmed", "Ibrahim");



//List<int> l1 = new List<int>();


//List<Cart> carts = new List<Cart>();

// Extention Method => Method that calls from data type 
// Rules : 
// class static 
// function static 
// first param contains this keywork 


//string name1 = "Mina";
//name1.FullName("Atef");

//int age = 10;
//var yourAge = age.YourAge();
//Console.WriteLine(yourAge);

//string birthyear = "1994";
//var myage = birthyear.CalacAge("2025");

//Console.WriteLine(myage);


//List<string> L1 = new List<string>();


//L1.CountList();

//ArrayList arr = new ArrayList();
//arr.CopyArray();

//string desc = "fvbjv jgvbn gjbn fjcndhebyrhbtujmvrocekdehbhrbfutjgt nikgmeodwbd";
//desc.readMore();

//name1.readMore();

//Product pro = new Product();

//Product.createProduct del = pro.create;
//del.Invoke();


//Product.createProduct del1 = pro.update;
//del1.Invoke();

//Product.createProduct del2 = () =>
//{
//    Console.WriteLine("Callback function");
//};
//del2.Invoke();


//Product.Createqty QDel = pro.Quantity;
//var re =  QDel.Invoke(400);  // return 400

//Console.WriteLine(re);


// pointer - function 
// pointer - no function -> callback function
// no pointer - no functions -> built in delegate ->  Action - Func - predicate

//Action del3 = () => 
//{
//    Console.WriteLine("hello action no parms");
//};
//del3.Invoke();

//Action<bool, string> del4 = (a, b) =>
//{
//    var x = 10;
//    Console.WriteLine(x);
//    Console.WriteLine();
//};

//Action<bool, int, string, decimal> del5 = (a, b, c, d) =>
//{
//    Console.WriteLine(a);
//    Console.WriteLine(b);
//    Console.WriteLine(c);
//    Console.WriteLine(d);

//};

//del5.Invoke(true, 10, "Hello", 10.5m);

//// return type calback function 

//Func<bool , float ,int, string, string> FDel = (a,b,c,str) =>
//{
//    return str;

//};

//var x = FDel.Invoke(true, 5.5f , 10, "Success");
//Console.WriteLine(x);


//Predicate<int> PDel = (a) =>
//{
//    return a > 21;
//};

// LINQ -> Language integrated query

// Query syntax 
// Method syntax -> most common used

// LINQ -> OOP -> Entity Framework 

//List<Product> products = new List<Product>()
//{
//    new Product(){ Id = 1 , Title = "Pro1", Price = 100 },
//    new Product(){ Id = 2 , Title = "Pro2", Price = 200 },
//    new Product(){ Id = 3 , Title = "Pro3", Price = 300 },
//    new Product(){ Id = 4 , Title = "Pro4", Price = 700 },
//    new Product(){ Id = 5 , Title = "Pro5", Price = 400 },
//    new Product(){ Id = 6 , Title = "Pro6", Price = 500 },

//};

// query syntax

//var query = from item in products
//            where item.Id >= 4
//            where item.Price > 300
//            orderby item.Id descending
//            select item;

// Method syntax
// chaining methods
// Func<product , bool> del = (product) => { return product.id < 5  };

//Product p = new Product();

// delegate = function
// delegate = no function -> callback
// no delegate = no function
// Func = callback


// Func => callback 
// Count, Sum, Average, Min, Max

//First, Last, Single, ElementAt

//Any, All, Contains

//Union, Intersect, Except, Distinct

//Skip, Take, SkipWhile, TakeWhile

//ToList, ToArray, ToDictionary

//Aggregate


//
//

//List<int> Lint = new List<int>();
//Lint.Add(1);
//Lint.Add(2);
//Lint.Add(3);
//Lint.Add(4);
//Lint.Add(5);

//var x = Lint.Contains(2);
//int x1 = Lint.Sum();
//x1 = Lint.Count();
//double x2 = Lint.Average();
//var x11 = Lint.Max();
//var x12 = Lint.Min();



//var query = products
//    .Where(x => x.Price < 500)
//    .Where(x => x.Id < 5)
//    .OrderBy(x => x.Price)
//    .OrderByDescending(x => x.Price)
//    .Skip(2)
//    //.Take(3)
//    .TakeWhile(x => x.QTY > 4)
//    //.FirstOrDefault(x => x.QTY == 5);
//    //.First(x => x.QTY < 10);
//    //.All(x => x.Price > 100);
//    //.Any(x => x.QTY > 10);
//    //.Contains(new Product() { Id = 1});
//    //.Select(a => new { a.Title })
//    .ToList();

// DTO -> Data transfer object , VM -> view model
// Goup by - join - compination



//foreach (var item in query)
//{
//    Console.WriteLine(item.Id);
//    Console.WriteLine(item.Title);
//    Console.WriteLine(item.Price);
//    Console.WriteLine("-----------------------");

//}




#endregion

#region LINQ Many to Many
// Set Operators

//List<int> Lx = new List<int> { 1 ,2,3,4,5 , 1 , 2 ,4 };
//List<int> LY = new List<int> { 3,4,5,6,7,8};

//var union = Lx.Union(LY); // 1,2,3,4,5,,3,4,5,6,7,8

//var intersect = Lx.Intersect(LY); // 3,4,5

//var except = Lx.Except(LY); //1,2 

//var distinct = Lx.Distinct(); // 1,2,3,4,5

var students = new List<Student>
{
    new Student { Id = 1, Name = "Ali" },
    new Student { Id = 2, Name = "Mona" },
    new Student { Id = 3, Name = "Sara" }
};

var courses = new List<Course>
{
    new Course { Id = 1, Title = "Math" },
    new Course { Id = 2, Title = "Science" },
    new Course { Id = 3, Title = "History" }
};

var studentCourses = new List<StudentCourse>
{
    new StudentCourse { StudentId = 1, CourseId = 1 }, // Ali -> Math
    new StudentCourse { StudentId = 1, CourseId = 2 }, // Ali -> Science
    new StudentCourse { StudentId = 2, CourseId = 1 }, // Mona -> Math
    new StudentCourse { StudentId = 3, CourseId = 3 }  // Sara -> History
};
// Problem Statement - Many to many
// Find students with their enrolled courses

// Query syntax
//var query = from s in students
//            join sc in studentCourses on s.Id equals sc.StudentId
//            join c in courses on sc.CourseId equals c.Id
//            select new { Student = s.Name, Course = c.Title };

//foreach (var item in query)
//{
//    Console.WriteLine($"{item.Student} -> {item.Course}");
//}

//Method Syntax
//            1
var result = students
    //        2
    //               on student.Id == StudentCourse.StudentID
    .Join(studentCourses, s => s.Id, sc => sc.StudentId, (s, sc) => new { s, sc })
    //        3
    //            on studentCourse.ID     ==  Course.ID
    .Join(courses, temp => temp.sc.CourseId, c => c.Id,
          //                          temp.student.Name      course.Title
          (temp, c) => new { Student = temp.s.Name, Course = c.Title })
    .ToList();

//foreach (var item in result)
//{
//    Console.WriteLine($"{item.Student} -> {item.Course}");
//}
#endregion

#region Problem Solving

var students4 = new List<Student>
{
    new Student { Id = 1, Name = "Ali", Age = 18, ClassroomId = 1, Score = 85 },
    new Student { Id = 2, Name = "Mona", Age = 19, ClassroomId = 2, Score = 92 },
    new Student { Id = 3, Name = "Sara", Age = 20, ClassroomId = 1, Score = 76 },
    new Student { Id = 4, Name = "Omar", Age = 18, ClassroomId = 3, Score = 65 },
    new Student { Id = 5, Name = "Hassan", Age = 21, ClassroomId = 2, Score = 55 }
};

var classrooms = new List<Classroom>
{
    new Classroom { Id = 1, Title = "Math" },
    new Classroom { Id = 2, Title = "Science" },
    new Classroom { Id = 3, Title = "History" }
};


// 1. Filtering

//Find all students who are older than 18.
var q1 = from s in students
         where s.Age > 18
         select s;

// Method Syntax
var m1 = students.Where(s => s.Age > 18);
//Get all students with scores above 80.

//2. Projection

//Select only student names.
//Select student names with their scores in a new anonymous object { Name, Score }.
var q2 = from s in students
         select new { s.Name, s.Score };

// Method Syntax
var m2 = students.Select(s => new { s.Name, s.Score });

//3.Sorting

//Sort students by age ascending.
//Sort students by score descending.
var q3 = from s in students
         orderby s.Score descending
         select s;

// Method Syntax
var m3 = students.OrderByDescending(s => s.Score);

//4. Grouping

//Group students by their classroom ID.
var q4 = from s in students
         group s by s.ClassroomId into g
         select new { ClassroomId = g.Key, Students = g };

// Method Syntax
var m4 = students.GroupBy(s => s.ClassroomId)
                 .Select(g => new { ClassroomId = g.Key, Students = g });
//Group students by age.

//5. Joining

//Join students with classrooms to display { StudentName, ClassroomTitle }.
// Query Syntax
var q5 = from s in students
         join c in classrooms on s.ClassroomId equals c.Id
         select new { s.Name, Classroom = c.Title };

// Method Syntax
var m5 = students.Join(classrooms,
                       s => s.ClassroomId,
                       c => c.Id,
                       (s, c) => new { s.Name, Classroom = c.Title });
//Get all students with the classroom title where they belong.

//6. Aggregation

//Find the average score of all students.
// Query Syntax
var q6 = (from s in students
          select s.Score).Average();

// Method Syntax
var m6 = students.Average(s => s.Score);
//Find the highest score among students.
//Count how many students are in Classroom 2.

//7. Element Operators

//Get the first student in the list.
// Query Syntax
var q7 = (from s in students
          select s).First();

// Method Syntax
var m7 = students.First();
//Get the last student with a score above 70.
//Get a single student with Id = 3.

//8. Quantifiers

//Check if there is any student with a score less than 50.
// Query Syntax
var q8 = (from s in students
          where s.Score < 60
          select s).Any();

// Method Syntax
var m8 = students.Any(s => s.Score < 60);
//Check if all students are older than 17.
//Check if the list contains a student named "Mona".

//9. Set Operators

//Get distinct ages of students.
// Query Syntax
var q9 = (from s in students
          select s.Age).Distinct();

// Method Syntax
var m9 = students.Select(s => s.Age).Distinct();
//Find students who have scores that intersect with {55, 65, 92}.

//10.Partitioning

//Take the top 3 students with the highest score.
// Query Syntax
var q10 = (from s in students
           orderby s.Score descending
           select s).Take(3);

// Method Syntax
var m10 = students.OrderByDescending(s => s.Score).Take(3);
//Skip the first 2 students and return the rest.

//11. Conversion

//Convert the students list into an array.
//Create a dictionary from students with Id as key and Name as value.
// Query Syntax
var q11 = (from s in students
           select s).ToDictionary(s => s.Id, s => s.Name);

// Method Syntax
var m11 = students.ToDictionary(s => s.Id, s => s.Name);

#endregion



#region Linq part 2
// Projection : VM - DTO

// LINQ : Filtering - Projection - Sorting -  - Element Operators - Quantifiers
//        Partitioning  - Conversion
//      Aggregation 

//      Multiple from (SelectMany) - Grouping (GroupBy) - Joining (Join) - Set Operators -
//      

//      Problem Statement



List<Product> products = new List<Product>()
{
    new Product() { Id = 1, Title = "Pro1", Price = 100 , QTY = 10},
    new Product() { Id = 2, Title = "Pro2", Price = 200 ,QTY = 5},
    new Product() { Id = 3, Title = "Pro3", Price = 300 ,QTY = 3},
    new Product() { Id = 4, Title = "Pro4", Price = 700 ,QTY = 20},
    new Product() { Id = 5, Title = "Pro5", Price = 400 ,QTY = 220},
    new Product() { Id = 6, Title = "Pro6", Price = 500 ,QTY = 1},

}
;
// Automapper => map between DTO and real Object
// DTO : Data Transfer object 

// select title from products; // performance
// select * from product;

var query = products
    .Where(a => a.Price > 100)
    .Where(a => a.QTY > 5)
    //.OrderBy(p=>p.Id)
    //.OrderDescending()
    //.OrderByDescending(p=>p.Price)

    //.Select(p => new ProductDTO() { Id = p.Id, Title = p.Title })
    //.First(a=>a.Id == 1); // false // throw new exception("this element does not exist)
    .FirstOrDefault();  // false // null
                        //.ElementAt(3);
                        //.ElementAtOrDefault(1);
                        //.ToList();
                        //.All(a => a.QTY > 1);
                        //.Any(a=>a.Price > 1000);

List<int> l1 = new List<int>();
l1.Add(1);
l1.Add(2);
l1.Add(3);
l1.Add(4);
l1.Add(5);
l1.Add(6);

List<string> Ls3 = new List<string>()
{
    "Ahmed" , "Mona" , "Amr", "Mina" , "Kirolls", "Amr"
};

var qx = Ls3
    .Where(a => a == "Amr")
    .ToList();
//.Contains("amr");

//foreach (var item in qx)
//{

//    Console.WriteLine(item);
//    Console.WriteLine("------------");


//}
var qq2 = l1
    //.Contains(2);
    //.Sum()
    //.Where(a => a > 4)
    //.Max();
    .Min();
//.Average();



if (query == null)
{

}

//foreach (var item in query)
//{
//    Console.WriteLine(item.Id);
//    Console.WriteLine(item.Title);
//    //Console.WriteLine(item.Price);
//    Console.WriteLine("------------");


//}
// Done
var qt = students.Where(a => a.Age > 18).ToList();
// Done
var qt2 = students.Where(s => s.Score > 80).FirstOrDefault();

#endregion

#region Joins 

var students1 = new List<Student>
{
    new Student { Id = 1, Name = "Ali", Age = 18, ClassroomId = 1, Score = 85 },
    new Student { Id = 2, Name = "Mona", Age = 19, ClassroomId = 2, Score = 92 },
    new Student { Id = 3, Name = "Sara", Age = 20, ClassroomId = 1, Score = 76 },
    new Student { Id = 4, Name = "Omar", Age = 18, ClassroomId = 3, Score = 65 },
    new Student { Id = 5, Name = "Hassan", Age = 21, ClassroomId = 2, Score = 55 }
};

var classrooms1 = new List<Classroom>
{
    new Classroom { Id = 1, Title = "Math" },
    new Classroom { Id = 2, Title = "Science" },
    new Classroom { Id = 3, Title = "History" }
};
// Relation: One to One 
//           One to many ---------------------
//           Many to Many
// select Student.Id , .Name , Classroom.Title
// on student.classroomId == classroom.Id


var qqq =
    students1
    .Where(a => a.Age > 18)
    .Join(classrooms1, s => s.ClassroomId, cs => cs.Id,
    (stu, classroo) => new { stu.Id, stu.Name, classroo.Title })
    .OrderByDescending(a => a.Id)
    .ToList();

//foreach (var item in qqq)
//{
//    Console.WriteLine("Student ID " + item.Id);
//    Console.WriteLine("Student Name " + item.Name);
//    Console.WriteLine("Classroom Title " + item.Title);
//    Console.WriteLine("-------------------------");

//}

#endregion


JulyApp.OOP.User u1 = new JulyApp.OOP.User();
//u1.Id = 1;
//u1.Name = "";
//u1.Email = "";
//u1.Age = 31;
//u1.Address = "Dubai";

//u1.register();
//u1.login();
//u1.logout();
//u1.fulname();
//u1.EditProfileInfo();
//u1.uploadPhoto();


Manager m = new Manager();
//m.Id = 1;
//m.Name = "";
//m.Email = "";
//m.Password = "";
//m.JobTitle = "";
//m.Position = "";
//m.Salary = 15000;
//Console.WriteLine(m.Id);
//m.fulname();
//m.login();
//m.logout();
//m.register();
//m.AddTask();
//m.checksalary();
//m.DeductSalary();
//m.Report();

// OOP
// Abstraction
// Inheritance
// Encapsulation - To protect the class member and define the access level
//               - setter - getter | access modifier 
// Polymorphisim - overload - override



// public -> access for all
// private -> for the same class only
// protected -> for the inherted class [ child ] 
// internal -> within the same assembly
// protected internal -> same assembly and child class
// private protected -> same class same assembly


Console.ReadKey();
