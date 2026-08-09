using CSharp.Activity.Polymorphism;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Buffers;

namespace Activity6.Tests
{
    [TestClass]
    public class ShapeTests
    {
        // Rectangle tests

        [TestMethod]
        public void Rectangle_Creation_SetsLengthAndWidth()
        {
            Rectangle rectangle = new Rectangle(10, 5);

            Assert.AreEqual(10, rectangle.Length);
            Assert.AreEqual(5, rectangle.Width);
        }

        [TestMethod]
        public void Rectangle_CalculateArea_ReturnsCorrectArea()
        {
            Rectangle rectangle = new Rectangle(10, 5);

            rectangle.CalculateArea();

            Assert.AreEqual(50, rectangle.Area);
        }

        [TestMethod]
        public void Rectangle_CalculatePerimeter_ReturnsCorrectPerimeter()
        {
            Rectangle rectangle = new Rectangle(10, 5);

            rectangle.CalculatePerimeter();

            Assert.AreEqual(30, rectangle.Perimeter);
        }

        [TestMethod]
        public void Rectangle_ZeroLength_HasZeroArea()
        {
            Rectangle rectangle = new Rectangle(0, 5);

            rectangle.CalculateArea();

            Assert.AreEqual(0, rectangle.Area);
        }

        [TestMethod]
        public void Rectangle_ZeroWidth_HasZeroArea()
        {
            Rectangle rectangle = new Rectangle(10, 0);

            rectangle.CalculateArea();

            Assert.AreEqual(0, rectangle.Area);
        }

        [TestMethod]
        public void Rectangle_ZeroDimensions_HasZeroPerimeter()
        {
            Rectangle rectangle = new Rectangle(0, 0);

            rectangle.CalculatePerimeter();

            Assert.AreEqual(0, rectangle.Perimeter);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Rectangle_NegativeLength_ThrowsException()
        {
            new Rectangle(-10, 5);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Rectangle_NegativeWidth_ThrowsException()
        {
            new Rectangle(10, -5);
        }


        // Circle tests

        [TestMethod]
        public void Circle_Creation_SetsRadius()
        {
            Circle circle = new Circle(5);

            Assert.AreEqual(5, circle.Radius);
        }

        [TestMethod]
        public void Circle_CalculateArea_ReturnsCorrectArea()
        {
            Circle circle = new Circle(5);

            circle.CalculateArea();

            Assert.AreEqual(Math.PI * 25, circle.Area, 0.000001);
        }

        [TestMethod]
        public void Circle_CalculatePerimeter_ReturnsCorrectPerimeter()
        {
            Circle circle = new Circle(5);

            circle.CalculatePerimeter();

            Assert.AreEqual(2 * Math.PI * 5, circle.Perimeter, 0.000001);
        }

        [TestMethod]
        public void Circle_ZeroRadius_HasZeroArea()
        {
            Circle circle = new Circle(0);

            circle.CalculateArea();

            Assert.AreEqual(0, circle.Area);
        }

        [TestMethod]
        public void Circle_ZeroRadius_HasZeroPerimeter()
        {
            Circle circle = new Circle(0);

            circle.CalculatePerimeter();

            Assert.AreEqual(0, circle.Perimeter);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Circle_NegativeRadius_ThrowsException()
        {
            new Circle(-5);
        }


        // Polymorphism tests

        [TestMethod]
        public void Rectangle_CanBeStoredAsShape()
        {
            Shape shape = new Rectangle(10, 5);

            shape.CalculateArea();

            Assert.AreEqual(50, shape.Area);
        }

        [TestMethod]
        public void Circle_CanBeStoredAsShape()
        {
            Shape shape = new Circle(5);

            shape.CalculateArea();

            Assert.AreEqual(Math.PI * 25, shape.Area, 0.000001);
        }

        [TestMethod]
        public void Rectangle_PolymorphicMethods_CalculateCorrectValues()
        {
            Shape shape = new Rectangle(10, 5);

            shape.CalculateArea();
            shape.CalculatePerimeter();

            Assert.AreEqual(50, shape.Area);
            Assert.AreEqual(30, shape.Perimeter);
        }

        [TestMethod]
        public void Circle_PolymorphicMethods_CalculateCorrectValues()
        {
            Shape shape = new Circle(5);

            shape.CalculateArea();
            shape.CalculatePerimeter();

            Assert.AreEqual(Math.PI * 25, shape.Area, 0.000001);
            Assert.AreEqual(2 * Math.PI * 5, shape.Perimeter, 0.000001);
        }


        // Interface tests

        [TestMethod]
        public void Rectangle_ImplementsIPrintable()
        {
            Rectangle rectangle = new Rectangle(10, 5);

            Assert.IsInstanceOfType(rectangle, typeof(IPrintable));
        }

        [TestMethod]
        public void Circle_ImplementsIPrintable()
        {
            Circle circle = new Circle(5);

            Assert.IsInstanceOfType(circle, typeof(IPrintable));
        }
    }
}