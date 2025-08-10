using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    internal class Empolyee
    {
        #region Attributes 
        public int  ID { get; set; }
        public string ?  Name { get; set; }
        public int Age { get; set; }

        #endregion




        #region methods 


        public void Getempolyeetype ()
        {
            Console.WriteLine( " iam empolyee ");
        }




        public virtual   void Getempolyeedata() 
        {
            Console.WriteLine($" Data : Id = {ID } , Name = { Name} , age = {Age }  "); 
        }



        #endregion 







    }
}
