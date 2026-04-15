using System;
using System.Collections.Generic;
using System.Text;

namespace startProject
{
    internal class MyClass
    {
        //This method takes two parameters, an integer and a float, and prints them to the console.
        public void SomeMethod(int firstParam, float secondParam) {
            Console.WriteLine(
                "Here are the parameters: {0} and {1}",firstParam,secondParam
                );
        }

        

    }
    public class Tester
    {
        static void Main()
        {
            int howManyPeople = 5;
            float pi = 3.14f;
            MyClass mc = new MyClass(); // Create an instance of MyClass
            mc.SomeMethod(howManyPeople,pi);
        }
    }
}
