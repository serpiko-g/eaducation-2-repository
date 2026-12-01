//Инкапсуляция
User user = new User(12, "1A!45678");


Console.WriteLine(user.Age);

Animal animal = new Animal();
Console.WriteLine(animal.Eat());

Dog dog = new Dog();
Console.WriteLine(dog.Run());

class User
{
    private int age;
    private string password;

    public int Age
    {
        get => age;
        set => age = value < 0 ? 0 : value;
    }
    public int Id { get; }

    public User(int age, string password)
    {
        Id = new Random().Next();
        Age = age;
        Password = password;
    }

    public string Password
    {
        set
        {
            bool isContainsDigit = false;
            bool isContainsLetter = false;
            bool isContainsSpecSymbol = false;
            bool isCorrectLength = false;

            if (value.Length >= 8)
                isCorrectLength = true;

            foreach (char c in value)
            {
                if (char.IsDigit(c))
                    isContainsDigit = true;
                if (char.IsLetter(c))
                    isContainsLetter = true;
                if (!char.IsDigit(c) && !char.IsLetter(c))
                    isContainsSpecSymbol = true;
            }

            if (!isContainsDigit
            || !isContainsLetter
            || !isContainsSpecSymbol
            || !isCorrectLength)
                throw new Exception("Пароль некорректный");
            password = value;
        }
    }
    public string NickName { get; set; }
}


class Person
{
    private string name;
    private int age;

    public int Age
    {
        get => age; set
        {
            if (value < 0)
            {
                age = 0;
            }
            else 
                age = value;
        }
    }

    public string Name { get => name; set 
        {
            if (!string.IsNullOrEmpty(name)) 
            {
                name = "Не задано";
            }
        
        } }
}


class BAnkAccount
{
    private decimal balans;

    

    public decimal Deposit(decimal amnout)
    {
        return balans += amnout; 
    }

    public decimal WithDraw(decimal amount)
    {
        if ((amount < balans)) 
         {
            balans = balans;
        }
        else
            balans -= amount;

        return balans;
    }
        
        
        
}

class Thermometer
{
    private int temperaturaCelsia;
    

    public int TemperaturaCelsia { get => temperaturaCelsia; set 
        {
           if(value < - 273)
            {
                temperaturaCelsia = 0;
            }
           else 
                temperaturaCelsia = value;
        } }

    public float TemperaturaFarengeit
    {
        get
        {
            return (temperaturaCelsia * 9 / 5) + 32;
        }
    }
}


class Animal
{
    protected int energy = 100;
    
    public int Eat()
    {
        return energy += 10;
    }

}

class Dog : Animal
{
    public int Run()
    {
        return energy -= 20;
    }
}