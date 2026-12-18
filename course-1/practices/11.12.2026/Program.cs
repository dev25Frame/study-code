// using System;

// IPlayable[] instruments =
// {
//     new Guitar(),
//     new Piano(),
//     new Drum()
// };

// foreach (var i in instruments)
//     i.Play();

// public interface IPlayable
// {
//     void Play();
// }

// public class Guitar : IPlayable
// {
//     public void Play() => Console.WriteLine("Гитара играет аккорды");
// }

// public class Piano : IPlayable
// {
//     public void Play() => Console.WriteLine("Пианино играет мелодию");
// }

// public class Drum : IPlayable
// {
//     public void Play() => Console.WriteLine("Барабан отбивает ритм");
// }

// 2

using System;

TextDocument doc = new TextDocument();
doc.Read("data.txt");
doc.Write("data.txt", "Привет, мир!");
doc.Save();

public interface IReadable
{
    void Read(string filename);
}

public interface IWritable
{
    void Write(string filename, string content);
}

public interface ISavable
{
    void Save();
}

public class TextDocument : IReadable, IWritable, ISavable
{
    private string content = string.Empty;

    public void Read(string filename)
    {
        Console.WriteLine($"Чтение из файла {filename}");
        content = "Текст из файла";
    }

    public void Write(string filename, string content)
    {
        Console.WriteLine($"Запись в файл {filename}: {content}");
        this.content = content;
    }

    public void Save()
    {
        Console.WriteLine($"Файл сохранён. Содержимое: {content}");
    }
}