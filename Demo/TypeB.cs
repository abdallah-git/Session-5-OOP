using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class TypeB : TypeA 
    {

        public int B { get; set; }


        public TypeB(int b, int a) : base (a)
        {
            B = b; 
        }



        public new  void myfunc01()
        {
            Console.WriteLine("this is my func01 and iam base ");
        }






        public override void myfunc02()
        {
            Console.WriteLine($"this my func02 from base TypeA : A = {A} , b = {B}  "); 
        }


    }
}
