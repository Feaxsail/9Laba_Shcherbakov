using HtmlAgilityPack;

static async Task Main()
{
    HtmlWeb web = new HtmlWeb();
    HtmlDocument doc = await web.LoadFromWebAsync("https://example.com");

    var titleNode = doc.DocumentNode.SelectSingleNode("//title");
    if (titleNode != null)
    {
        Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
    }
}