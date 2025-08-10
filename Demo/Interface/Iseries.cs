using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface
{
    internal interface Iseries
    {


        public int current { get; set; }


        public void getnext(); 


       public void Reset  ()
        {
            current = 0; 
        }
             




    }
}
