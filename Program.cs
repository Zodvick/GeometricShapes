using System.Globalization;

namespace CircleFigure
{
    class Program
    {
        static void Main(string[] args)
        {
            Circle circle = new Circle();
            Console.WriteLine("Enter the circumference:");
            string lenght = Console.ReadLine();
            double circumference = double.Parse(lenght);
            double perimeter = circle.GetPerimeter(circumference);
            Console.WriteLine($"Perimeter:  {perimeter}см");
            double area = circle.GetArea(circumference);
            Console.WriteLine($"Area: {area}см");
            double radius = circle.GetRadius(circumference);
            Console.WriteLine($"Radius:  {radius}см");
        }
    }
};