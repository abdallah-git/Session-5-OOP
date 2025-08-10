using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    internal class TypeD : TypeC 
    {

        public int D { get; set; }



        public TypeD(  int a , int b , int c , int d ) : base (a , b , c )
        {
            D = d; 
             
        }


        public new void myfunc01()
        {
            Console.WriteLine("iam typed [grand   grand child ]  ");
        }






        public new virtual void myfunc02()
        {
            Console.WriteLine($"this my func02 from base TypeA : A = {A} , b = {B}  , c = {C}  , d = {D}  ");
        }




    }





}
