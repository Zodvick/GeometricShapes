namespace CircleFigure;

public class Circle
{
    private double _circumference; //Length of a circle

    public double GetRadius(double circumference)
    {
        _circumference = circumference;
        return  _circumference / (2 * Math.PI);
    }

    public double GetArea(double circumference)
    {
        _circumference = circumference;
        return  (_circumference * _circumference) / 4 * Math.PI;
    }

    public double GetPerimeter(double circumference)
    {
        _circumference = circumference;
        return _circumference;
    }
}