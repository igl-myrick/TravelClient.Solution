using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace TravelClient.Models
{
  public class LoginViewModel
  {
    [Required]
    [Display(Name = "Username")]
    public string Username { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    public static async Task<string> Login(LoginViewModel model)
    {
      string jsonUser = JsonConvert.SerializeObject(model);
      string result = await ApiHelper.Login(jsonUser);
      return result;
    }
  }
}