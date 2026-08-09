namespace CSharp.Activity.Polymorphism
{
    public abstract class Shape
    {
        public double Area { get; protected set; }
        public double Perimeter { get; protected set; }
        public abstract void CalculateArea();

        public abstract void CalculatePerimeter();
    }
}
