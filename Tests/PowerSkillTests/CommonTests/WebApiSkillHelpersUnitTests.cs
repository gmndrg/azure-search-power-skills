// Copyright (c) Microsoft. All rights reserved.  
// Licensed under the MIT License. See LICENSE file in the project root for full license information.  

using AzureCognitiveSearch.PowerSkills.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace AzureCognitiveSearch.PowerSkills.Tests.CommonTests
{
    [TestClass]
    public class WebApiSkillHelpersUnitTests
    {
        [TestMethod]
        [DataRow("{ not json")]
        [DataRow("""{"values":{}}""")]
        [DataRow("""{"values":null}""")]
        [DataRow("""{"values":[null]}""")]
        [DataRow("""{"values":[{"recordId":"1"},null]}""")]
        public async Task InvalidRequestReturnsNull(string body)
        {
            Assert.IsNull(await WebApiSkillHelpers.GetRequestRecordsAsync(Helpers.CreateRequest(body)));
        }

        [TestMethod]
        public async Task RequestParserPreservesTimestampShapedStrings()
        {
            var records = await WebApiSkillHelpers.GetRequestRecordsAsync(Helpers.CreateRequest(
                """{"values":[{"recordId":"1","data":{"words":["2026-01-01T00:00:00Z"]}}]}"""));

            var words = (JArray)records.Single().Data["words"];
            Assert.AreEqual(JTokenType.String, words.Single().Type);
            Assert.AreEqual("2026-01-01T00:00:00Z", words.Value<string>(0));
        }

        [TestMethod]
        public void CanCombineNormalUriWithNormalSasToken()
        {
            // This is typical case when user supplies blob metadata_storage_path and metadata_storage_sas_token
            var uri = @"http://www.myblob.com";
            var sasToken = @"?sp=rl&st=2020-01-17T23:22:10Z&se=2020-01-31T23:22:00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3D";

            var result = WebApiSkillHelpers.CombineSasTokenWithUri(uri, sasToken);
            Assert.AreEqual(
                "http://www.myblob.com:80/?sp=rl&st=2020-01-17T23%3a22%3a10Z&se=2020-01-31T23%3a22%3a00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3d"
                , result);
        }

        [TestMethod]
        public void CanCombineLessWellFormedUriAndSas()
        {
            var uri = @"www.myblob.com";
            var sasToken = @"?sp=rl&st=2020-01-17T23:22:10Z&se=2020-01-31T23:22:00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3D";

            var result = WebApiSkillHelpers.CombineSasTokenWithUri(uri, sasToken);
            Assert.AreEqual(
                "http://www.myblob.com:80/?sp=rl&st=2020-01-17T23%3a22%3a10Z&se=2020-01-31T23%3a22%3a00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3d"
                , result);

            sasToken = @"sp=rl&st=2020-01-17T23:22:10Z&se=2020-01-31T23:22:00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3D";

            result = WebApiSkillHelpers.CombineSasTokenWithUri(uri, sasToken);
            Assert.AreEqual(
                "http://www.myblob.com:80/?sp=rl&st=2020-01-17T23%3a22%3a10Z&se=2020-01-31T23%3a22%3a00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3d"
                , result);

            sasToken = @"sp=rl&st=2020-01-17T23:22:10Z";

            result = WebApiSkillHelpers.CombineSasTokenWithUri(uri, sasToken);
            Assert.AreEqual(
                "http://www.myblob.com:80/?sp=rl&st=2020-01-17T23%3a22%3a10Z"
                , result);

            uri = @"https://www.myblob.com";
            sasToken = @"?sp=rl&st=2020-01-17T23:22:10Z&se=2020-01-31T23:22:00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3D";

            result = WebApiSkillHelpers.CombineSasTokenWithUri(uri, sasToken);
            Assert.AreEqual(
                "https://www.myblob.com:443/?sp=rl&st=2020-01-17T23%3a22%3a10Z&se=2020-01-31T23%3a22%3a00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3d"
                , result);

            uri = @"ftp://www.myblob.net";

            result = WebApiSkillHelpers.CombineSasTokenWithUri(uri, sasToken);
            Assert.AreEqual(
                "ftp://www.myblob.net:21/?sp=rl&st=2020-01-17T23%3a22%3a10Z&se=2020-01-31T23%3a22%3a00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3d"
                , result);


            uri = @"http://www.myblob.net:7777";

            result = WebApiSkillHelpers.CombineSasTokenWithUri(uri, sasToken);
            Assert.AreEqual(
                "http://www.myblob.net:7777/?sp=rl&st=2020-01-17T23%3a22%3a10Z&se=2020-01-31T23%3a22%3a00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3d"
                , result);

            uri = @"http://www.myblob.net:7777?otherUrlParam=value";

            result = WebApiSkillHelpers.CombineSasTokenWithUri(uri, sasToken);
            Assert.AreEqual(
                "http://www.myblob.net:7777/?otherUrlParam=value&sp=rl&st=2020-01-17T23%3a22%3a10Z&se=2020-01-31T23%3a22%3a00Z&sv=2019-02-02&sr=b&sig=wcXZOnZGjJssuJYHgjSeSXIrEs6FVckj6lgTtB1VpVc%3d"
                , result);

            uri = @"http://www.myblob.net";
            sasToken = null; // no sas needed

            result = WebApiSkillHelpers.CombineSasTokenWithUri(uri, sasToken);
            Assert.AreEqual(
                "http://www.myblob.net:80/"
                , result);
        }
    }
}
