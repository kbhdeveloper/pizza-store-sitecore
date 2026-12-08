using System;
using System.Linq;
using System.Web.Mvc;
using SampleMvc.Models;
using SampleMvc.Services;

namespace SampleMvc.Controllers
{
  /// <summary>
  /// Form post endpoints, routed at /pizza-api/{action}.
  /// </summary>
  public class PizzaApiController : Controller
  {
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult AddToCart(string pizzaId, string size, int quantity = 1)
    {
      var pizza = PizzaRepository.Get(pizzaId);
      if (pizza == null) return Redirect("/");

      size = PizzaSizes.Normalize(size);
      quantity = Math.Max(1, Math.Min(quantity, 20));

      var cart = CartService.Current;
      var line = cart.Lines.FirstOrDefault(l => l.PizzaId == pizza.Id && l.Size == size);
      if (line == null)
      {
        cart.Lines.Add(new CartLine
        {
          PizzaId = pizza.Id,
          Name = pizza.Title,
          Size = size,
          UnitPrice = pizza.PriceFor(size),
          Quantity = quantity
        });
      }
      else
      {
        line.Quantity = Math.Min(line.Quantity + quantity, 20);
      }

      CartService.Flash = string.Format("{0} x {1} ({2}) added to your cart.", quantity, pizza.Title, size);
      return Redirect("/#menu");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult UpdateCart(string key, int quantity)
    {
      var cart = CartService.Current;
      var line = cart.Lines.FirstOrDefault(l => l.Key == key);
      if (line != null)
      {
        if (quantity <= 0) cart.Lines.Remove(line);
        else line.Quantity = Math.Min(quantity, 20);
      }
      return Redirect("/cart");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult RemoveFromCart(string key)
    {
      CartService.Current.Lines.RemoveAll(l => l.Key == key);
      CartService.Flash = "Item removed from your cart.";
      return Redirect("/cart");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult PlaceOrder(CheckoutModel form)
    {
      var cart = CartService.Current;
      if (!cart.Lines.Any()) return Redirect("/cart");

      form = form ?? new CheckoutModel();
      form.Errors.Clear();
      if (string.IsNullOrWhiteSpace(form.Name)) form.Errors.Add("Name is required.");
      if (string.IsNullOrWhiteSpace(form.Phone)) form.Errors.Add("Phone is required.");
      if (string.IsNullOrWhiteSpace(form.Address)) form.Errors.Add("Delivery address is required.");
      if (string.IsNullOrWhiteSpace(form.City)) form.Errors.Add("City is required.");
      if (string.IsNullOrWhiteSpace(form.CardName)) form.Errors.Add("Name on card is required.");

      if (!form.Errors.Any())
      {
        var payment = DummyPaymentGateway.Charge(cart.Total, form.CardNumber, form.Expiry, form.Cvv);
        if (!payment.Success)
        {
          form.Errors.Add("Payment failed: " + payment.Message);
        }
        else
        {
          var digits = new string((form.CardNumber ?? string.Empty).Where(char.IsDigit).ToArray());
          var order = new Order
          {
            OrderNumber = "PZ-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999),
            PlacedAt = DateTime.Now,
            CustomerName = form.Name,
            Phone = form.Phone,
            Email = form.Email,
            DeliveryAddress = string.Format("{0}, {1} {2}", form.Address, form.City, form.PostalCode).Trim(),
            Lines = cart.Lines.ToList(),
            Subtotal = cart.Subtotal,
            DeliveryFee = cart.DeliveryFee,
            Tax = cart.Tax,
            Total = cart.Total,
            CardLast4 = digits.Substring(digits.Length - 4),
            TransactionId = payment.TransactionId
          };

          Sitecore.Diagnostics.Log.Info(string.Format("[PizzaStore] Order {0} placed by {1}, total {2:0.00}, txn {3}",
            order.OrderNumber, order.CustomerName, order.Total, order.TransactionId), this);

          CartService.LastOrder = order;
          CartService.Clear();
          return Redirect("/confirmation");
        }
      }

      form.CardNumber = null;
      form.Cvv = null;
      CartService.PendingCheckout = form;
      return Redirect("/checkout");
    }
  }
}
