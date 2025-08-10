using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface
{
    internal class Car : Vehicle, Imoveonground
    {
        public void Backword()
        {
            Console.WriteLine("move backword on ground ");
        }

        public void forward()
        {
            Console.WriteLine("move forward on ground ");
        }
        

        public void left()
        {
            Console.WriteLine("move left on ground ");
        }

        public void right()
        {
            Console.WriteLine("move right on ground ");
        
        }
    }
}
