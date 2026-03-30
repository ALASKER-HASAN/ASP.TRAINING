class Car
{
    public string Brand;
    public string Name;
    public int Model;

    public Car()
    {
        Brand="";
        Name="";
        Model=0;
    }
    public Car(string Brand, string Name ,int Model)
    {
        this.Brand = Brand;
        this.Name = Name;
        this.Model = Model;
    }

         public void getCar()
    {
        Console.WriteLine($"This car is {Brand} {Name} {Model}");
    }
}

class Program
{
    static void Main()
    {
        Car car1 = new Car("Ford", "Escape", 2012);
        Car car2 = new Car();

        car1.getCar();
        car2.getCar();

        Console.WriteLine("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        if (age < 18)
        {
            Console.WriteLine("Your too young!");
            return;
        }
        Console.WriteLine("Access granted");
    }
}