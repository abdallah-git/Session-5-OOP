using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface
{

    // dev 01 
    internal interface Itype
    {

        // signyure for property 
        public int id { get; set; }




        // signture for method 


        public void mymethod()
        {

        }



        // defult implement 

        public void print ()
        {
            Console.WriteLine("hello inerface ");
        }


         


    }
}
