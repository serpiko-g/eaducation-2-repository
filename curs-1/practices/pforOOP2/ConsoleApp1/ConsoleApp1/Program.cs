

Transport[] transports =
    [
      new Transport("Велик"),
      new Car("Нива"),
      new Plane("ИЛ - 6"),
      new Bloat("Катер"),
    ];
foreach (var transport in transports)
{
    transport.Move();
}

Shape[] shapes =
    [
      new Circle(2),
      new Square(5),
      new Rectangle(6, 7)
    ];
  foreach (var shape in shapes)
{
    Console.WriteLine(shape.GetArea());
}  

public class Animal
{
    public virtual void Speak()
    {
        Console.WriteLine("Животное издает звук");
    }
}

public class Dog : Animal 
{

    public override void Speak() {
        Console.WriteLine("Собака говорит: гав гав"); }

}

public class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Кошка говорит: Мяу!"); 
    }
}

 public class Cow : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Корова говорит: Муу!"); 
    }
}


public class Transport
{
    public string Model { get; set; }

    public Transport(string model)
    {
        Model = model;
    }

    

    public virtual void Move()
    {
        Console.WriteLine($"{Model}: транспорт движется ");
    }
}

public class Car : Transport
{
    public Car(string model) : base(model)
    {
        Model = model;
    }

    public override void Move()
    {
        base.Move();
        Console.WriteLine("Машина едет по дороге");
    }
}
public  class Bloat : Transport
{
    public Bloat(string model) : base(model)
    {
        Model = model;
    }
    public override void Move()
    {
        Console.WriteLine("Лодка плывет по реке");
    }
}
public class Plane : Transport
{

    public Plane(string model) : base(model)
    {
        Model = model;
    }
    public override void Move()
    {
        Console.WriteLine("Самолет летит в небе"); 
    }
}
public abstract class Shape
{
       public abstract double GetArea();
}

public class Circle : Shape
{
    public int Radius { get; set; }

    public Circle(int radius)
    {
        Radius = radius;
    }

    public override double GetArea()
    {
      return Math.PI * Radius * Radius; 
    } 
}

public class Square : Shape
{
    public    int Side { get; set; 
    }

    public Square(int side)
    {
        Side = side;
    }

    public override double GetArea()
    {
        return Side * Side;
    }
}

public class Rectangle : Shape
{
    public int Width { get; set; }

    public Rectangle(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public int Height { get; set; }

    public override double GetArea()
    {
        return Width * Height;
    }
}