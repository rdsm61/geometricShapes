using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geometricShapes
{
    class Triangle : Shape, IRotate
    {
        private double[] sides = new double[3];
        public double side1 { get { return sides[0]; } set { side1 = sides[0]; } }
        public double side2 { get { return sides[1]; } set { side1 = sides[1]; } }
        public double side3 { get { return sides[2]; } set { side1 = sides[2]; } }
        //public double[] sides
        //{
        //    get
        //    { return new double[3]; }

        //    set
        //    {
        //        for (int i = 0; i < 3; i++)
        //        {
        //            sides[i] = 5;
        //        }
        //    }
        //}
        public Triangle(string name, double[] sides) : base(name)
        {
            int i = 0;
            foreach(double item in sides)
            {
                this.sides[i++] = item;
            }

            if (this.IsTriangle() == false)
            {
                throw new ArgumentException("Each side of a triangle should be less than sum of others");
            }
        }

        public Triangle(string name, (double, double, double) a):base(name){
            sides[0] = a.Item1;
            sides[1] = a.Item2;
            sides[2] = a.Item3;

            if (this.IsTriangle() == false)
            {
                throw new ArgumentException("Each side of a triangle should be less than sum of others");
            }
        }

        public Triangle((double, double, double) a)
        {
            sides[0] = a.Item1;
            sides[1] = a.Item2;
            sides[2] = a.Item3;

            if (this.IsTriangle() == false)
            {
                throw new ArgumentException("Each side of a triangle should be less than sum of others");
            }
        }


        public Triangle(double[] sides)
        {
            for (int i = 0; i < sides.Length; i++)
            {
                this.sides[i] = sides[i];
            }

            if (this.IsTriangle() == false)
            {
                throw new ArgumentException("Each side of a triangle should be less than sum of others");
            }
        }

        public Triangle(double length)
        {
            for (int i = 0; i < 3; i++)
            {
                sides[i] = length;
            }

            if (this.IsTriangle() == false)
            {
                throw new ArgumentException("Each side of a triangle should be less than sum of others");
            }
        }

        public Triangle()
        {
            sides[0] = 3;
            sides[1] = 4;
            sides[2] = 5;
        }

        public double[] GetSide()
        {
            double[] lengths = new double[3];
            for (int i = 0; i < 3; i++)
                lengths[i] = sides[i];

            return lengths;
        }

        public double GetSide(int n)
        {
            if (n <= 3 && n >= 1) 
            {
                return sides[n - 1];
            } 
            else
            {
                Console.WriteLine("Number of side should be from 1 to 3");
                return -1;
            }
        }

        public void SetSide(double[] lengths)
        {
            for (int i = 0; i < 3; i++)
                sides[i] = lengths[i];

            if (this.IsTriangle() == false)
            {
                throw new ArgumentException("Each side of a triangle should be less than sum of others");
            }
        }

        public void SetSide(int n, double length)
        {
            if (n <= 3 && n >= 1)
                sides[n - 1] = length;
            else
                Console.WriteLine("Number of side should be from 1 to 3");

            if (this.IsTriangle() == false)
            {
                throw new ArgumentException("Each side of a triangle should be less than sum of others");
            }
        }

        public bool IsTriangle()
        {
            return sides[0] < sides[1] + sides[2] && sides[1] < sides[0] + sides[2] && sides[2] < sides[0] + sides[1];
        }

        public override double Perimeter()
        {
            return sides[0] + sides[1] + sides[2];
        }

        public override double Area()
        {
            double p = (double)Perimeter() / 2;
            return Math.Sqrt(p * (p - sides[0]) * (p - sides[1]) * (p - sides[2]));
        }

        public override string ToString()
        {
            if (name != null)
                return name;
            else
                return "triangle";
        }

        public override void Show()
        {
            base.Show();
            Console.Write("Sizes of {0} are ", this.ToString());
            foreach(double item in sides)
            {
                Console.Write("{0}, ", item);
            }
            Console.WriteLine();
        }

        public void Rotate(double angle)
        {
            Console.WriteLine("Figure {0} is rotated on {1}", this.ToString(), angle);
        }

    }
}
