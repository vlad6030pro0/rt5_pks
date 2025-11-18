using rt5;
using System.Security.Cryptography.X509Certificates;

internal class Program
{
    public static List<Storage> storages = new List<Storage>()
    {
        new Storage
        {
            Id = 0,
            Capacity = 100,
            Type = "Сортировочный",
            Address = "Veremneka",
            Products = new Product[15]


        }
    };
    private static void Main(string[] args)
    {
        //Поставка - массив Product
        Product[] supply = new Product[]
        {
            new Product{
                Id = 0,
                ProviderId = 0,
                Title = "Макароны",
                UnitCapacity = 10,
                UnitPrice = 70,
                ExpirationDate = 45
                },
            new Product
            {
                Id = 1,
                ProviderId = 1,
                Title = "Молоко",
                UnitCapacity = 5,
                UnitPrice = 150,
                ExpirationDate = 7
            },
            new Product
            {
                Id = 2,
                ProviderId = 2,
                Title = "Огурцы",
                UnitCapacity = 7,
                UnitPrice = 340,
                ExpirationDate = 23
            }
        };
    }
    public static void Sortirovka(Product[]supply)
    {
        int count = 0;
        foreach (Product prod in supply)
        {
            if (prod.ExpirationDate >= 30)
            {
                count++;
            }
        }
        
        if (count == supply.Length)
        {
            //сортировка <3
        }

    } 
}