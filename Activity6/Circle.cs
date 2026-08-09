namespace CSharp.Activity.Polymorphism
{
    public class Circle : Shape, IPrintable
    {
        public double Radius { get; protected set; }

        public Circle(double radius)
        {
            Radius = radius;

            if (radius < 0)
            {
                throw new ArgumentException();
            }
        }

        public override void CalculateArea()
        {
            Area = Math.PI * Radius * Radius;
        }
        
        public override void CalculatePerimeter()
        {
            Perimeter = 2 * Math.PI * Radius;
        }

        public void Print()
        {
            Console.WriteLine($"Circle: Radius = {Radius}, Area = {Area}, Perimeter = {Perimeter}");
        }
    }
}
