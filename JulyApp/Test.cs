using System.Collections;
using System.Collections.Generic;
using System.Text;


namespace JulyApp
{
    // classroom -> has many -> students
    // course -> has many students , student -> belongo to many course , StudentCourse
    public class Test
    {
        public void blank()
        {
            List<string> l2 = new List<string>();
            l2.Add("Ahmed");
            l2.Add("Mohamed");
            l2.Add("Mahmoud");


            // ahmed - mohamed - mahmoud 

            // [ "id"=> 1 , "name => "hossam", "email", "a@gmail.com"]

            Hashtable ht = new Hashtable();
            ht.Add("id", 1);
            ht.Add("number", 2);   // key , value // key must be unique   
            ht.Add("email" , "aya@gmail.com");
            ht.Add("age", 31);

            ht["name"] = "Aya";
            ht["email"] = "mina@gmail.com";

            //ht.Remove("id");
            //ht.ContainsKey("name");  // true 
            //ht.ContainsValue("Aya"); // true
            //ht.Clear();

            for (int i =0; i < ht.Count; i++)
            {
                Console.WriteLine(ht[i]);
            }
            // [ "id"=> 1 , "name => "hossam", "email", "a@gmail.com" , "id" => 2 , "email"=> ""] 

            Dictionary<int , bool> str = new Dictionary<int , bool>();
            str.Add(1, true);
            str.Add(2, false);

            Dictionary<int , string> dict = new Dictionary<int , string>();
            dict.Add(1, "Aya");
            dict[2] = "Farag";
            dict.Remove(1);
            dict.ContainsKey(2);   // true
            dict.ContainsValue("Farag");   // true
            dict.TryGetValue(2, out string val);
            dict.Clear(); // empty the dictionary
            //dict.Count;

            List<int> l1 = new List<int>();
            l1.Add(1);
            l1.Add(2);
            l1.Add(3);
            l1.Add(1);
            l1.Add(2);
            l1.Add(3);

            HashSet<string> set1 = new HashSet<string>();

            HashSet<int> set = new HashSet<int>();   // values unique
            set.Add(1);
            set.Add(2);
            set.Add(3);
            set.Add(4);
            set.Add(5);
            set.Add(6);
            set.Add(6);
            set.Add(6);
            set.Add(6);
            set.Add(6);
            set.Add(6);
            set.Add(6);

            set.Contains(2); //true
            set.Remove(1); 
            set.UnionWith(l1);  // add list 
            set.IntersectWith(new HashSet<int> { 2, 3 }); // 2, 3
            set.ExceptWith(new HashSet<int> { 4,5 });
            set.Clear();

            var tuple1 = Tuple.Create(1, "Aya", true);
            Console.WriteLine(tuple1.Item1);
            Console.WriteLine(tuple1.Item2);
        }
        public void hello(string name)
        {
            Console.WriteLine("Hello  " + name );
        }

        // 2
        public void sumOfTwoNums(int num1 , int num2)
        {
            int result = num1 + num2;
            Console.WriteLine(result);
            
        }

        // 3
        public void divideTwoNums(int num1, int num2)
        {
            int result = num1 / num2;
            Console.WriteLine(result);
        }

        // 4
        public void SpecifiedOperationsResults(ref int expression)
        {
             Console.WriteLine(expression);
        }

        // 5
        public void swap1(ref int x , ref int y)
        {
            // x = 10000
            // y = 4000

            var temp = x; // ? 10
            x = y;    // ? 20
            y = temp;  //? 10
            
            Console.WriteLine("x is "+ x); // 20
            Console.WriteLine("Y is " + y); // 10

        }

        // 5
        public void swap2(int x, int y)
        {
            

            x = x + y;   
            
            y = x - y;  
            x = x - y;  
            
            Console.WriteLine("x is "+ x);
            Console.WriteLine("y is " + y);


        }

        public void multiply(ref int num1, ref int num2, ref int num3 , out int result)
        {
            
            result = num1 * num2 * num3; // 100
            Console.WriteLine(result);
        }

        public void ArithmeticOperations()
        {
            Console.WriteLine();
        }

        //Loop through numbers from 1 to 10 to generate multiplication table for the entered number
        public void MultiplicationTable(int num)  // 10
        {
            num = 50;
            Console.WriteLine("-------------------------------");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine("Number is {0} and index is {1} ", num, i);
                Console.WriteLine(num * i);
                Console.WriteLine("-------------------------------");

            }

        }

