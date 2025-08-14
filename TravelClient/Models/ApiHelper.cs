using RestSharp;
using RestSharp.Authenticators;

namespace TravelClient.Models
{
  public class ApiHelper
  {
    public static async Task<string> GetAll(string jwt)
    {
      JwtAuthenticator authenticator = new JwtAuthenticator(jwt);
      RestClientOptions options = new RestClientOptions("http://localhost:5000/");
      RestClient client = new RestClient(options);
      client.Authenticator = new JwtAuthenticator(jwt);
      RestRequest request = new RestRequest($"api/reviews", Method.Get);
      RestResponse response = await client.GetAsync(request);
      return response.Content;
    }

    public static async Task<string> Get(int id)
    {
      RestClient client = new RestClient("http://localhost:5000/");
      RestRequest request = new RestRequest($"api/reviews/{id}", Method.Get);
      RestResponse response = await client.GetAsync(request);
      return response.Content;
    }

    public static async void Post(string newReview)
    {
      RestClient client = new RestClient("http://localhost:5000/");
      RestRequest request = new RestRequest($"api/reviews", Method.Post);
      request.AddHeader("Content-Type", "application/json");
      request.AddJsonBody(newReview);
      await client.PostAsync(request);
    }

    public static async void Put(int id, string newReview)
    {
      RestClient client = new RestClient("http://localhost:5000/");
      RestRequest request = new RestRequest($"api/reviews/{id}", Method.Put);
      request.AddHeader("Content-Type", "application/json");
      request.AddJsonBody(newReview);
      await client.PutAsync(request);
    }

    public static async void Delete(int id)
    {
      RestClient client = new RestClient("http://localhost:5000/");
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