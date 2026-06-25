using System;
using System.Linq;
using System.IO;
using BookCollection.Data;
using BookCollection.Models;
using BookCollection.Repositories;

namespace BookCollection
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== КНИЖНАЯ КОЛЛЕКЦИЯ ===\n");

            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BookCollection.db"
            );
            var initializer = new DatabaseInitializer(dbPath);
            initializer.Initialize();
            Console.WriteLine("✅ База данных создана или уже существует.\n");

            var bookRepo = new BookRepository(initializer.GetConnectionString());
            var authorRepo = new AuthorRepository(initializer.GetConnectionString());
            var genreRepo = new GenreRepository(initializer.GetConnectionString());

            Console.WriteLine("📚 СПИСОК ВСЕХ КНИГ:");
            Console.WriteLine("--------------------------------------------------");
            foreach (var book in bookRepo.GetAll())
            {
                var author = authorRepo.GetById(book.AuthorId);
                var genre = genreRepo.GetById(book.GenreId);
                Console.WriteLine($"Название: {book.Title}");
                Console.WriteLine($"Автор: {author?.FullName ?? "Неизвестен"}");
                Console.WriteLine($"Жанр: {genre?.Name ?? "Неизвестен"}");
                Console.WriteLine($"Год: {book.Year}, Страниц: {book.Pages}");
                Console.WriteLine($"Статус: {book.Status}");
                Console.WriteLine($"Заметки: {book.Notes}");
                Console.WriteLine("--------------------------------------------------");
            }

  Console.WriteLine("\n📊 СТАТИСТИКА:");
            var allBooks = bookRepo.GetAll();
            Console.WriteLine($"Всего книг: {allBooks.Count()}");
            Console.WriteLine($"Не прочитано: {allBooks.Count(b => b.Status == BookStatus.NotRead)}");
            Console.WriteLine($"Читается: {allBooks.Count(b => b.Status == BookStatus.Reading)}");
            Console.WriteLine($"Прочитано: {allBooks.Count(b => b.Status == BookStatus.Read)}");

            Console.WriteLine("\n🏆 ТОП-3 ЖАНРА:");
            var topGenres = allBooks
                .GroupBy(b => genreRepo.GetById(b.GenreId)?.Name ?? "Неизвестно")
                .Select(g => new { Genre = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(3);

            int i = 1;
            foreach (var g in topGenres)
            {
                Console.WriteLine($"{i}. {g.Genre} — {g.Count} книг");
                i++;
            }

            Console.WriteLine("\n✅ Нажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}
