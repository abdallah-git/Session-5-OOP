using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    internal class Fulltimeempolyee : Empolyee 
    {


        #region property 
        public decimal Salary { get; set; }

        #endregion





        #region constructor
        public Fulltimeempolyee(int id , string name , int age , decimal salary )
        {
            ID = id;
            Name = name;
            Age = age;
            Salary = salary; 
        }
        #endregion






        #region methods 
        public override void Getempolyeedata()
        {
            Console.WriteLine($" Data : Id = {ID} , Name = {Name} , age = {Age} , salary = {Salary :c}  " ); 
        }



        public  new void Getempolyeetype()
        {
            Console.WriteLine(" iam  full  time  ");
        }

        #endregion 


    }
}
