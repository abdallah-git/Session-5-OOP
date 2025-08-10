using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    internal class Parttimeempolyee : Empolyee 
    {

        #region property 

        public decimal Hourrate { get; set; } 


        public int Countofhours { get; set; }

        #endregion




        #region constructour 
        public Parttimeempolyee(int id, string name, int age , decimal hourrate , int count )
        {

            ID = id;
            Name = name;
            Age = age;
            Hourrate = hourrate;
            Countofhours = count; 

        }

        #endregion





        #region methods 
        public override void Getempolyeedata()
        {
            Console.WriteLine($" Data : Id = {ID} , Name = {Name} , age = {Age} , hour = {Hourrate}  , count = {Countofhours} ");
        }



        public new void Getempolyeetype()
        {
            Console.WriteLine(" iam  part time  ");
        }

        #endregion 




    }
}
