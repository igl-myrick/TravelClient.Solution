using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TravelClient.Models
{
  public class Review
  {
    public int ReviewId { get; set; }
    public string Body { get; set; }
    public int Rating { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
    public string UserName { get; set; }

    public static List<Review> GetReviews(string jwt)
    {
      var apiCallTask = ApiHelper.GetAll(jwt);
      var result = apiCallTask.Result;

      JArray jsonResponse = JsonConvert.DeserializeObject<JArray>(result);
      List<Review> reviewList = JsonConvert.DeserializeObject<List<Review>>(jsonResponse.ToString());

      return reviewList;
    }

    public static Review GetDetails(string jwt, int id)
    {
      var apiCallTask = ApiHelper.Get(jwt, id);
      var result = apiCallTask.Result;

      JObject jsonResponse = JsonConvert.DeserializeObject<JObject>(result);
      Review review = JsonConvert.DeserializeObject<Review>(jsonResponse.ToString());

      return review;
    }

    public static void Post(string jwt, Review review)
    {
      string jsonReview = JsonConvert.SerializeObject(review);
      ApiHelper.Post(jwt, jsonReview);
    }

    public static void Put(string jwt, Review review)
    {
      string jsonReview = JsonConvert.SerializeObject(review);
      ApiHelper.Put(jwt, review.ReviewId, jsonReview);
    }

    public static void Delete(string jwt, int id)
    {
      ApiHelper.Delete(jwt, id);
    }
  }
}