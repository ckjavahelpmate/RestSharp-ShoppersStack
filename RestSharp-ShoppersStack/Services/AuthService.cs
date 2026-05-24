using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestSharp_ShoppersStack.Services
{
    internal class AuthService
    {
        public static  async Task<string> GetToken(RestClient client)
        {
            var request = new RestRequest("/users/login", Method.Post);

            request.AddJsonBody(new
            {
                email = "test@gmail.com",
                password = "Password@123"
            });

            var response = await  client.ExecuteAsync(request);

            Console.WriteLine(response.Content);

            // Temporary dummy token parsing
            // Later we will learn deserialization properly

            return "your_token_here";
        }
    }
}
