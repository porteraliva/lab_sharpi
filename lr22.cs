using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace LR20
{
    [Serializable]
    class Message
    {
        [JsonPropertyName("number")]
        public string text { get; set; }
    }
    class Program
    {
        static async Task Main(string[] args)
        {
            string file = "text.json";
            // сохранение данных
            using (FileStream fs = new FileStream("text.json", FileMode.OpenOrCreate))
            {
                Message message = new Message() { text = "text" };
                await JsonSerializer.SerializeAsync<Message>(fs, message);
                Console.WriteLine("Data was successfully written to the file\n");
            }

            // чтение данных
            using (FileStream fs = new FileStream("text.json", FileMode.OpenOrCreate))
            {
                Message mes = await JsonSerializer.DeserializeAsync<Message>(fs);
                Console.WriteLine($"Data successfully read from text.json file");
                Console.WriteLine(mes.text);
            }
        }
    }
}

