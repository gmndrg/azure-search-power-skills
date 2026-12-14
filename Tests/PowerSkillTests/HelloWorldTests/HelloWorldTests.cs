// Copyright (c) Microsoft. All rights reserved.  
// Licensed under the MIT License. See LICENSE file in the project root for full license information.  

using AzureCognitiveSearch.PowerSkills.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace AzureCognitiveSearch.PowerSkills.Tests.HelloWorldTests
{
    [TestClass]
    public class HelloWorldTests
    {
        private static readonly Template.HelloWorld.HelloWorld Skill = new(NullLogger<Template.HelloWorld.HelloWorld>.Instance);

        [TestMethod]
        public async Task HelloWorld()
        {
            var greeting = await Helpers.QuerySkill(
                Skill.RunHelloWorld,
                new { Name = "World" },
                "greeting"
            ) as string;
            Assert.AreEqual("Hello, World", greeting);
        }

        [TestMethod]
        public async Task SkillHttpResponsePreservesNestedJson()
        {
            var builder = WebApplication.CreateBuilder();
            builder.Services.AddSkillHttpJson();
            await using var app = builder.Build();
            using var body = new MemoryStream();
            var httpContext = new DefaultHttpContext { RequestServices = app.Services };
            httpContext.Response.Body = body;

            var response = new WebApiSkillResponse();
            var record = new WebApiResponseRecord { RecordId = "r1" };
            record.Data["decrypted_file_data"] = JObject.Parse("""{"data":[{"name":"sample"}]}""");
            record.Data["items"] = JArray.Parse("""[1,{"enabled":true}]""");
            response.Values.Add(record);

            await new OkObjectResult(response).ExecuteResultAsync(
                new ActionContext(httpContext, new RouteData(), new ActionDescriptor()));

            body.Position = 0;
            using var reader = new StreamReader(body);
            var json = JObject.Parse(await reader.ReadToEndAsync());
            var actual = json["values"]![0]!;
            Assert.AreEqual("r1", actual.Value<string>("recordId"));
            Assert.IsTrue(JToken.DeepEquals(record.Data["decrypted_file_data"] as JToken, actual["data"]!["decrypted_file_data"]));
            Assert.IsTrue(JToken.DeepEquals(record.Data["items"] as JToken, actual["data"]!["items"]));
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("{ not json")]
        [DataRow("{\"values\":[null]}")]
        [DataRow("{\"values\":[{\"recordId\":\"1\",\"data\":{\"name\":\"World\"}},null]}")]
        public async Task InvalidRequestBodyReturnsBadRequest(string body)
        {
            var result = await Skill.RunHelloWorld(Helpers.CreateRequest(body));
            Assert.IsInstanceOfType<BadRequestObjectResult>(result);
        }
    }
}