using System.Web.Mvc;
using SampleMvc.Models;
using SampleMvc.Services;

namespace SampleMvc.Controllers
{
  /// <summary>
  /// Sitecore controller renderings for the pizza store pages.
  /// </summary>
  public class PizzaController : Controller
  {
    public ActionResult Menu()
    {
      ViewBag.Flash = CartService.Flash;
      return View("~/Views/Pizza/Menu.cshtml", PizzaRepository.GetAll());
    }

    public ActionResult Cart()
    {
      ViewBag.Flash = CartService.Flash;
      return View("~/Views/Pizza/Cart.cshtml", CartService.Current);
    }

    public ActionResult Checkout()
    {
      var model = new CheckoutViewModel
      {
        Cart = CartService.Current,
        Form = CartService.PendingCheckout ?? new CheckoutModel()
      };
      return View("~/Views/Pizza/Checkout.cshtml", model);
    }

    public ActionResult Confirmation()
    {
      return View("~/Views/Pizza/Confirmation.cshtml", CartService.LastOrder);
    }
  }
}
