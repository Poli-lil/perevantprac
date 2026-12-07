using System;

//Task1
//class Employee
//{
//    public double Salary { get; set; }
//    public Employee(double salary)
//    {
//        Salary = salary;
//    }
//    public static Employee operator +(Employee emp, double amount)
//    {
//        return new Employee(emp.Salary + amount);
//    }
//    public static Employee operator -(Employee emp, double amount)
//    {
//        return new Employee(emp.Salary - amount);
//    }
//    public static bool operator ==(Employee a, Employee b)
//    {
//        return a.Salary == b.Salary;
//    }
//    public static bool operator !=(Employee a, Employee b)
//    {
//        return !(a == b);
//    }
//    public static bool operator >(Employee a, Employee b)
//    {
//        return a.Salary > b.Salary;
//    }
//    public static bool operator <(Employee a, Employee b)
//    {
//        return a.Salary < b.Salary;
//    }
//    public override bool Equals(object obj)
//    {
//        return obj is Employee emp && Salary == emp.Salary;
//    }
//    public override int GetHashCode()
//    {
//        return Salary.GetHashCode();
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Employee emp1 = new Employee(10000);
//        Employee emp2 = new Employee(12000);
//        emp1 = emp1 + 2000;
//        emp2 = emp2 - 1000;
//        Console.WriteLine("Зарплата 1: " + emp1.Salary);
//        Console.WriteLine("Зарплата 2: " + emp2.Salary);
//        Console.WriteLine("Равны: " + (emp1 == emp2));
//        Console.WriteLine("Первая больше: " + (emp1 > emp2));
//        Console.WriteLine("Не равны: " + (emp1 != emp2));
//    }
//}

//Task2
//class Matrix
//{
//    private double[,] data;
//    public int Rows { get; }
//    public int Columns { get; }
//    public Matrix(int rows, int columns)
//    {
//        Rows = rows;
//        Columns = columns;
//        data = new double[rows, columns];
//    }
//    public double this[int i, int j]
//    {
//        get { return data[i, j]; }
//        set { data[i, j] = value; }
//    }
//    public static Matrix operator +(Matrix a, Matrix b)
//    {
//        if (a.Rows != b.Rows || a.Columns != b.Columns)
//            throw new Exception("Размеры матриц не совпадают!");
//        Matrix result = new Matrix(a.Rows, a.Columns);
//        for (int i = 0; i < a.Rows; i++)
//            for (int j = 0; j < a.Columns; j++)
//                result[i, j] = a[i, j] + b[i, j];
//        return result;
//    }
//    public static Matrix operator -(Matrix a, Matrix b)
//    {
//        if (a.Rows != b.Rows || a.Columns != b.Columns)
//            throw new Exception("Размеры матриц не совпадают!");
//        Matrix result = new Matrix(a.Rows, a.Columns);
//        for (int i = 0; i < a.Rows; i++)
//            for (int j = 0; j < a.Columns; j++)
//                result[i, j] = a[i, j] - b[i, j];
//        return result;
//    }
//    public static Matrix operator *(Matrix a, Matrix b)
//    {
//        if (a.Columns != b.Rows)
//            throw new Exception("Умножение невозможно!");
//        Matrix result = new Matrix(a.Rows, b.Columns);
//        for (int i = 0; i < a.Rows; i++)
//            for (int j = 0; j < b.Columns; j++)
//                for (int k = 0; k < a.Columns; k++)
//                    result[i, j] += a[i, k] * b[k, j];

//        return result;
//    }
//    public static Matrix operator *(Matrix a, double number)
//    {
//        Matrix result = new Matrix(a.Rows, a.Columns);
//        for (int i = 0; i < a.Rows; i++)
//            for (int j = 0; j < a.Columns; j++)
//                result[i, j] = a[i, j] * number;
//        return result;
//    }
//    public static bool operator ==(Matrix a, Matrix b)
//    {
//        if (ReferenceEquals(a, b)) return true;
//        if (a is null || b is null) return false;
//        if (a.Rows != b.Rows || a.Columns != b.Columns)
//            return false;
//        for (int i = 0; i < a.Rows; i++)
//            for (int j = 0; j < a.Columns; j++)
//                if (a[i, j] != b[i, j])
//                    return false;
//        return true;
//    }
//    public static bool operator !=(Matrix a, Matrix b)
//    {
//        return !(a == b);
//    }
//    public override bool Equals(object obj)
//    {
//        return obj is Matrix matrix && this == matrix;
//    }
//    public override int GetHashCode()
//    {
//        return HashCode.Combine(Rows, Columns);
//    }
//    public void Print()
//    {
//        for (int i = 0; i < Rows; i++)
//        {
//            for (int j = 0; j < Columns; j++)
//                Console.Write(data[i, j] + " ");
//            Console.WriteLine();
//        }
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Matrix a = new Matrix(2, 2);
//        Matrix b = new Matrix(2, 2);
//        a[0, 0] = 1;
//        a[0, 1] = 2;
//        a[1, 0] = 3;
//        a[1, 1] = 4;
//        b[0, 0] = 5;
//        b[0, 1] = 6;
//        b[1, 0] = 7;
//        b[1, 1] = 8;
//        Console.WriteLine("Сложение:");
//        (a + b).Print();
//        Console.WriteLine("Вычитание:");
//        (a - b).Print();
//        Console.WriteLine("Умножение матриц:");
//        (a * b).Print();
//        Console.WriteLine("Умножение на число:");
//        (a * 2).Print();
//        Console.WriteLine("Матрицы равны: " + (a == b));
//    }
//}

