using System;

namespace geometricShapes
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Shape[] fig = { new Square("quadro", 10), new Circle(4), new Triangle((5, 6, 7)) };
                foreach (var item in fig)
                    {
                        item.Show();
                        Console.WriteLine("Perimeter {0}, Area {1:N3}", item.Perimeter(), item.Area());

                    }

                ((Triangle)fig[2]).Rotate(10);
                ((Square)fig[0]).Rotate(20);

                //((Triangle)fig[2]).SetSide(1, 4);

                Console.WriteLine("Circle radius {0}", ((Circle)fig[1]).radius);
                Console.WriteLine("Square side {0}", ((Square)fig[0]).side);
                Console.WriteLine("Triangle side 3 is {0}", ((Triangle)fig[2]).side3);
            }
            catch (ArgumentException ar)
            {
                Console.WriteLine(ar.Message);
            }
           

            

            //Triangle t = new Triangle();
            //double[] l = t.GetSide();
            //foreach(var item in l)
            //    Console.WriteLine("{0}", item);
            //Console.WriteLine("\n{0}", t.GetSide(2));
        }
    }
}