        public void AverageofFourNumbers(int num1 , int num2, int num3 , int num4, out int avg)
        {
            avg = (num1+num2+num3+num4) / 4;
            Console.WriteLine(avg);
        }

        public void SpecifiedFormulawithThreeNumbers()
        {

        }

        public void PrintAge()
        {
            Console.WriteLine();
        }

        public void RepeatNumberinRows(int input)
        {
            for (int n=0; n < 2; n++)   // twice
            {
                for (int i = 0; i < 4; i++)
                {
                    Console.Write("{0} ", input);
                }
                Console.WriteLine();
                
                for (int i = 0; i < 4; i++)
                {
                    Console.Write("{0}", input);
                }
                Console.WriteLine();

            }

        }

        public void RectanglePatternwithNumber(int digit)
        {
            for (int row = 1; row <= 5; row++) // iteration 1
            {
                for (int col = 1; col <= 3; col++) 
                {
                    if (row == 1 || row == 5)  ///
                    {
                        Console.Write(digit);
                    }
                    else if(col == 1 || col ==3) ///
                    {
                        Console.Write(digit + " ");
                        //Console.Write("{0} ", digit); //
                    }
                }
                Console.WriteLine();

            }

        }

        public void CelsiustoKelvinandFahrenheit(int temperature , string type)
        {
            if (type == "Kelvin")
            {
                Console.WriteLine("Kelvin = {0}", temperature + 273);
            }
            else if (type == "Fahrenheit")
            {
                Console.WriteLine("Fahrenheit = {0}", temperature * 18 / 10 + 32);
            }
        }

        public void RemoveCharacterbyIndex(string text , int index)
        {
            string newStr = "";
            for(int i = 0; i < text.Length; i++)
            {
                if (index == i)
                {
                    continue;
                }
                else
                {
                    newStr += text[i];
                }
            }
            Console.WriteLine(newStr);

        }

        public void RemoveCharacterbyIndex2(string text, int index)
        {
            StringBuilder newStr = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                if (i != index)
                {
                    newStr.Append(text[i]);
                }
            }

            Console.WriteLine(newStr.ToString());
        }

        public void SwapFirstandLastCharacters(string text)
        {
            StringBuilder sb = new StringBuilder();
            for(int i = 0;i < text.Length; i++)
            {
                if (i == 0)
                {
                    sb.Append(text[text.Length - 1]);
                }
                else if (i == text.Length - 1)
                {
                    sb.Append(text[0]);
                }
                else
                {
                    sb.Append(text[i]);
                }
            }
            Console.WriteLine(sb.ToString());
        }

        //17
        public void AddFirstCharactertoFrontandBack(ref string text)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                sb.Append(text[i]); 
                if (i == 0 || i == text.Length-1) 
                {
                    sb.Append(text[0]);        
                }
            }
            Console.WriteLine(sb.ToString());
        }

        // 18
        public void CheckPositiveandNegativePair(int x , int y) 
        {
            if ((x < 0 && y > 0) || (x > 0 && y < 0))
            {
                Console.WriteLine("True");
            }
            else 
            {
                Console.WriteLine("False");
            }

        }

        // 19
        public void SumorTripleSumofIntegers(int x , int y)
        {
            int r;
            if (x == y)
            {
                r = (x + y) * 3;
            }
            else
            {
                r = x + y;
            }
            Console.WriteLine(r);
        }

        //20
        public void AbsoluteDifferenceorDoubleIt(int x , int y)
        {
            int d;
            if (x > y)
            {
                d = (x - y) * 2;
            }
            else
            {
                d = y - x;
            }
                
            Console.WriteLine(d);
        }


        // Problem Statements
        // Data Structure : Dic - tuple - class - struct - enum 

        // Generic 
        // delegate
        // extention method ... 
        // Linq ... DB

        // OOP -> structure
        // Entity Framework + ASP .NET Core 

        public void abslute(int num1 , int num2)
        {
            int diff; // 
            if(num1 > num2)
            {
                diff = ((num1 - num2) * 2);
                // double of difference
            }
            else
            {
                diff = num2 - num1;
            }
            Console.WriteLine(diff);
        }
    }
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int ClassroomId { get; set; }
        public int Score { get; set; }
    }

    public class Classroom
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }

    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }

    public class StudentCourse
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }
}
