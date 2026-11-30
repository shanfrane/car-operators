using System.Text;
public class Car
{
    public string Brand { get; set; }
    public double Speed { get; set; }

    public Car(string brand, double speed)
    {
        Brand = brand;
        Speed = speed;
    }
        public static Car operator +(Car a, Car b) =>
        new Car((a.Brand + b.Brand).ToUpper(), a.Speed + b.Speed);

    public static Car operator -(Car a, Car b) =>
        new Car((a.Brand + b.Brand).ToLower(), a.Speed - b.Speed);
    private static readonly Random Rng = new();

    public static Car operator *(Car a, Car b) =>
        new Car(RandomBrand(10), a.Speed * b.Speed);

    public static Car operator /(Car a, Car b)
    {
        if (b.Speed == 0)
            throw new DivideByZeroException("Prędkość drugiego samochodu nie może być 0.");
        return new Car(RandomBrand(10), a.Speed / b.Speed);
    }

    private static string RandomBrand(int length)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < length; i++)
            sb.Append((char)Rng.Next('A', 'Z' + 1));
        return sb.ToString();
    }}