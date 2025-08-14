using Microsoft.AspNetCore.Mvc;
using TravelClient.Models;

namespace TravelClient.Controllers;

public class AccountController : Controller
{
  public ActionResult Index()
  {
    return View();
  }

  public IActionResult Register()
  {
    return View();
  }

  [HttpPost]
  public ActionResult Register(RegisterViewModel model)
  {
    if (!ModelState.IsValid)
    {
      return View(model);
    }
    else
    {
      RegisterViewModel.Register(model);
      return RedirectToAction("Index");
    }
  }

  public ActionResult Login()
  {
    return View();
  }

  [HttpPost]
  public ActionResult Login(LoginViewModel model)
  {
    string result = LoginViewModel.Login(model).Result;
    if (result.Contains("Error"))
    {
      ModelState.AddModelError("", result);
      return View(model);
    }
    else
    {
      SetJWTCookie(result);
      return RedirectToAction("Index");
    }
  }

  private void SetJWTCookie(string token)
  {
    CookieOptions cookieOptions = new CookieOptions
    {
      HttpOnly = true,
      Expires = DateTime.Now.AddMinutes(10)
    };
    Response.Cookies.Append("jwtCookie", token, cookieOptions);
  }
}