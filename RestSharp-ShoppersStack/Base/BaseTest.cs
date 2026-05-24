using RestSharp;
using RestSharp_ShoppersStack.Services;
using RestSharp_ShoppersStack.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestSharp_ShoppersStack.Base
{
    internal class BaseTest
    {
        protected RestClient client;
        protected string token;

        [SetUp]
        public async Task Setup()
        {
            client = new RestClient(ConfigReader.GetBaseUrl());
            //token = await AuthService.GetToken(client);

        }

        [TearDown]
        public void TearDown()
        {
            client?.Dispose();
        }
    }
}
