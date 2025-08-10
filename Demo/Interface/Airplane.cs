using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface
{
    internal class Airplane : Vehicle, Imoveonground, ImoveonAir
    {
        //public void Backword()
        //{
        //    throw new NotImplementedException();
        //}

        //public void forward()
        //{
        //    throw new NotImplementedException();
        //}

        //public void left()
        //{
        //    throw new NotImplementedException();
        //}

        //public void right()
        //{
        //    throw new NotImplementedException();
        //}
        void Imoveonground.Backword()
        {
            Console.WriteLine("move backword on ground ");
        
        }

        void ImoveonAir.Backword()
        {
            Console.WriteLine("move backword on air ");
        }
    

        void Imoveonground.forward()
        {
            Console.WriteLine("move forward on ground ");
       
        }

        void ImoveonAir.forward()
        {
            Console.WriteLine("move forward on air ");
        }
        

        void Imoveonground.left()
        {
            Console.WriteLine("move left on ground ");
        }
        

        void ImoveonAir.left()
        {
            Console.WriteLine("move left on air ");
        }
        

        void Imoveonground.right()
        {
            Console.WriteLine("move right on ground ");
        
        }

        void ImoveonAir.right()
        {
            Console.WriteLine("move right on air ");
        }
    }
    }
}
