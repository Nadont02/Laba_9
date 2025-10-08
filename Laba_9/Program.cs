using MyClass;
using Newtonsoft.Json;
using HtmlAgilityPack;
namespace Laba_9
{
    internal class Program
    {
        public delegate void MassageHandler(string text);
        public delegate void NumberHanler(int number);
        static async Task Main() 
        {
            //Player player = new Player();
            //player.OnDeath += PlayerDie;
            //player.OnDeath += ShowGame;
            //player.TakeDamage(100);
            //MassageHandler handler = ShowMessage;
            //handler("Hello");
            //NumberHanler hanler2 = Double;
            //hanler2 += Square;
            //hanler2(15);
            //static void Double(int num)
            //{
            //    Console.WriteLine($"Удвоено: {num * 2}");
            //}
            //static void Square(int num)
            //{
            //    Console.WriteLine($"Квадрат: {num * num}");
            //}


            //int? number = null;
            //Console.WriteLine(number);
            //number = 10;
            //Console.WriteLine(number);
            //string? name = null;
            //Console.WriteLine(name?.Length);
            //string? name2 = null;
            //string rezult = name ?? "Default";
            //Console.WriteLine(rezult);
            //Console.Write("Введите URL");
            //string? url = Console.ReadLine();
            //if (!string.IsNullOrWhiteSpace(url)) {
            //    try
            //    {
            //        HttpClient client = new HttpClient();
            //        string html = await client.GetStringAsync(url);
            //        HtmlDocument doc = new();
            //        doc.LoadHtml (html);
            //        var titleNode = doc.DocumentNode.SelectSingleNode("//title");
            //        if (titleNode != null)
            //        {
            //            Console.WriteLine(titleNode.InnerText);
            //        }
            //        else {
            //            Console.WriteLine("Заголовок страницы не найден");
            //        }
            //    }
            //    catch (Exception ex) { 
            //        Console.WriteLine(ex.Message);
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("URL - отсутствует");
            //}
            //Person1 person = new("Denis");
            //Fruit apple = new() { Name = "Apple", Quantity = 5 };
            //string json = JsonConvert.SerializeObject(apple);
            //Console.WriteLine(json);
            //var deserialized = JsonConvert.DeserializeObject<Fruit>(json);
            //Console.WriteLine($"{deserialized.Name},{deserialized.Quantity}");
        }
        static void ShowGame()
        {
            Console.WriteLine("GameOver");
        }
        static void PlayerDie()
        {
            Console.WriteLine("Враги выйграли!!!!!!!!!");
        }
        //static void ShowMessage(string message)
        //{
        //    Console.WriteLine($"Message:{message}");
        //}
    }
    //public class Fruit
    //{
    //    public string Name { get; set; }
    //    public int Quantity { get; set; }
    //}
}
