
using ADO_.NET_Lesson_3;
using Microsoft.EntityFrameworkCore;

/*
#region EagerLoading

using (var context = new LibraryContext())
{
    Console.WriteLine("Eager Loading");
    Console.WriteLine("Books By Topic:\v");
    Console.ForegroundColor = ConsoleColor.Yellow;
    var bookByTopicEAGER = context.Themes
                             .Include(i => i.Books)
                             .ToList();
    foreach (var topic in bookByTopicEAGER)
    {
        Console.WriteLine($"Topic : {topic.Name}");
        foreach (var book in topic.Books)
        {
            Console.WriteLine($"\t{book.Name}");
        }
    }
    Console.ResetColor();
    Console.WriteLine("\vBooks By Category:\v");
    Console.ForegroundColor = ConsoleColor.Magenta;
    var bookByCategoryEAGER = context.Categories
                                .Include(i => i.Books)
                                .ToList();

    foreach (var category in bookByCategoryEAGER)
    {
        Console.WriteLine($"Category : {category.Name}");
        foreach (var book in category.Books)
        {
            Console.WriteLine($"\t{book.Name}");
        }
    }
    Console.ResetColor();
    Console.WriteLine("\vBooks by Author:\v");
    Console.ForegroundColor = ConsoleColor.Blue;
    var bookByAuthorEAGER = context.Authors
                              .Include(b => b.Books)
                              .ToList();
    foreach (var author in bookByAuthorEAGER)
    {
        Console.WriteLine($"Author: {author.FirstName} {author.LastName}:");
        foreach (var book in author.Books)
        {
            Console.WriteLine($"\t{book.Name}");
        }
    }
    Console.ResetColor();
}
#endregion
 */

/*
#region Explicit Loading

using (var database = new LibraryContext())
{
    Console.ResetColor();
    Console.WriteLine("Explicit Loading:");
    Console.WriteLine("Books By Topic:\v");
    Console.ForegroundColor = ConsoleColor.Yellow;
    var booksByTopicEXPLICIT = database.Themes.ToList();
    foreach (var topic in booksByTopicEXPLICIT)
    {
        Console.WriteLine($"Topic: {topic.Name}");
        database.Books.Where(i => i.IdThemes == topic.Id).Load();
        foreach (var book in topic.Books)
        {
            Console.WriteLine($"\t{book.Name}");
        }
    }
    Console.ResetColor();
    Console.WriteLine("\vBooks by Category: \v");
    Console.ForegroundColor = ConsoleColor.Magenta;
    var booksByCategoryEXPLICIT = database.Themes.ToList();
    foreach(var category in booksByCategoryEXPLICIT)
    {
        Console.WriteLine($"Category: {category.Name}");
        database.Books.Where(i=>i.IdCategory == category.Id).Load();
        foreach (var book in category.Books)
        {
            Console.WriteLine($"\t{book.Name}");
        }
    }
    Console.ResetColor();
    Console.WriteLine($"\vBooks by Author:\v ");
    Console.ForegroundColor= ConsoleColor.Blue;
    var bookByAuthorEXPLICIT = database.Authors.ToList();
    foreach (var author in bookByAuthorEXPLICIT)
    {
        Console.WriteLine($"Author: {author.FirstName} {author.LastName}:");
        database.Books.Where(b=>b.IdAuthor==author.Id).Load();
        foreach (var book in author.Books)
        {
            Console.WriteLine($"\t{book.Name}");
        }
    }
    Console.ResetColor();
}
#endregion
 */

Console.WriteLine("\v");

/*

#region Lazy Loading
using (var data = new LibraryContext())
{
    Console.WriteLine("Lazy Loading");
    Console.WriteLine("Books by Topic");
    Console.ForegroundColor = ConsoleColor.Yellow;
    var bookByTopicLAZY = data.Themes.ToList();
    foreach (var topic in bookByTopicLAZY)
    {
        Console.WriteLine($"Topic: {topic.Name}");
        foreach (var book in topic.Books)
        {
            Console.WriteLine($"\t{book.Name}");
        }
    }
    Console.ResetColor();
    Console.WriteLine("\vBooks by Category: \v");
    Console.ForegroundColor = ConsoleColor.Magenta;
    var bookByCategoryLAZY = data.Categories.ToList();
    foreach (var category in bookByCategoryLAZY)
    {
        Console.WriteLine($"Category: {category.Name}");
        foreach (var book in category.Books)
        {
            Console.WriteLine($"\t{book.Name}");
        }
    }

    Console.ResetColor();
    Console.WriteLine("\vBooks by Authors:\v");
    Console.ForegroundColor = ConsoleColor.Blue;
    var bookByAuthorLAZY = data.Authors.ToList();
    foreach (var author in bookByAuthorLAZY)
    {
        Console.WriteLine($"Author: {author.FirstName} {author.LastName}");
        foreach (var book in author.Books)
        {
            Console.WriteLine($"\t{book.Name}");
        }
    }
    Console.ResetColor();
}

#endregion
 */