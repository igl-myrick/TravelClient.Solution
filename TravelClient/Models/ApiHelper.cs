using RestSharp;
using RestSharp.Authenticators;

namespace TravelClient.Models
{
  public class ApiHelper
  {
    private static RestClient Authenticate(string jwt)
    {
      JwtAuthenticator authenticator = new JwtAuthenticator(jwt);
      RestClientOptions options = new RestClientOptions("http://localhost:5000/");
      RestClient client = new RestClient(options);
      client.Authenticator = new JwtAuthenticator(jwt);
      return client;
    }

    public static async Task<string> GetAll(string jwt)
    {
      RestClient client = Authenticate(jwt);
      RestRequest request = new RestRequest($"api/reviews", Method.Get);
      RestResponse response = await client.GetAsync(request);
      return response.Content;
    }

    public static async Task<string> Get(string jwt, int id)
    {
      RestClient client = Authenticate(jwt);
      RestRequest request = new RestRequest($"api/reviews/{id}", Method.Get);
      RestResponse response = await client.GetAsync(request);
      return response.Content;
    }

    public static async Task<string> GetRandom(string jwt)
    {
      RestClient client = Authenticate(jwt);
      RestRequest request = new RestRequest($"api/reviews/random", Method.Get);
      RestResponse response = await client.GetAsync(request);
      return response.Content;
    }

    public static async Task<string> GetMostPopular(string jwt)
    {
      RestClient client = Authenticate(jwt);
      RestRequest request = new RestRequest($"api/reviews/popular", Method.Get);
      RestResponse response = await client.GetAsync(request);
      return response.Content;
    }

    public static async Task<string> GetHighestRated(string jwt)
    {
      RestClient client = Authenticate(jwt);
      RestRequest request = new RestRequest($"api/reviews/highest-rated", Method.Get);
      RestResponse response = await client.GetAsync(request);
      return response.Content;
    }

    public static async void Post(string jwt, string newReview)
    {
      RestClient client = Authenticate(jwt);
      RestRequest request = new RestRequest($"api/reviews", Method.Post);
      request.AddHeader("Content-Type", "application/json");
      request.AddJsonBody(newReview);
      await client.PostAsync(request);
    }

    public static async void Put(string jwt, int id, string newReview)
    {
      RestClient client = Authenticate(jwt);
      RestRequest request = new RestRequest($"api/reviews/{id}", Method.Put);
      request.AddHeader("Content-Type", "application/json");
      request.AddJsonBody(newReview);
      await client.PutAsync(request);
    }

    public static async void Delete(string jwt, int id)
    {
      RestClient client = Authenticate(jwt);
      RestRequest request = new RestRequest($"api/reviews/{id}", Method.Delete);
      request.AddHeader("Content-Type", "application/json");
      await client.DeleteAsync(request);
    }

    public static async void Register(string newUser)
    {
      RestClient client = new RestClient("http://localhost:5000/");
      RestRequest request = new RestRequest($"api/auth/register", Method.Post);
      request.AddHeader("Content-Type", "application/json");
      request.AddJsonBody(newUser);
      await client.PostAsync(request);
    }

    public static async Task<string> Login(string user)
    {
      RestClient client = new RestClient("http://localhost:5000/");
      RestRequest request = new RestRequest($"api/auth/login", Method.Post);
      request.AddHeader("Content-Type", "application/json");
      request.AddJsonBody(user);
      var response = await client.PostAsync(request);
      if (response.Content.StartsWith("Error"))
      {
        return response.Content;
      }
      else
      {
        return response.Content.Trim('"');
      }
    }
  }
}