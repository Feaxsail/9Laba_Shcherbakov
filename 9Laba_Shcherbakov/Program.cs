using Myclass;
using Newtonsoft.Json;
using HtmlAgilityPack;
using System.ComponentModel.Design;
namespace _9Laba_Shcherbakov

{
    internal class Program
    {
        static async Task Main()
        {
            Console.WriteLine("Введите  URL сайта: ");
            string? url = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(url))
            {
                try
                {
                    HttpClient client = new();
                    string html = await client.GetStringAsync(url);
                    HtmlDocument document = new();
                    document.LoadHtml(html);
                    var title = document.DocumentNode.SelectSingleNode("//title");
                    if (title != null)
                    {
                        Console.WriteLine(title.InnerText);
                    }
                    else
                    {
                        Console.WriteLine("Заголовок не найден");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.WriteLine("URL не может быть пустым!");



                //Fruit apple = new() { Name = "Яблоко", Quantity = 5 };
                //string json = JsonConvert.SerializeObject(apple);
                //Console.WriteLine(json);
                //var deserialized = JsonConvert.DeserializeObject<Fruit>(json);
                //Console.WriteLine($"{deserialized.Name} and {deserialized.Quantity}");
            }
        }
        public class Fruit
        {
            public string Name { get; set; }
            public int Quantity { get; set; }
        }
    }
}

