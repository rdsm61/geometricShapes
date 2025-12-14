using System;

namespace geometricShapes
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Shape[] fig = { new Square("quadro", 10), new Circle(4), new Triangle((5, 5, 6)) };
                foreach (var item in fig)
                    {
                        item.Show();
                        Console.WriteLine("Perimeter {0}, Area {1:N3}", item.Perimeter(), item.Area());

                    }

                ((Triangle)fig[2]).Rotate(10);
                ((Square)fig[0]).Rotate(20);

                ((Triangle)fig[2]).SetSide(1, 12);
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
