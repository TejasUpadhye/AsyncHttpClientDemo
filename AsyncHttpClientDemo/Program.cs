using System;//provides basic classes like console and exceptions
using System.Collections.Generic;//generic collections like List<T>
using System.Net.Http;//require for making HTTP requests
using System.Text.Json;//allows to seralize and deserialize the json data
using System.Threading.Tasks;//supports asynchronous programming

namespace AsyncHttpClientDemo//defining namesapce
{
    public class User//user class name and get&set for the read and write of  data
    {
        public int Id { get; set; }
        public string Name { get; set; }//id,name,email are public
        public string Email { get; set; }
    }

    class Program
    {
        static async Task Main(string[] args)  //async main method
        {
            Console.WriteLine("Fetching users asynchronously...\n");

            try
            {
                List<User> users = await FetchUsersAsync();//fetching the user data & await is to pause the mehod until the tasks get complete

                foreach (var user in users)
                {
                    Console.WriteLine($"ID: {user.Id}, Name: {user.Name}, Email: {user.Email}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");// any type of exception occurs
            }
        }

        static async Task<List<User>> FetchUsersAsync()
        {
            using HttpClient client = new HttpClient();  // creating the hhtp client  & using ensures to dispose autmomatically
            string url = "https://jsonplaceholder.typicode.com/users"; //url to store in form of string

            HttpResponseMessage response = await client.GetAsync(url);// basically tries to get request & await is used to puase until it gets
            response.EnsureSuccessStatusCode(); // throws if 404 or 500

            string json = await response.Content.ReadAsStringAsync();//reading it

            var users = JsonSerializer.Deserialize<List<User>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });  //converts the JSON string into the list of user objects

            return users!;
        }
    }
}
