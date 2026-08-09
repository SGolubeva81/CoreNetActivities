namespace CSharp.Activity.Polymorphism
{
    public class Rectangle : Shape, IPrintable
    {
        public double Length { get; protected set; }
        public double Width { get; protected set; }

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;

            if (width < 0 || length < 0) { 
                throw new ArgumentException();
            }
        }
        public override void CalculateArea()
        {
            Area = Length * Width;
        }

        public override void CalculatePerimeter()
        {
            Perimeter = 2 * (Length + Width);
        }

        public void Print()
        {
            Console.WriteLine($"Rectangle: Length = {Length}, Width = {Width}, Area = {Area}");
        }
    }
}
