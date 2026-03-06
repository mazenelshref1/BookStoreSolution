using System;
using System.ComponentModel.DataAnnotations;
namespace BookstoreSystem
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; }
        [Required]
        public decimal Price { get; set; }
        public DateTime? PublishedDate { get; set; }
    }
    public class Author
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        public string? Contry { get; set; }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("BookStore App");
        }
    }
}

