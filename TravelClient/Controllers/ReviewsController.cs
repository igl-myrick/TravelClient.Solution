using TravelClient.Models;
using Microsoft.AspNetCore.Mvc;

namespace TravelClient.Controllers;

public class ReviewsController : Controller
{
  public IActionResult Index()
  {
    string jwt = Request.Cookies["jwtCookie"];
    List<Review> reviews = Review.GetReviews(jwt);
    return View(reviews);
  }

  public IActionResult Details(int id)
  {
    string jwt = Request.Cookies["jwtCookie"];
    Review review = Review.GetDetails(jwt, id);
    return View(review);
  }

  public ActionResult Create()
  {
    return View();
  }

  [HttpPost]
  public ActionResult Create(Review review)
  {
    string jwt = Request.Cookies["jwtCookie"];
    Review.Post(jwt, review);
    return RedirectToAction("Index");
  }

  public ActionResult Edit(int id)
  {
    string jwt = Request.Cookies["jwtCookie"];
    Review review = Review.GetDetails(jwt, id);
    return View(review);
  }

  [HttpPost]
  public ActionResult Edit(Review review)
  {
    string jwt = Request.Cookies["jwtCookie"];
    Review.Put(jwt, review);
    return RedirectToAction("Details", new { id = review.ReviewId });
  }
  
  public ActionResult Delete(int id)
  {
    string jwt = Request.Cookies["jwtCookie"];
    Review review = Review.GetDetails(jwt, id);
    return View(review);
  }

  [HttpPost, ActionName("Delete")]
  public ActionResult DeleteConfirmed(int id)
  {
    string jwt = Request.Cookies["jwtCookie"];
    Review.Delete(jwt, id);
    return RedirectToAction("Index");
  }

  public ActionResult Random()
  {
    string jwt = Request.Cookies["jwtCookie"];
    Review review = Review.GetRandom(jwt);
    return View(review);
  }
}