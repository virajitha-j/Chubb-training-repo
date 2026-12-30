using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Data;

class Books
{
    public int Id { get; set; }
    public string Title { get; set; } 
    public string Category { get; set; }
    public int AvailableCopies{ get; set; }

}
class Program
{
    public static async Task Main(string[] args)
    {
        string connectionString = "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            //connection.Open();

            //Read: Display all books using SqlCommand, ExecuteReader() and SqlDataReader.

            /*

            string query = "Select * from Books";


            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int Id = reader.GetInt32(0);
                string Title = reader.GetString(1);
                string Category = reader.GetString(2);
                int AvailableCopies = reader.GetInt32(3);
                Console.WriteLine($"Id: {Id}, Title: {Title}, Category: {Category}, AvailableCopies: {AvailableCopies}");
            }
            */


            //Filter: Accept a category from the console and display matching books using a parameterized query.


            /* 
           Console.WriteLine("Enter category:");
           string category = Console.ReadLine();
           string query= "select * from Books where category= @Category";
           using (SqlCommand command = new SqlCommand(query, connection))
           {
               command.Parameters.AddWithValue("@category", category);
               using (SqlDataReader reader = command.ExecuteReader())
               {
                   while (reader.Read())
                   {
                       int id = reader.GetInt32(0);
                       string title = reader.GetString(1);
                       string bookCategory = reader.GetString(2);
                       int availableCopies = reader.GetInt32(3);

                       Console.WriteLine($"Id: {id}, Title: {title}, Category: {bookCategory}, Available Copies: {availableCopies}");
                   }
               }
           }
           */

            //Insert:

            /*
            string query= "Insert into Books(Title, Category, AvailableCopies) values (@Title, @Category, @AvailableCopies)";
            using(SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Title", "Data Structures");
                command.Parameters.AddWithValue("@Category", "Technology");
                command.Parameters.AddWithValue("@AvailableCopies", 5);
                int rows = command.ExecuteNonQuery();
                Console.WriteLine($"{rows} row(s) inserted.");
            }
            */

            //5. Update and delete:

            /*
            string query = "Update Books set AvailableCopies=@Copies where Id=@Id";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Copies", 7);
                command.Parameters.AddWithValue("@Id", 7);

                int rows = command.ExecuteNonQuery();

                Console.WriteLine($"{rows} row(s) updated.");
            }
            
            string delquery = "Delete from Books where Id=@Id";
            using(SqlCommand comd = new SqlCommand(delquery,connection))
            {
                comd.Parameters.AddWithValue("@Id", 7);
                int rows = comd.ExecuteNonQuery();

                Console.WriteLine($"{rows} row(s) deleted.");

            }
            */

            //6. Scalar

            /*
            string cntquery = "Select count(*) from Books";
            using(SqlCommand command = new SqlCommand(cntquery, connection))
            {
                int count = (int)command.ExecuteScalar();
                Console.WriteLine($"Total number of books: {count}");
            }
            */

            //7. Transaction:

            /*
            SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                //update quantity of book
                string query = "Update Books set AvailableCopies=AvailableCopies-1 where Id=1 and AvailableCopies > 0";
                using (SqlCommand command = new SqlCommand(query, connection,transaction))
                {

                    int rows = command.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        Console.WriteLine("No available copies to update.");
                        transaction.Rollback();
                    }
                    else
                    {
                        //insert into BorrowedBooks table
                        string insquery = "Insert into BookLoans(LoanCode, BookId, Borrower) values ('L003',1,'Anil')";
                        using (SqlCommand comd = new SqlCommand(insquery, connection,transaction))
                        {
                            
                            int r = comd.ExecuteNonQuery();
                            Console.WriteLine($"{r} loan record inserted.");

                        }
                       
                        transaction.Commit();
                        Console.WriteLine("Book borrowed successfully.");
                    }
                }
            }
            catch(Exception e)
            {
                transaction.Rollback();
                Console.WriteLine("Transaction failed: " + e.Message);
            }
            transaction.Dispose();
            */


            //DAPPER

            //1. Object mapping:

            /*
            string query = "Select * from Books";
            var books = connection.Query<Books>(query).ToList();
            foreach (var book in books)
            {
                Console.WriteLine($"ID: {book.Id}");
                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Category: {book.Category}");
                Console.WriteLine($"Available Copies: {book.AvailableCopies}");
                Console.WriteLine();
            }
            */

            //2. Read by ID:
            /*
            Console.WriteLine("Enter Book ID:");
            int id = Convert.ToInt32(Console.ReadLine());

            string query = "SELECT * FROM Books WHERE Id = @Id";

            var book = connection.QueryFirstOrDefault<Books>(query, new { Id = id });
            if (book != null)
            {
                Console.WriteLine($"ID: {book.Id}");
                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Category: {book.Category}");
                Console.WriteLine($"Available Copies: {book.AvailableCopies}");
            }
            else
            {
                Console.WriteLine("Book not found.");
            }
            */

            //3. Insert and update:

            /*
            string insertQuery = "INSERT INTO Books (Title, Category, AvailableCopies) VALUES (@Title, @Category, @AvailableCopies)";
            int rows = connection.Execute(insertQuery, new
            {
                Title = "Computer Networks",
                Category = "Technology",
                AvailableCopies = 4
            });

            Console.WriteLine($"{rows} book inserted.");

            // Update
            string updateQuery = "UPDATE Books SET AvailableCopies = @AvailableCopies WHERE Title = @Title";

            int updated = connection.Execute(updateQuery, new
            {
                AvailableCopies = 9,
                Title = "Computer Networks"
            });

            Console.WriteLine($"{updated} book updated.");
            */

            //4. Delete:
            /*
            string insertQuery = @"INSERT INTO Books (Title, Category, AvailableCopies)
                           VALUES ('Computer Networks', 'Technology', 4);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int bookId = connection.QuerySingle<int>(insertQuery);

            string deleteQuery = "DELETE FROM Books WHERE Id = @Id";

            int rows = connection.Execute(deleteQuery, new { Id = bookId });

            Console.WriteLine($"{rows} book deleted.");
            */

            //5. Asynchronous operations:

            await connection.OpenAsync();
            // Retrieve books
            string query = "SELECT * FROM Books";

            var books = await connection.QueryAsync<Books>(query);

            foreach (var book in books)
            {
                Console.WriteLine($"{book.Id} - {book.Title} - {book.Category} - {book.AvailableCopies}");
            }
            string insertQuery = "INSERT INTO Books (Title, Category, AvailableCopies) VALUES (@Title, @Category, @AvailableCopies)";

            int rows = await connection.ExecuteAsync(insertQuery, new
            {
                Title = "Nature Guide",
                Category = "Science",
                AvailableCopies = 3
            });

            Console.WriteLine($"{rows} book inserted.");
        }


    }
}