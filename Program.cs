using System.Text;
var car1 = new Car("Fiat", 100);
var car2 = new Car("Opel", 180);

Console.WriteLine($"Samochod 1 : {car1.Brand}, predkosc {car1.Speed}");
Console.WriteLine($"Samochod 2 : {car2.Brand}, predkosc {car2.Speed}");
Console.WriteLine();

var plus = car1 + car2;
var minus = car1 - car2;
var mul = car1 * car2;
var div = car1 / car2;

Console.WriteLine($"Nowy samochod + : {plus.Brand}, predkosc {plus.Speed}");
Console.WriteLine($"Nowy samochod - : {minus.Brand}, predkosc {minus.Speed}");
Console.WriteLine($"Nowy samochod * : {mul.Brand}, predkosc {mul.Speed}");
Console.WriteLine($"Nowy samochod / : {div.Brand}, predkosc {div.Speed}");