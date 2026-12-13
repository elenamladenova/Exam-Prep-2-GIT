using System.Net;
using System.Text.Json;
using Exam_Prep_II_The_Foody_System.DTO;
using RestSharp;
using RestSharp.Authenticators;

namespace Exam_Prep_II_The_Foody_System
{
    public class Tests
    {
        private RestClient client = null!;
        private static string foodId = null!;

        private const string UserName = "Ely";
        private const string Password = "123456";

        [OneTimeSetUp]
        public void Setup()
        {
            const string baseUrl = "http://144.91.123.158:81/";
            client = new RestClient(baseUrl);

            var createUserRequest = new RestRequest("/api/User/Create", Method.Post);
            createUserRequest.AddJsonBody(new
            {
                userName = UserName,
                firstName = "Elena",
                midName = "Ivanova",
                lastName = "Mladenova",
                email = "ely@test.com",
                password = Password,
                rePassword = Password
            });
            client.Execute(createUserRequest);

            var authRequest = new RestRequest("/api/User/Authentication", Method.Post);
            authRequest.AddJsonBody(new
            {
                userName = UserName,
                password = Password
            });

            var authResponse = client.Execute(authRequest);
            var accessToken = JsonDocument.Parse(authResponse.Content!)
                .RootElement
                .GetProperty("accessToken")
                .GetString();

            client = new RestClient(new RestClientOptions(baseUrl)
            {
                Authenticator = new JwtAuthenticator(accessToken!)
            });
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public void CreateFood_WithRequiredFields_ShouldReturnCreated()
        {
            var request = new RestRequest("/api/Food/Create", Method.Post);
            var food = new FoodDTO
            {
                Name = "Test Food",
                Description = "Delicious test food description",
                Url = ""
            };
            request.AddJsonBody(food);

            var response = client.Execute(request);
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(responseData?.FoodId, Is.Not.Null.And.Not.Empty);

            foodId = responseData!.FoodId!;
        }

        [Test, Order(2)]
        public void EditFood_Title_ShouldReturnOk()
        {
            var request = new RestRequest($"/api/Food/Edit/{foodId}", Method.Patch);
            request.AddJsonBody(new[]
            {
                new
                {
                    path = "/name",
                    op = "replace",
                    value = "Edited Test Food"
                }
            });

            var response = client.Execute(request);
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseData?.Msg, Is.EqualTo("Successfully edited"));
        }

        [Test, Order(3)]
        public void GetAllFoods_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("/api/Food/All", Method.Get);

            var response = client.Execute(request);
            var foods = JsonSerializer.Deserialize<List<object>>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(foods, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(4)]
        public void DeleteFood_ShouldReturnOk()
        {
            var request = new RestRequest($"/api/Food/Delete/{foodId}", Method.Delete);

            var response = client.Execute(request);
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseData?.Msg, Is.EqualTo("Deleted successfully!"));
        }

        [Test, Order(5)]
        public void CreateFood_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Food/Create", Method.Post);
            request.AddJsonBody(new FoodDTO
            {
                Name = "",
                Description = "",
                Url = ""
            });

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public void EditNonExistingFood_ShouldReturnNotFound()
        {
            var request = new RestRequest("/api/Food/Edit/999999", Method.Patch);
            request.AddJsonBody(new[]
            {
                new
                {
                    path = "/name",
                    op = "replace",
                    value = "Non Existing Food"
                }
            });

            var response = client.Execute(request);
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(responseData?.Msg, Is.EqualTo("No food revues..."));
        }

        [Test, Order(7)]
        public void DeleteNonExistingFood_ShouldReturnNotFound()
        {
            var request = new RestRequest("/api/Food/Delete/999999", Method.Delete);

            var response = client.Execute(request);
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(responseData?.Msg, Is.EqualTo("No food revues..."));
        }
    }
}
