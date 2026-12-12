
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using Story_Spoiler.DTO;
using System.Net;

namespace StorySpoilTests
{
    [TestFixture]
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:100";
        private const string UserName = "Test_1d";
        private const string Password = "123456";

        private static RestClient client = null!;
        private static string storyId = null!;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            using var loginClient = new RestClient(BaseUrl);

            var loginRequest = new RestRequest(
                "/api/User/Authentication", Method.Post);

            loginRequest.AddJsonBody(new
            {
                userName = UserName,
                password = Password
            });

            var loginResponse =
                await loginClient.ExecuteAsync<AuthenticationDTO>(
                    loginRequest);

            Assert.That(loginResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                "Authentication failed");

            Assert.That(loginResponse.Data?.AccessToken,
                Is.Not.Null.And.Not.Empty,
                "Access token is missing");

            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(
                    loginResponse.Data!.AccessToken)
            });
        }

        [Test, Order(1)]
        public async Task CreateStory_WithValidData_ShouldReturnCreated()
        {
            var request = new RestRequest(
                "/api/Story/Create", Method.Post);

            request.AddJsonBody(new StoryDTO
            {
                Title = "New Test Story",
                Description = "Test description for the story",
                Url = ""
            });

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.Created));

            Assert.That(response.Data?.StoryId,
                Is.Not.Null.And.Not.Empty);

            Assert.That(response.Data?.Msg,
                Is.EqualTo("Successfully created!"));

            storyId = response.Data!.StoryId!;
        }

        [Test, Order(2)]
        public async Task EditTheCreatedStory_ShouldReturnSuccessfullyEdited()
        {
            var request = new RestRequest(
                $"/api/Story/Edit/{storyId}", Method.Put);

            request.AddJsonBody(new StoryDTO
            {
                Title = "New Test Story - Edited",
                Description = "Edited test description",
                Url = ""
            });

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data?.Msg,
                Is.EqualTo("Successfully edited"));
        }

        [Test, Order(3)]
        public async Task GetAllStories_ShouldReturnNonEmptyList()
        {
            var request = new RestRequest(
                "/api/Story/All", Method.Get);

            var response =
                await client.ExecuteAsync<List<StoryDTO>>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data,
                Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(4)]
        public async Task DeleteTheCreatedStory_ShouldReturnSuccessfullyDeleted()
        {
            var request = new RestRequest(
                $"/api/Story/Delete/{storyId}", Method.Delete);

            var response =
                await client.ExecuteAsync<string>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Content,
                Does.Contain("Deleted successfully!"));
        }

        [Test, Order(5)]
        public async Task CreateStoryWithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request = new RestRequest(
                "/api/Story/Create", Method.Post);

            request.AddJsonBody(new
            {
                url = ""
            });

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public async Task EditNonExistingStory_ShouldReturnNotFound()
        {
            var request = new RestRequest(
                $"/api/Story/Edit/{Guid.NewGuid()}", Method.Put);

            request.AddJsonBody(new StoryDTO
            {
                Title = "Non-existing story",
                Description = "This story does not exist",
                Url = ""
            });

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound));

            Assert.That(response.Content,
                Does.Contain("No spoilers..."));
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingStory_ShouldReturnBadRequest()
        {
            var request = new RestRequest(
                $"/api/Story/Delete/{Guid.NewGuid()}", Method.Delete);

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));

            Assert.That(response.Content,
                Does.Contain("Unable to delete this story spoiler!"));
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            client?.Dispose();
        }
    }
}
