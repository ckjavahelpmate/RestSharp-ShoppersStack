using RestSharp;
using RestSharp_ShoppersStack.Base;
using System.Net;

namespace RestSharp_ShoppersStack.Test.ProductsApi.ProductGetApi
{
    internal class ProductGetApiTests : BaseTest
    {
        [Test]
        public async Task GetAllProductsTest()
        {
            // 1. Build Request
            var request = new RestRequest("/products", Method.Get);


            // 2. Add Headers/Body/Params
            //request.AddHeader("Authorization",$"Bearer {token}");


            // 3. Execute request
            var response = await client.ExecuteAsync(request);


            // 4. Read And Validate Request
            Console.WriteLine(response.Content);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        }
    }
}
