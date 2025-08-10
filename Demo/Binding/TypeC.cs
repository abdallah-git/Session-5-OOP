using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    internal class TypeC : TypeB 
    {

        #region property 
        public int C { get; set; }

        #endregion


        public TypeC(int a , int b , int c ) : base (a , b )
        {
            C = c; 
        }




        public new void myfunc01()
        {
            Console.WriteLine("iam typec [grand child ]  ");
        }





        public override void myfunc02()
        {
            Console.WriteLine($"this my func02 from base TypeA : A = {A} , b = {B}  , c = {C}  ");
        }







    }
}
