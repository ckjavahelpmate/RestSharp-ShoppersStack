using RestSharp_ShoppersStack.Utility;

namespace RestSharp_ShoppersStack
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
            
        }

        [Test]
        public void Test1()
        {
            string baseUrl = ConfigReader.GetBaseUrl();
            Console.WriteLine(baseUrl);
            Assert.Pass();
        }
    }
}