using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geometricShapes
{
    class Circle : Shape
    {
        public double radius { get; set; }

        public Circle(string name, double radius) : base(name)
        {
            if (radius < 0)
                throw new ArgumentException("Radius of a circle should be positive number");
            this.radius = radius;
        }

        public Circle(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("Radius of a circle should be positive number");
            this.radius = radius;
        }

        public Circle()
        {

        }

        public double GetRadius() {

            return radius;
        }

        public void SetRadius(double r)
        {
            if (radius < 0)
                throw new ArgumentException("Radius of a circle should be positive number");
            radius = r;
        }

        public override double Perimeter()
        {
            return 2 * 3.14 * radius;
        }

        public override double Area()
        {
            return 3.14 * radius * radius;
        }

        public override string ToString()
        {
            if (name != null)
                return name;
            else
                return "circle";
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine("Size of {0} side is {1}", this.ToString(), radius);
        }
    }
}
