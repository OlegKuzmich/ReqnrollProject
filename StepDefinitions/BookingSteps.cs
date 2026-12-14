using NUnit.Framework;
using RestSharp;
using Newtonsoft.Json.Linq;
using Reqnroll;

namespace ReqnrollProject.StepDefinitions
{
    [Binding]
    public class BookingSteps
    {
        private readonly RestClient _client = new RestClient("https://restful-booker.herokuapp.com");
        private RestResponse? _response;
        private string? _token;
        private int _bookingId;

        [Given(@"я маю дійсний токен авторизації")]
        public void GivenIHaveValidAuthenticationToken()
        {
            var request = new RestRequest("/auth", Method.Post);
            request.AddJsonBody(new { username = "admin", password = "password123" });

            var response = _client.Execute(request);
            Assert.That(response.Content, Is.Not.Null, "Відповідь від сервера порожня");

            var json = JObject.Parse(response.Content!);
            _token = json["token"]?.ToString();
            Console.WriteLine(_token);

            Assert.That(_token, Is.Not.Null, "Токен не отримано");


        }

        [Given(@"я створюю нове бронювання з ім'ям ""(.*)"" та прізвищем ""(.*)""")]
        [When(@"я створюю нове бронювання з ім'ям ""(.*)"" та прізвищем ""(.*)""")]
        public void WhenICreateANewBooking(string firstName, string lastName)
        {
            var request = new RestRequest("/booking", Method.Post);
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(new
            {
                firstname = firstName,
                lastname = lastName,
                totalprice = 150,
                depositpaid = true,
                bookingdates = new { checkin = "2026-11-01", checkout = "2026-11-10" },
                additionalneeds = "Breakfast"
            });

            _response = _client.Execute(request);
            if (_response.IsSuccessful && _response.Content != null)
            {
                var json = JObject.Parse(_response.Content);
                _bookingId = (int)(json["bookingid"] ?? 0);
            }
        }

        [Then(@"бронювання має бути успішно створено зі статус-кодом (\d+)")]
        public void ThenTheBookingShouldBeCreated(int statusCode)
        {
            Assert.That(_response, Is.Not.Null);
            Assert.That((int)_response!.StatusCode, Is.EqualTo(statusCode));
            Assert.That(_bookingId, Is.GreaterThan(0));
        }

        [When(@"я отримую створене бронювання за ID")]
        public void WhenIRetrieveTheCreatedBookingByID()
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Get);
            request.AddHeader("Accept", "application/json");
            _response = _client.Execute(request);
        }

        [Then(@"ім'я в отриманому бронюванні має бути ""(.*)""")]
        public void ThenTheRetrievedBookingFirstnameShouldBe(string expectedName)
        {
            Assert.That(_response, Is.Not.Null);
            Assert.That((int)_response!.StatusCode, Is.EqualTo(200));
            var json = JObject.Parse(_response.Content!);
            Assert.That(json["firstname"]?.ToString(), Is.EqualTo(expectedName));
        }

        [When(@"я оновлюю ім'я в бронюванні на ""(.*)""")]
        public void WhenIUpdateTheBookingFirstnameTo(string newName)
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Put);
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", $"token={_token}");
            request.AddJsonBody(new
            {
                firstname = newName,
                lastname = "Petrenko",
                totalprice = 150,
                depositpaid = true,
                bookingdates = new { checkin = "2026-11-01", checkout = "2026-11-10" },
                additionalneeds = "Breakfast"
            });

            _response = _client.Execute(request);
        }

        [Then(@"ім'я в оновленому бронюванні має бути ""(.*)""")]
        public void ThenTheUpdatedBookingFirstnameShouldBe(string expectedName)
        {
            Assert.That(_response, Is.Not.Null);
            Assert.That((int)_response!.StatusCode, Is.EqualTo(200));
            var json = JObject.Parse(_response.Content!);
            Assert.That(json["firstname"]?.ToString(), Is.EqualTo(expectedName));
        }

        [When(@"я видаляю бронювання")]
        public void WhenIDeleteTheBooking()
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Delete);
            request.AddHeader("Cookie", $"token={_token}");
            _response = _client.Execute(request);
        }

        [Then(@"бронювання має бути видалено зі статус-кодом (\d+)")]
        public void ThenTheBookingShouldBeDeleted(int statusCode)
        {
            Assert.That(_response, Is.Not.Null);
            Assert.That((int)_response!.StatusCode, Is.EqualTo(statusCode));
        }
    }
}