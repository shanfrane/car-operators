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
}