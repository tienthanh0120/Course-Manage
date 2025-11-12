using BookManagementAPI.Models;

namespace BookManagementAPI.Data
{
    public class InMemoryDataStore
    {
        public List<Nationality> Nationalities { get; set; }
        public List<Category> Categories { get; set; }
        public List<Author> Authors { get; set; }
        public List<Book> Books { get; set; }
        public List<BookAuthor> BookAuthors { get; set; }

        public InMemoryDataStore()
        {
            Nationalities = new List<Nationality>();
            Categories = new List<Category>();
            Authors = new List<Author>();
            Books = new List<Book>();
            BookAuthors = new List<BookAuthor>();
            
            SeedData();
        }

        private void SeedData()
        {
            // Seed Nationalities (extracted from Authors data)
            Nationalities.AddRange(new[]
            {
                new Nationality { NationalityId = 1, NationalityName = "United Kingdom", Description = "England, Scotland, Wales, and Northern Ireland" },
                new Nationality { NationalityId = 2, NationalityName = "United States", Description = "United States of America" },
                new Nationality { NationalityId = 3, NationalityName = "Israel", Description = "State of Israel" },
                new Nationality { NationalityId = 4, NationalityName = "Canada", Description = "Canada" }
            });

            // Seed Categories (7 categories from SQL script)
            Categories.AddRange(new[]
            {
                new Category { CategoryId = 1, CategoryName = "Fiction", Description = "Novels and literary fiction" },
                new Category { CategoryId = 2, CategoryName = "Science", Description = "Science and nature books" },
                new Category { CategoryId = 3, CategoryName = "History", Description = "Historical books and biographies" },
                new Category { CategoryId = 4, CategoryName = "Business", Description = "Business and economics" },
                new Category { CategoryId = 5, CategoryName = "Technology", Description = "Technology and programming" },
                new Category { CategoryId = 6, CategoryName = "Self-Help", Description = "Personal development and psychology" },
                new Category { CategoryId = 7, CategoryName = "Children", Description = "Children and young adult books" }
            });

            // Seed Authors (10 authors from SQL script)
            Authors.AddRange(new[]
            {
                new Author { AuthorId = 1, AuthorName = "J.K. Rowling", Nationality = "United Kingdom", BirthYear = 1965 },
                new Author { AuthorId = 2, AuthorName = "George Orwell", Nationality = "United Kingdom", BirthYear = 1903 },
                new Author { AuthorId = 3, AuthorName = "Harper Lee", Nationality = "United States", BirthYear = 1926 },
                new Author { AuthorId = 4, AuthorName = "F. Scott Fitzgerald", Nationality = "United States", BirthYear = 1896 },
                new Author { AuthorId = 5, AuthorName = "Jane Austen", Nationality = "United Kingdom", BirthYear = 1775 },
                new Author { AuthorId = 6, AuthorName = "Stephen Hawking", Nationality = "United Kingdom", BirthYear = 1942 },
                new Author { AuthorId = 7, AuthorName = "Yuval Noah Harari", Nationality = "Israel", BirthYear = 1976 },
                new Author { AuthorId = 8, AuthorName = "Walter Isaacson", Nationality = "United States", BirthYear = 1952 },
                new Author { AuthorId = 9, AuthorName = "Dale Carnegie", Nationality = "United States", BirthYear = 1888 },
                new Author { AuthorId = 10, AuthorName = "Malcolm Gladwell", Nationality = "Canada", BirthYear = 1963 }
            });

            // Seed Books (42 books - 6 per category)
            Books.AddRange(new[]
            {
                // FICTION Category (CategoryId = 1) - 6 books
                new Book { BookId = 1, Title = "Harry Potter and the Philosopher's Stone", CategoryId = 1, PublishedYear = 1997, Price = 299000, Quantity = 150 },
                new Book { BookId = 2, Title = "Harry Potter and the Chamber of Secrets", CategoryId = 1, PublishedYear = 1998, Price = 315000, Quantity = 120 },
                new Book { BookId = 3, Title = "Harry Potter and the Prisoner of Azkaban", CategoryId = 1, PublishedYear = 1999, Price = 329000, Quantity = 110 },
                new Book { BookId = 4, Title = "Pride and Prejudice", CategoryId = 1, PublishedYear = 1813, Price = 185000, Quantity = 200 },
                new Book { BookId = 5, Title = "The Great Gatsby", CategoryId = 1, PublishedYear = 1925, Price = 165000, Quantity = 180 },
                new Book { BookId = 6, Title = "To Kill a Mockingbird", CategoryId = 1, PublishedYear = 1960, Price = 195000, Quantity = 160 },
                
                // SCIENCE Category (CategoryId = 2) - 6 books
                new Book { BookId = 7, Title = "A Brief History of Time", CategoryId = 2, PublishedYear = 1988, Price = 245000, Quantity = 95 },
                new Book { BookId = 8, Title = "The Universe in a Nutshell", CategoryId = 2, PublishedYear = 2001, Price = 265000, Quantity = 80 },
                new Book { BookId = 9, Title = "The Grand Design", CategoryId = 2, PublishedYear = 2010, Price = 285000, Quantity = 75 },
                new Book { BookId = 10, Title = "Sapiens: A Brief History of Humankind", CategoryId = 2, PublishedYear = 2011, Price = 320000, Quantity = 140 },
                new Book { BookId = 11, Title = "Homo Deus: A Brief History of Tomorrow", CategoryId = 2, PublishedYear = 2015, Price = 335000, Quantity = 130 },
                new Book { BookId = 12, Title = "21 Lessons for the 21st Century", CategoryId = 2, PublishedYear = 2018, Price = 345000, Quantity = 115 },
                
                // HISTORY Category (CategoryId = 3) - 6 books
                new Book { BookId = 13, Title = "Sapiens: A Brief History of Humankind", CategoryId = 3, PublishedYear = 2011, Price = 320000, Quantity = 125 },
                new Book { BookId = 14, Title = "Guns, Germs, and Steel", CategoryId = 3, PublishedYear = 1997, Price = 295000, Quantity = 90 },
                new Book { BookId = 15, Title = "The Wright Brothers", CategoryId = 3, PublishedYear = 2015, Price = 275000, Quantity = 85 },
                new Book { BookId = 16, Title = "Steve Jobs", CategoryId = 3, PublishedYear = 2011, Price = 385000, Quantity = 105 },
                new Book { BookId = 17, Title = "Einstein: His Life and Universe", CategoryId = 3, PublishedYear = 2007, Price = 395000, Quantity = 95 },
                new Book { BookId = 18, Title = "Leonardo da Vinci", CategoryId = 3, PublishedYear = 2017, Price = 425000, Quantity = 88 },
                
                // BUSINESS Category (CategoryId = 4) - 6 books
                new Book { BookId = 19, Title = "How to Win Friends and Influence People", CategoryId = 4, PublishedYear = 1936, Price = 185000, Quantity = 220 },
                new Book { BookId = 20, Title = "The 7 Habits of Highly Effective People", CategoryId = 4, PublishedYear = 1989, Price = 235000, Quantity = 180 },
                new Book { BookId = 21, Title = "Think and Grow Rich", CategoryId = 4, PublishedYear = 1937, Price = 165000, Quantity = 200 },
                new Book { BookId = 22, Title = "Rich Dad Poor Dad", CategoryId = 4, PublishedYear = 1997, Price = 195000, Quantity = 190 },
                new Book { BookId = 23, Title = "The Lean Startup", CategoryId = 4, PublishedYear = 2011, Price = 285000, Quantity = 145 },
                new Book { BookId = 24, Title = "Good to Great", CategoryId = 4, PublishedYear = 2001, Price = 295000, Quantity = 135 },
                
                // TECHNOLOGY Category (CategoryId = 5) - 6 books
                new Book { BookId = 25, Title = "The Innovators", CategoryId = 5, PublishedYear = 2014, Price = 365000, Quantity = 92 },
                new Book { BookId = 26, Title = "Steve Jobs", CategoryId = 5, PublishedYear = 2011, Price = 385000, Quantity = 98 },
                new Book { BookId = 27, Title = "The Code Breaker", CategoryId = 5, PublishedYear = 2021, Price = 395000, Quantity = 85 },
                new Book { BookId = 28, Title = "Elon Musk: Tesla, SpaceX", CategoryId = 5, PublishedYear = 2015, Price = 375000, Quantity = 100 },
                new Book { BookId = 29, Title = "The Everything Store: Jeff Bezos", CategoryId = 5, PublishedYear = 2013, Price = 325000, Quantity = 110 },
                new Book { BookId = 30, Title = "Hatching Twitter", CategoryId = 5, PublishedYear = 2013, Price = 285000, Quantity = 95 },
                
                // SELF-HELP Category (CategoryId = 6) - 6 books
                new Book { BookId = 31, Title = "The Power of Habit", CategoryId = 6, PublishedYear = 2012, Price = 265000, Quantity = 155 },
                new Book { BookId = 32, Title = "Outliers: The Story of Success", CategoryId = 6, PublishedYear = 2008, Price = 245000, Quantity = 165 },
                new Book { BookId = 33, Title = "Blink: The Power of Thinking", CategoryId = 6, PublishedYear = 2005, Price = 235000, Quantity = 140 },
                new Book { BookId = 34, Title = "Atomic Habits", CategoryId = 6, PublishedYear = 2018, Price = 275000, Quantity = 185 },
                new Book { BookId = 35, Title = "The Alchemist", CategoryId = 6, PublishedYear = 1988, Price = 195000, Quantity = 210 },
                new Book { BookId = 36, Title = "Man's Search for Meaning", CategoryId = 6, PublishedYear = 1946, Price = 185000, Quantity = 175 },
                
                // CHILDREN Category (CategoryId = 7) - 6 books
                new Book { BookId = 37, Title = "Harry Potter and the Goblet of Fire", CategoryId = 7, PublishedYear = 2000, Price = 345000, Quantity = 135 },
                new Book { BookId = 38, Title = "Harry Potter and the Order of Phoenix", CategoryId = 7, PublishedYear = 2003, Price = 365000, Quantity = 125 },
                new Book { BookId = 39, Title = "Harry Potter and the Half-Blood Prince", CategoryId = 7, PublishedYear = 2005, Price = 375000, Quantity = 120 },
                new Book { BookId = 40, Title = "Harry Potter and the Deathly Hallows", CategoryId = 7, PublishedYear = 2007, Price = 395000, Quantity = 140 },
                new Book { BookId = 41, Title = "The Tales of Beedle the Bard", CategoryId = 7, PublishedYear = 2008, Price = 225000, Quantity = 105 },
                new Book { BookId = 42, Title = "Fantastic Beasts and Where to Find Them", CategoryId = 7, PublishedYear = 2001, Price = 245000, Quantity = 115 }
            });
            foreach (var book in Books)
            {
                var category = Categories.FirstOrDefault(c => c.CategoryId == book.CategoryId);
                if (category != null)
                {
                    book.CategoryName = category.CategoryName;
                }
            }

            // Seed BookAuthors (Many-to-Many relationships from SQL script)
            BookAuthors.AddRange(new[]
            {
                // FICTION books (BookId 1-6)
                new BookAuthor { BookId = 1, AuthorId = 1 }, new BookAuthor { BookId = 1, AuthorId = 5 },
                new BookAuthor { BookId = 2, AuthorId = 1 }, new BookAuthor { BookId = 2, AuthorId = 5 },
                new BookAuthor { BookId = 3, AuthorId = 1 }, new BookAuthor { BookId = 3, AuthorId = 5 }, new BookAuthor { BookId = 3, AuthorId = 2 },
                new BookAuthor { BookId = 4, AuthorId = 5 }, new BookAuthor { BookId = 4, AuthorId = 3 },
                new BookAuthor { BookId = 5, AuthorId = 4 }, new BookAuthor { BookId = 5, AuthorId = 2 },
                new BookAuthor { BookId = 6, AuthorId = 3 }, new BookAuthor { BookId = 6, AuthorId = 4 }, new BookAuthor { BookId = 6, AuthorId = 2 },

                // SCIENCE books (BookId 7-12)
                new BookAuthor { BookId = 7, AuthorId = 6 }, new BookAuthor { BookId = 7, AuthorId = 7 },
                new BookAuthor { BookId = 8, AuthorId = 6 }, new BookAuthor { BookId = 8, AuthorId = 7 },
                new BookAuthor { BookId = 9, AuthorId = 6 }, new BookAuthor { BookId = 9, AuthorId = 7 }, new BookAuthor { BookId = 9, AuthorId = 8 },
                new BookAuthor { BookId = 10, AuthorId = 7 }, new BookAuthor { BookId = 10, AuthorId = 6 },
                new BookAuthor { BookId = 11, AuthorId = 7 }, new BookAuthor { BookId = 11, AuthorId = 6 },
                new BookAuthor { BookId = 12, AuthorId = 7 }, new BookAuthor { BookId = 12, AuthorId = 10 }, new BookAuthor { BookId = 12, AuthorId = 6 },

                // HISTORY books (BookId 13-18)
                new BookAuthor { BookId = 13, AuthorId = 7 }, new BookAuthor { BookId = 13, AuthorId = 8 },
                new BookAuthor { BookId = 14, AuthorId = 7 }, new BookAuthor { BookId = 14, AuthorId = 8 }, new BookAuthor { BookId = 14, AuthorId = 10 },
                new BookAuthor { BookId = 15, AuthorId = 8 }, new BookAuthor { BookId = 15, AuthorId = 10 },
                new BookAuthor { BookId = 16, AuthorId = 8 }, new BookAuthor { BookId = 16, AuthorId = 9 },
                new BookAuthor { BookId = 17, AuthorId = 8 }, new BookAuthor { BookId = 17, AuthorId = 6 },
                new BookAuthor { BookId = 18, AuthorId = 8 }, new BookAuthor { BookId = 18, AuthorId = 10 }, new BookAuthor { BookId = 18, AuthorId = 7 },

                // BUSINESS books (BookId 19-24)
                new BookAuthor { BookId = 19, AuthorId = 9 }, new BookAuthor { BookId = 19, AuthorId = 10 },
                new BookAuthor { BookId = 20, AuthorId = 9 }, new BookAuthor { BookId = 20, AuthorId = 10 },
                new BookAuthor { BookId = 21, AuthorId = 9 }, new BookAuthor { BookId = 21, AuthorId = 4 },
                new BookAuthor { BookId = 22, AuthorId = 9 }, new BookAuthor { BookId = 22, AuthorId = 10 }, new BookAuthor { BookId = 22, AuthorId = 4 },
                new BookAuthor { BookId = 23, AuthorId = 10 }, new BookAuthor { BookId = 23, AuthorId = 9 },
                new BookAuthor { BookId = 24, AuthorId = 10 }, new BookAuthor { BookId = 24, AuthorId = 9 }, new BookAuthor { BookId = 24, AuthorId = 8 },

                // TECHNOLOGY books (BookId 25-30)
                new BookAuthor { BookId = 25, AuthorId = 8 }, new BookAuthor { BookId = 25, AuthorId = 6 },
                new BookAuthor { BookId = 26, AuthorId = 8 }, new BookAuthor { BookId = 26, AuthorId = 10 },
                new BookAuthor { BookId = 27, AuthorId = 8 }, new BookAuthor { BookId = 27, AuthorId = 7 }, new BookAuthor { BookId = 27, AuthorId = 6 },
                new BookAuthor { BookId = 28, AuthorId = 8 }, new BookAuthor { BookId = 28, AuthorId = 10 },
                new BookAuthor { BookId = 29, AuthorId = 8 }, new BookAuthor { BookId = 29, AuthorId = 10 },
                new BookAuthor { BookId = 30, AuthorId = 8 }, new BookAuthor { BookId = 30, AuthorId = 9 }, new BookAuthor { BookId = 30, AuthorId = 10 },

                // SELF-HELP books (BookId 31-36)
                new BookAuthor { BookId = 31, AuthorId = 10 }, new BookAuthor { BookId = 31, AuthorId = 9 },
                new BookAuthor { BookId = 32, AuthorId = 10 }, new BookAuthor { BookId = 32, AuthorId = 9 },
                new BookAuthor { BookId = 33, AuthorId = 10 }, new BookAuthor { BookId = 33, AuthorId = 9 }, new BookAuthor { BookId = 33, AuthorId = 7 },
                new BookAuthor { BookId = 34, AuthorId = 9 }, new BookAuthor { BookId = 34, AuthorId = 10 },
                new BookAuthor { BookId = 35, AuthorId = 4 }, new BookAuthor { BookId = 35, AuthorId = 5 },
                new BookAuthor { BookId = 36, AuthorId = 9 }, new BookAuthor { BookId = 36, AuthorId = 10 }, new BookAuthor { BookId = 36, AuthorId = 7 },

                // CHILDREN books (BookId 37-42)
                new BookAuthor { BookId = 37, AuthorId = 1 }, new BookAuthor { BookId = 37, AuthorId = 5 },
                new BookAuthor { BookId = 38, AuthorId = 1 }, new BookAuthor { BookId = 38, AuthorId = 5 }, new BookAuthor { BookId = 38, AuthorId = 2 },
                new BookAuthor { BookId = 39, AuthorId = 1 }, new BookAuthor { BookId = 39, AuthorId = 5 },
                new BookAuthor { BookId = 40, AuthorId = 1 }, new BookAuthor { BookId = 40, AuthorId = 5 },
                new BookAuthor { BookId = 41, AuthorId = 1 }, new BookAuthor { BookId = 41, AuthorId = 5 }, new BookAuthor { BookId = 41, AuthorId = 3 },
                new BookAuthor { BookId = 42, AuthorId = 1 }, new BookAuthor { BookId = 42, AuthorId = 5 }
            });
        }

        public int GetNextAuthorId()
        {
            return Authors.Any() ? Authors.Max(a => a.AuthorId) + 1 : 1;
        }

        public int GetNextBookId()
        {
            return Books.Any() ? Books.Max(b => b.BookId) + 1 : 1;
        }
    }
}