//Task3
//class City
//{
//    public int Population { get; set; }
//    public City(int population)
//    {
//        Population = population;
//    }
//    public static City operator +(City city, int amount)
//    {
//        return new City(city.Population + amount);
//    }
//    public static City operator -(City city, int amount)
//    {
//        return new City(city.Population - amount);
//    }
//    public static bool operator ==(City a, City b)
//    {
//        return a.Population == b.Population;
//    }
//    public static bool operator !=(City a, City b)
//    {
//        return !(a == b);
//    }
//    public static bool operator >(City a, City b)
//    {
//        return a.Population > b.Population;
//    }
//    public static bool operator <(City a, City b)
//    {
//        return a.Population < b.Population;
//    }
//    public override bool Equals(object obj)
//    {
//        return obj is City city && Population == city.Population;
//    }
//    public override int GetHashCode()
//    {
//        return Population.GetHashCode();
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        City city1 = new City(1000000);
//        City city2 = new City(500000);
//        city1 = city1 + 200000;
//        city2 = city2 - 100000;
//        Console.WriteLine("Население первого города: " + city1.Population);
//        Console.WriteLine("Население второго города: " + city2.Population);
//        Console.WriteLine("Первый город больше: " + (city1 > city2));
//        Console.WriteLine("Города равны: " + (city1 == city2));
//    }
//}


//Task4
//class CreditCard
//{
//    public double Balance { get; set; }
//    public int CVC { get; set; }
//    public CreditCard(double balance, int cvc)
//    {
//        Balance = balance;
//        CVC = cvc;
//    }
//    public static CreditCard operator +(CreditCard card, double amount)
//    {
//        return new CreditCard(card.Balance + amount, card.CVC);
//    }
//    public static CreditCard operator -(CreditCard card, double amount)
//    {
//        return new CreditCard(card.Balance - amount, card.CVC);
//    }
//    public static bool operator ==(CreditCard a, CreditCard b)
//    {
//        return a.CVC == b.CVC;
//    }
//    public static bool operator !=(CreditCard a, CreditCard b)
//    {
//        return !(a == b);
//    }
//    public static bool operator >(CreditCard a, CreditCard b)
//    {
//        return a.Balance > b.Balance;
//    }
//    public static bool operator <(CreditCard a, CreditCard b)
//    {
//        return a.Balance < b.Balance;
//    }
//    public override bool Equals(object obj)
//    {
//        return obj is CreditCard card && CVC == card.CVC;
//    }
//    public override int GetHashCode()
//    {
//        return CVC.GetHashCode();
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        CreditCard card1 = new CreditCard(5000, 123);
//        CreditCard card2 = new CreditCard(3000, 456);
//        card1 = card1 + 1000;
//        card2 = card2 - 500;
//        Console.WriteLine("Баланс первой карты: " + card1.Balance);
//        Console.WriteLine("Баланс второй карты: " + card2.Balance);
//        Console.WriteLine("CVC одинаковые: " + (card1 == card2));
//        Console.WriteLine("Первый баланс больше: " + (card1 > card2));
//    }
//}

//Task5
//class Currency
//{
//    public string Name { get; set; }
//    public double ExchangeRate { get; set; }
//    public Currency(string name, double rate)
//    {
//        Name = name;
//        ExchangeRate = rate;
//    }
//    public static implicit operator Currency(double usd)
//    {
//        return new Currency("USD", 1);
//    }
//    public static explicit operator double(Currency currency)
//    {
//        return currency.ExchangeRate;
//    }
//    public double ConvertTo(Currency target)
//    {
//        return ExchangeRate / target.ExchangeRate;
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Currency usd = new Currency("USD", 1);
//        Currency eur = new Currency("EUR", 1.08);
//        Currency gbp = new Currency("GBP", 1.27);
//        double value = (double)eur;
//        Console.WriteLine("Курс EUR: " + value);
//        Currency dollar = 100.0;
//        Console.WriteLine("Валюта: " + dollar.Name);
//        double result = eur.ConvertTo(usd);
//        Console.WriteLine("1 EUR в USD: " + result);
//    }
//}

//Task6
class Player
{
    public string Name { get; set; }
    private int score;
    public int Score
    {
        get { return score; }
        set
        {
            score = value;
            Level = score / 100 + 1;
        }
    }
    public int Level { get; private set; }
    public Player(string name, int score)
    {
        Name = name;
        Score = score;
    }
}
class Program
{
    static void Main()
    {
        Player player = new Player("Alex", 50);
        Console.WriteLine("Имя: " + player.Name);
        Console.WriteLine("Очки: " + player.Score);
        Console.WriteLine("Уровень: " + player.Level);
        player.Score = 250;
        Console.WriteLine("\nПосле получения очков:");
        Console.WriteLine("Имя: " + player.Name);
        Console.WriteLine("Очки: " + player.Score);
        Console.WriteLine("Уровень: " + player.Level);
    }
}