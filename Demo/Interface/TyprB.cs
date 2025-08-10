using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface
{
    internal class TyprB : Iseries
    {
        public int current { get ; set ; }

        public void getnext()
        {
            current += 4;  ;
        }



    }
}
