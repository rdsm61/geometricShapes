using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geometricShapes
{
    abstract class Shape
    {
        protected string name;

        public Shape(string name = "nameless")
        {
            this.name = name;
        }

        public Shape()
        {

        }

        abstract public double Perimeter();

        abstract public double Area();

        public virtual void Show()
        {
            Console.WriteLine("Figure {0}", name);
        }
    }
}
