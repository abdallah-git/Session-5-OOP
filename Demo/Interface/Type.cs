using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface
{
    internal class Type : Itype
    {
        public int MyProperty { get; set; }
        public int id { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public void mymethod ()
        {
            Console.WriteLine("hello class ");
        }
    }
}
