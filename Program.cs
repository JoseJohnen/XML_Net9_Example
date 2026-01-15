namespace XML_Net9_Example;

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

class Program
{
    static void Main()
    {
        string ruta = "preguntas.xml";

        // 1️⃣ Escribir XML
        EscribirXml(ruta);
        Console.WriteLine("XML escrito correctamente.\n");

        // 2️⃣ Leer XML
        Cuestionario cuestionario = LeerXml(ruta);

        Console.WriteLine("Contenido leído del XML:\n");

        foreach (Pregunta pregunta in cuestionario.Preguntas)
        {
            Console.WriteLine($"Pregunta: {pregunta.Texto}");
            foreach (var opcion in pregunta.Opciones)
            {
                Console.WriteLine($" - {opcion}");
            }
            Console.WriteLine();
        }
    }

    // ===== ESCRITURA =====
    static void EscribirXml(string ruta)
    {
        Cuestionario cuestionario = new Cuestionario
        {
            Preguntas =
            {
                new Pregunta
                {
                    Texto = "¿Cuál es el lenguaje principal de .NET?",
                    Opciones = { "C#", "Java" }
                },
                new Pregunta
                {
                    Texto = "¿Qué formato estamos usando?",
                    Opciones = { "XML", "JSON" }
                }
            }
        };

        XmlSerializer serializer = new XmlSerializer(typeof(Cuestionario));
        using StreamWriter writer = new StreamWriter(ruta);
        serializer.Serialize(writer, cuestionario);
        writer.Close();
    }

    // ===== LECTURA =====
    static Cuestionario LeerXml(string ruta)
    {
        var serializer = new XmlSerializer(typeof(Cuestionario));
        using var reader = new StreamReader(ruta);
        return (Cuestionario)serializer.Deserialize(reader)!;
    }
}

// ===== MODELOS INTERNOS =====
[XmlRoot("Cuestionario")]
public class Cuestionario
{
    [XmlElement("Pregunta")]
    public List<Pregunta> Preguntas { get; set; } = new();
}

public class Pregunta
{
    [XmlAttribute("texto")]
    public string Texto { get; set; } = string.Empty;

    [XmlElement("Opcion")]
    public List<string> Opciones { get; set; } = new();
}
