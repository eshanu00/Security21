namespace DataLibrary
{
    public class NotifyAth
    {
        private static readonly string _apiToken = "a5c92mvbsuzbmx4ie6vjffnckvg2co";
        private static readonly string _userKey = "un3aezmmofh86783w38b9w1h6hhp2n";

        public async Task SendAlertAsync(string message) {
            try {
                using var httpClient = new HttpClient();

                var formContent = new MultipartFormDataContent {
                { new StringContent(_userKey), "user" },
                { new StringContent(_apiToken), "token" },
                { new StringContent(message), "message" }
            };

                formContent.Add(new StringContent("Alert From PC !"), "title");

                var response = await httpClient.PostAsync("https://api.pushover.net/1/messages.json", formContent);

                if (!response.IsSuccessStatusCode) {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Pushover API error: {response.StatusCode} - {errorContent}");
                }
            }
            catch (Exception ex) {
                Console.WriteLine("Error !!!");
            }
        }
    }
}
