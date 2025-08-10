using Demo.Binding;
using Demo.Interface;
using System.Runtime.CompilerServices;

namespace Demo
{
    internal class Program
    {


        public static void Processempolyee ( Empolyee empolyee )
        {
            if ( empolyee is not null ) 
            {
                empolyee.Getempolyeetype();
                empolyee.Getempolyeedata(); 
            }
        }





        //public static void Processempolyee(Parttimeempolyee empolyee)
        //{
        //    if (empolyee is not null)
        //    {
        //        empolyee.Getempolyeetype();
        //        empolyee.Getempolyeedata();
        //    }
        //}






        public static void print ( Iseries s )
        {
            if ( s is not null )
            {
                for ( int i =  0; i<= 5; i++ )
                {
                    Console.WriteLine(s.current);
                    s.getnext(); 
                }
                s.Reset(); 
            }
            else
            {
                return; 
            }




        }








        static void Main(string[] args)
        {

            #region Binding 

            // ref from parent [base] => object from child [derived] 


            //TypeA typeA = new TypeB( 1 , 2 );


            //typeA.A = 10;
            // typeA.B = 20;  invalid 

            /*   typeA.myfunc01();*/ // static Polymarphizm , static binding , early binding 
                                     // compilation time
                                     // "this is my func01 and iam base " 
                                     //overriding [new] 
                                     // resolve at compile time and based on ref 









            /*    typeA.myfunc02();*/  // dynamic Polymarphizm , dynamic binding , dynamic binding 
                                       // runtime time
                                       // "this is my func01 and iam der " 
                                       //overriding [override] 
                                       // resolve at run time and based on object  



            #endregion


            #region example 02 


            //Fulltimeempolyee fulltimeempolyee = new Fulltimeempolyee(10, "ahmed ", 25, 2000);
            //Processempolyee(fulltimeempolyee); 



            ////Parttimeempolyee parttimeempolyee = new Parttimeempolyee(10 , "ahmed " , 25 , 2 , 5 );
            ////Processempolyee(parttimeempolyee); 



            #endregion








            #region exanple 03 





            //TypeC typeC = new TypeC(1, 2, 3);

            //typeC.A = 10;
            //typeC.B = 20;
            //typeC.C = 30;

            //typeC.myfunc01();
            //typeC.myfunc02();  



            //TypeA typeA = new TypeC (1 , 2 , 3  );

            //typeA.A = 10;
            ////typeA.B = 20; 
            ////typeA . C = 30 ;
            //typeA.myfunc01();
            //typeA.myfunc02();  




            //TypeB typeB = new TypeC (1, 2, 3);
            //typeB.B = 20;
            //typeB.A = 10;

            //typeB.myfunc02();
            //typeB.myfunc01(); 




            //TypeA typeA = new TypeD (1 , 2 , 3 , 4 );
            //typeA.myfunc01();
            //typeA.myfunc02(); 


            //TypeB typeB = new TypeD ( 1 , 2 , 3 , 4 );

            //typeB.myfunc01();
            //typeB.myfunc02();


            //TypeC typeC = new TypeD( 1 , 2 , 3 , 4 );
            //typeC.myfunc02(); 




            //TypeA typeA = new TypeE(1, 2 , 3 , 4 ,5 );
            //TypeB typeB = new TypeE(1 , 2  , 3 , 4 , 5 );
            //TypeC typeC = new TypeE(1 , 2 , 3 , 4 , 5  );
            //TypeD typeD = new TypeE(1 , 2 , 3 , 4 , 5);



            //typeA.myfunc02();// c A = 2 , b = 1  , c = 3
            //typeB.myfunc02();// c 
            //typeC.myfunc02();// c 
            //typeD.myfunc02();// e 














            #endregion









            #region interface 




            //Itype itype = new Interface.Type();

            //itype.id = 5; 
            //itype.mymethod();
            //itype.print() ; 

            #endregion














            #region exampl0 2 







            // TypeA typeA = new TypeA () ;
            // print (typeA) ; 

            //TypeB typeB = new TypeB();
            //print(typeB); 




            #endregion





            #region example03

            //Car car = new Car();


            //car.Backword();
            //car.forward();
            //car.left();
            //car.right();




            ImoveonAir airplane = new Airplane();
            //airplane.speed = 200;
            //airplane.Backword(); 

            airplane.Backword(); 










            #endregion 





        }

    }
}
