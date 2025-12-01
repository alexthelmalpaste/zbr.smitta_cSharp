using System;

class Piesa : IDisposable
{
    public string Nazva { get; set; }
    public string Avtor { get; set; }
    public string Zhanr { get; set; }
    public int Rik { get; set; }

    public Piesa(string nazva, string avtor, string zhanr, int rik)
    {
        Nazva = nazva;
        Avtor = avtor;
        Zhanr = zhanr;
        Rik = rik;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"П'єса: {Nazva}, Автор: {Avtor}, Жанр: {Zhanr}, Рік: {Rik}");
    }

    public void Dispose()
    {
        Console.WriteLine($"Ресурси п'єси \"{Nazva}\" звільнено.");
    }

    ~Piesa()
    {
        Console.WriteLine($"Об'єкт П'єса \"{Nazva}\" знищено.");
    }
}

class Magazin : IDisposable
{
    public string Nazva { get; set; }
    public string Adresa { get; set; }
    public string Typ { get; set; }

    public Magazin(string nazva, string adresa, string typ)
    {
        Nazva = nazva;
        Adresa = adresa;
        Typ = typ;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Магазин: {Nazva}, Адреса: {Adresa}, Тип: {Typ}");
    }

    public void Dispose()
    {
        Console.WriteLine($"Ресурси магазину \"{Nazva}\" звільнено.");
    }

    ~Magazin()
    {
        Console.WriteLine($"Об'єкт Магазин \"{Nazva}\" знищено.");
    }
}

class Program
{
    static void Main()
    {
        // Тестування класу П'єса
        using (Piesa piesa = new Piesa("Лісова пісня", "Леся Українка", "Драма-феєрія", 1911))
        {
            piesa.ShowInfo();
        } // Dispose викликається автоматично, а після завершення програми — деструктор

        Console.WriteLine();

        // Тестування класу Магазин
        using (Magazin magazin = new Magazin("АТБ", "вул. Дерибасівська, 10", "продовольчий"))
        {
            magazin.ShowInfo();
        } // Dispose викликається автоматично, а після завершення програми — деструктор
    }
}
