using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;
using RestSharp;

namespace ReqnrollProject.StepDefinitions
{
    [Binding]
    public class DogsSteps
    {
        private readonly RestClient _client = new RestClient("https://dog.ceo/api");
        private RestResponse? _response;

        [When(@"я надсилаю GET-запит до Dogs API на ""(.*)""")]
        public void WhenISendGetRequestToDogsApi(string endpoint)
        {
            var request = new RestRequest(endpoint, Method.Get);
            _response = _client.Execute(request);
        }

        [Then(@"статус-код відповіді Dogs API має бути (\d+)")]
        public void ThenStatusCodeShouldBe(int expectedStatusCode)
        {
            Assert.That(_response, Is.Not.Null, "Відповідь від сервера не отримано");
            Assert.That((int)_response!.StatusCode, Is.EqualTo(expectedStatusCode));
        }

        [Then(@"поле status у відповіді має бути ""(.*)""")]
        public void ThenStatusFieldShouldBe(string expectedStatus)
        {
            Assert.That(_response?.Content, Is.Not.Null.And.Not.Empty);
            var json = JObject.Parse(_response!.Content!);
            string? actualStatus = json["status"]?.ToString();

            Assert.That(actualStatus, Is.EqualTo(expectedStatus));
        }

        [Then(@"відповідь має містити посилання на зображення")]
        public void ThenResponseShouldContainImageUrl()
        {
            Assert.That(_response?.Content, Is.Not.Null.And.Not.Empty);
            var json = JObject.Parse(_response!.Content!);
            string? imageUrl = json["message"]?.ToString();

            Assert.That(imageUrl, Is.Not.Null.And.Not.Empty);
            Assert.That(imageUrl, Does.StartWith("https://"), "Посилання на зображення некоректне");
            Console.WriteLine($"Отримане фото: {imageUrl}");
        }
    }
}