namespace MyApp;

public class MathHelper
{
    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException();

        return a / b;
    }
}