using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    internal class TypeE : TypeD 
    {
        public int E { get; set; }




        public TypeE(int a, int b, int c, int d ,  int e ) : base(a, b, c , d ) 
        {
            E = e; 
        }





        public new void myfunc01()
        {
            Console.WriteLine("iam type E   ");
        }



        public override void myfunc02()
        {
            base.myfunc02();
            Console.WriteLine($" e = {E}") ; 
        }



    }
}
