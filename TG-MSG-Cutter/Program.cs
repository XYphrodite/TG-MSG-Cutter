using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

class Program
{
    static void Main()
    {
        // Читаем JSON из файла
        string json = File.ReadAllText("result.json");

        // Парсим JSON как объект
        JsonNode root = JsonNode.Parse(json);

        // Достаём массив сообщений
        JsonArray messages = root["messages"].AsArray();

        using (StreamWriter writer = new StreamWriter("messages.txt"))
        {
            foreach (var message in messages)
            {
                string from = message["from"]?.ToString() ?? "Неизвестно";
                var textNode = message["text"];
                string text = "";

                if (textNode is JsonArray arr)
                {
                    // Склеиваем все элементы массива
                    foreach (var t in arr)
                        text += t.ToString();
                }
                else if (textNode != null)
                {
                    text = textNode.ToString();
                }

                // Пропускаем пустые сообщения
                if (!string.IsNullOrWhiteSpace(text))
                    writer.WriteLine($"{from}: {text}");
            }
        }

        Console.WriteLine("Текстовые сообщения сохранены в messages.txt");
    }
}
