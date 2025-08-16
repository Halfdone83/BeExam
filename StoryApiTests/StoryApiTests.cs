using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;
using StoryTestsApi.Models;

namespace StoryTestsApi
{
    [TestFixture]
    public class Tests
    {
        private RestClient _client;
        private const string BaseUrl = "https://d3s5nxhwblsjbi.cloudfront.net";

        private static string LastStoryId;

        [OneTimeSetUp]
        public void Setup()
        {
            string token = GetJwtToken("sve777", "password");

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)

            };

            _client = new RestClient(options);
        }

        private string GetJwtToken(string username, string password)
        {
            var client = new RestClient(BaseUrl);
            var request = new RestRequest("api/User/Authentication", Method.Post);
            request.AddJsonBody(new { username, password });

            var response = client.Execute(request);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception($"Failed to get JWT token: {response.Content}");
            }

            var content = JsonSerializer.Deserialize<JsonElement>(response.Content);

            return content.GetProperty("accessToken").GetString() ?? string.Empty;
        }


        [Order(1)]
        [Test]
        public void CreateNewStory()
        {

            var newStory = new
            {
                title = "exam",
                description = "final exam",
                url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(newStory);

            var response = _client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

            var content = JsonSerializer.Deserialize<JsonElement>(response.Content);

            var message = content.GetProperty("msg").GetString() ?? string.Empty;
            Assert.That(message, Is.EqualTo("Successfully created!"));

            LastStoryId = content.GetProperty("storyId").GetString() ?? string.Empty;

            Assert.That(LastStoryId, Is.Not.Null.And.Not.Empty, "StoryId was not returned in the response");

        }

        [Order(2)]
        [Test]
        public void EditStory()
        {
            var editedStory = new StoryDto
            {
                Title = "Edited exam title",
                Description = "Edited final exam",
                Url = ""
            };

            var request = new RestRequest($"/api/Story/Edit/{LastStoryId}", Method.Put);
            request.AddJsonBody(editedStory);

            var response = _client.Execute(request);

            var jsonResponse = JsonSerializer.Deserialize<JsonElement>(response.Content);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "Story edit failed.");

            var message = jsonResponse.GetProperty("msg").GetString();

            Assert.AreEqual("Successfully edited", message, "Unexpected success message");
        }

        [Order(3)]
        [Test]
        public void GetAllStories()
        {

            var request = new RestRequest("/api/Story/All", Method.Get);

            var response = _client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to retrieve all stories");

            var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
            Assert.That(content.GetArrayLength() > 0, Is.True, "Stories list should not be empty.");
        }

        [Order(4)]
        [Test]
        public void DeleteStory()
        {
            var request = new RestRequest($"/api/Story/Delete/{LastStoryId}", Method.Delete);

            var response = _client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Story deletion failed.");

            var jsonResponse = JsonSerializer.Deserialize<JsonElement>(response.Content);
            var message = jsonResponse.GetProperty("msg").GetString();

            Assert.That(message, Is.EqualTo("Deleted successfully!"));
        }

        [Order(5)]
        [Test]
        public void CreateStoryWihtoutTheReqiuredFields()
        {
            var newStory = new
            {
                name = "",
                description = "",
                url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(newStory);

            var response = _client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Story creation with empty Title/Description should fail.");
        }

        [Order(6)]
        [Test]
        public void EditNonExistentStory()
        {
            var editNonExistenStory = new StoryDto
            {
                Title = "Edited exam title",
                Description = "Edited final exam",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Edit/nonexistent-id", Method.Put);
            request.AddJsonBody(editNonExistenStory);

            var response = _client.Execute(request);

            var jsonResponse = JsonSerializer.Deserialize<JsonElement>(response.Content);
            var message = jsonResponse.GetProperty("msg").GetString();
            Assert.That(message, Is.EqualTo("No spoilers..."));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Order(7)]
        [Test]
        public void DeleteNonExistentStory()
        {
            var request = new RestRequest("/api/Story/Delete/nonexistent-id", Method.Delete);

            var response = _client.Execute(request);

            var jsonResponse = JsonSerializer.Deserialize<JsonElement>(response.Content);
            var message = jsonResponse.GetProperty("msg").GetString();
            Assert.That(message, Is.EqualTo("Unable to delete this story spoiler!"));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }



        [OneTimeTearDown]
        public void TearDown()
        {
            _client.Dispose();
        }
    }
}