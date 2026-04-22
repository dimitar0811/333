using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;
using MovieApiTests.Models;

namespace MovieApiTests.Tests
{
    [TestFixture]
    public class MovieTests
    {
        private RestClient client;
        private static string? LastCreatedId;

        private const string BaseUrl = "http://144.91.123.158:5000/";
        private const string Token = "test";

        [OneTimeSetUp]
        public void Setup()
        {
            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(Token)
            };

            client = new RestClient(options);
        }

        [Test, Order(1)]
        public void CreateMovie()
        {
            var movie = new MovieDTO
            {
                Title = "Titanic",
                Description = "Nice movie"
            };

            var request = new RestRequest("/api/Movie/Create", Method.Post);
            request.AddJsonBody(movie);

            var response = client.Execute(request);
            var data = JsonSerializer.Deserialize<APIResponseDTO>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data!.Movie.Id, Is.Not.Null.And.Not.Empty);

            LastCreatedId = data.Movie.Id;
        }
    }
}