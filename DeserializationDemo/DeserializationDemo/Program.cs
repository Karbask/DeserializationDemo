using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization.DataContracts;
using System.Xml.Serialization;
using System.Text.Json;

public class Program
{
    public class Person
    {
        public string UserName { get; set; }
        public int UserAge { get; set; }
    }

    public static void Main(string[] args)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

    // Binary serialization
        using (var fs = new FileStream("person.dat", FileMode.Create))
        using (var writer = new BinaryWriter(fs))
        {
            writer.Write(samplePerson.UserName);
            writer.Write(samplePerson.UserAge);
        }
        Console.WriteLine("Binary serialization complete.");

        using(var fs = new FileStream("person.dat", FileMode.Open))
        
        using(var reader = new BinaryReader(fs))
        {
            var deserializadPerson = new Person
            {
                UserName = reader.ReadString(), // Read the string first, then read the integer
                UserAge = reader.ReadInt32() // Read the integer after reading the string
            };

            stopwatch.Stop();
            Console.WriteLine($"Binary deserialization - UserName: {deserializadPerson.UserName}, UserAge: {deserializadPerson.UserAge}, Time taken: {stopwatch.ElapsedMilliseconds} ms");
            Console.WriteLine($"Binary deserialization time: {stopwatch.ElapsedMilliseconds} ms");
        }

        var xmlData = "<Person><UserName>JohnDoe</UserName><UserAge>30</UserAge></Person>";
        var xmlSerializer = new XmlSerializer(typeof(Person));

        Stopwatch xmlStopwatch = Stopwatch.StartNew();
        using (var stringReader = new StringReader(xmlData)) // Use StringReader to read the XML data from the string
        {
            var deserializedPerson = (Person)xmlSerializer.Deserialize(stringReader);
            xmlStopwatch.Stop();
            Console.WriteLine($"XML deserialization - UserName: {deserializedPerson.UserName}, UserAge: {deserializedPerson.UserAge}, Time taken: {xmlStopwatch.ElapsedMilliseconds} ms");
        }

        var jsonData = "{\"UserName\":\"JohnDoe\",\"UserAge\":30}";
        Stopwatch jsonStopwatch = Stopwatch.StartNew();
        var deserializedJsonPerson = System.Text.Json.JsonSerializer.Deserialize<Person>(jsonData);
        jsonStopwatch.Stop();
        Console.WriteLine($"JSON deserialization - UserName: {deserializedJsonPerson.UserName}, UserAge: {deserializedJsonPerson.UserAge}, Time taken: {jsonStopwatch.ElapsedMilliseconds} ms");
    }
}
