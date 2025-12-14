using System;


namespace geometricShapes
{
    class Square : Shape, IRotate
    {
        public double side { get; set; }

        public Square(string name, double side) : base(name)
        {
            if (side < 0)
                throw new ArgumentException("Side of a square should be positive number");
            this.side = side;
        }

        public Square()
        {

        }

        public Square(double side)
        {
            if (side < 0)
                throw new ArgumentException("Side of square should be positive number");
            this.side = side;
        }

        public double GetSide()
        {
            return side;
        }

        public void SetSide(double a)
        {
            if (side < 0)
                throw new ArgumentException("Side of square should be positive number");
            side = a;
        }

        public override double Perimeter()
        {
            return 4 * side;
        }

        public override double Area()
        {
            return side * side;
        }

        public override string ToString()
        {
            if (name != null)
                return name;
            else
                return "square";
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine("Size of {0} side is {1}", this.ToString(), side);
        }

        public void Rotate(double angle)
        {
            Console.WriteLine("Figure {0} is rotated on {1}", this.ToString(), angle);
        }
    }
}
