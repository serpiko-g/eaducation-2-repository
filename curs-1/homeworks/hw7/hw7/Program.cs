

////// задание 1
var m1 = new Movie();
var m2 = new Movie("Матрица");
var m3 = new Movie("Начало", "Фантастика", 9);
m1.PrintInfo();
m2.PrintInfo();
m3.PrintInfo();
Thread.Sleep(1000);
Console.Clear();



/// тесты 2 задания 
var kettle = new Ketile();
kettle.Name = "Redmond";
kettle.TurnOn();
kettle.Boil();


var toast = new Toaster();
toast.Name = "Philips";
toast.TurnOn();
toast.Toast();


class Movie
{
    public string Title {  get; set; }
    public string Genre { get; set; }
    public int Rating { get; set; }
    public Movie(string title, string genre, int rating)
    {
        Title = title;
        Genre = genre;
        Rating = rating;
    }


    public Movie(string title)  : this(title, "Неизвестен", 0)
    {
        

    }
    public Movie() : this("Без названия", "Неизвестен", 0)
    {

    }


    public void PrintInfo()
    {
        Console.WriteLine($"Название:{Title} Жанр:{Genre} Рейтинг:{Rating}");
    }

}

/// классы второго задания        
class Devies
{
    public string Name { get; set; }
    public void TurnOn()
    {
        Console.WriteLine("Устройство включено");
    }
    // 3 задание
    public virtual void Beep()
    {
        Console.WriteLine("Устройство подает сигнал");
    }

}
class Ketile : Devies
{
  public void Boil()
    {
        Console.WriteLine("Чайник кипятит воду");
    }
    public override void Beep()
    {
        Console.WriteLine("Чайник пикнул: пи-пи!");
    }
}

class Toaster : Devies
{
 public void Toast()
    {
        Console.WriteLine("Тостер поджаривает хлеб");
    }
    public override void Beep()
    {
        Console.WriteLine("Тостер пикнул: динь!");
    }
}