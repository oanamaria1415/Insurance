using Azure;
using Insurance.Models;
using System.Net.Http.Json;

namespace Insurance.Services
{
    public class ChargesPredictionService : IChargesPredictionService
    {
        private readonly HttpClient _http;

        public ChargesPredictionService(HttpClient http)
        {
            _http = http;
        }

        public async Task<float> PredictAsync(ChargesPredictionViewModel input)
        {
            var payload = new
            {
                Age = input.Age,
                Sex = input.Sex,
                Bmi = input.Bmi,
                Children = input.Children,
                Smoker = input.Smoker,
                Region = input.Region,
                Charges = 0f
            };

            var response = await _http.PostAsJsonAsync("predict", payload);



            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                throw new Exception($"ML API error {(int)response.StatusCode}: {err}");
            }


            var result = await response.Content.ReadFromJsonAsync<PredictResponse>();
            return result?.Score ?? 0f;
        }

        private class PredictResponse
        {
            public float Score { get; set; }
        }
    }
}
