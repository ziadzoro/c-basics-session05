using System;

enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Book
{
    private string password = "secret";

    internal int copiesInStock = 5;

    public string Title;

    public Genre Genre { get; set; }
}

class Program
{
    static void Main()
    {
        Book book = new Book();

        Console.WriteLine(book.copiesInStock);

        book.Title = "Ziad";
        Console.WriteLine(book.Title);

        book.Genre = Genre.Science;
        Console.WriteLine(book.Genre);

        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        int genreNumber = 1;
        Genre genreFromNumber = (Genre)genreNumber;
        Console.WriteLine(genreFromNumber);

        Genre genre = Genre.Fiction;
        Console.WriteLine(genre.ToString());

        string genreText = "Science";
        Genre parsedGenre = Enum.Parse<Genre>(genreText);
        Console.WriteLine(parsedGenre);

        string invalidGenreText = "Mystery";

        if (Enum.TryParse<Genre>(invalidGenreText, out Genre result))
        {
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}
