using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using SampleMvc.Models;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;

namespace SampleMvc.Services
{
  public static class PizzaRepository
  {
    public const string DataPath = "/sitecore/content/Pizza Data";
    public const string PizzaTemplateName = "Pizza";

    private static Database Db
    {
      get { return Sitecore.Context.Database ?? Sitecore.Configuration.Factory.GetDatabase("web"); }
    }

    public static List<Pizza> GetAll()
    {
      var folder = Db.GetItem(DataPath);
      if (folder == null) return new List<Pizza>();
      return folder.Children
        .Where(i => i.TemplateName == PizzaTemplateName)
        .Select(Map)
        .ToList();
    }

    public static Pizza Get(string id)
    {
      ID parsed;
      if (!ID.TryParse(id, out parsed)) return null;
      var item = Db.GetItem(parsed);
      return item == null || item.TemplateName != PizzaTemplateName ? null : Map(item);
    }

    private static Pizza Map(Item item)
    {
      decimal price;
      decimal.TryParse(item["Price"], NumberStyles.Number, CultureInfo.InvariantCulture, out price);

      string imageUrl = null;
      ImageField image = item.Fields["Image"];
      if (image != null && image.MediaItem != null)
      {
        imageUrl = Sitecore.Resources.Media.MediaManager.GetMediaUrl(image.MediaItem);
      }

      return new Pizza
      {
        Id = item.ID.ToString(),
        Title = string.IsNullOrEmpty(item["Title"]) ? item.DisplayName : item["Title"],
        Description = item["Description"],
        Price = price,
        Badge = item["Badge"],
        ImageUrl = imageUrl
      };
    }
  }

  public static class CartService
  {
    private const string CartKey = "PizzaCart";
    private const string FlashKey = "PizzaFlash";
    private const string CheckoutKey = "PizzaCheckout";
    private const string OrderKey = "PizzaLastOrder";

    private static HttpSessionStateBase Session
    {
      get
      {
        var ctx = HttpContext.Current;
        return ctx == null || ctx.Session == null ? null : new HttpSessionStateWrapper(ctx.Session);
      }
    }

    public static Cart Current
    {
      get
      {
        var session = Session;
        if (session == null) return new Cart();
        var cart = session[CartKey] as Cart;
        if (cart == null)
        {
          cart = new Cart();
          session[CartKey] = cart;
        }
        return cart;
      }
    }

    public static void Clear()
    {
      if (Session != null) Session.Remove(CartKey);
    }

    public static string Flash
    {
      get { return Take<string>(FlashKey); }
      set { if (Session != null) Session[FlashKey] = value; }
    }

    public static CheckoutModel PendingCheckout
    {
      get { return Take<CheckoutModel>(CheckoutKey); }
      set { if (Session != null) Session[CheckoutKey] = value; }
    }

    public static Order LastOrder
    {
      get { return Session == null ? null : Session[OrderKey] as Order; }
      set { if (Session != null) Session[OrderKey] = value; }
    }

    private static T Take<T>(string key) where T : class
    {
      if (Session == null) return null;
      var value = Session[key] as T;
      Session.Remove(key);
      return value;
    }
  }

  public class PaymentResult
  {
    public bool Success { get; set; }
    public string Message { get; set; }
    public string TransactionId { get; set; }
  }

  /// <summary>
  /// Fake payment gateway for demo purposes. Never charges a real card.
  /// 4000 0000 0000 0002 is always declined; any other Luhn-valid number is approved.
  /// </summary>
  public static class DummyPaymentGateway
  {
    public const string DeclinedCard = "4000000000000002";

    public static PaymentResult Charge(decimal amount, string cardNumber, string expiry, string cvv)
    {
      var digits = new string((cardNumber ?? string.Empty).Where(char.IsDigit).ToArray());

      if (digits.Length < 13 || digits.Length > 19 || !PassesLuhn(digits))
        return Fail("Card number is invalid.");
      if (!IsFutureExpiry(expiry))
        return Fail("Card expiry is invalid or the card has expired (use MM/YY).");
      if (string.IsNullOrEmpty(cvv) || cvv.Length < 3 || cvv.Length > 4 || !cvv.All(char.IsDigit))
        return Fail("CVV must be 3 or 4 digits.");
      if (amount <= 0)
        return Fail("Nothing to charge.");
      if (digits == DeclinedCard)
        return Fail("Payment declined by the bank (test card).");

      return new PaymentResult
      {
        Success = true,
        Message = "Approved",
        TransactionId = "TXN-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant()
      };
    }

    private static PaymentResult Fail(string message)
    {
      return new PaymentResult { Success = false, Message = message };
    }

    private static bool PassesLuhn(string digits)
    {
      var sum = 0;
      var doubleIt = false;
      for (var i = digits.Length - 1; i >= 0; i--)
      {
        var d = digits[i] - '0';
        if (doubleIt)
        {
          d *= 2;
          if (d > 9) d -= 9;
        }
        sum += d;
        doubleIt = !doubleIt;
      }
      return sum % 10 == 0;
    }

    private static bool IsFutureExpiry(string expiry)
    {
      DateTime parsed;
      if (!DateTime.TryParseExact((expiry ?? string.Empty).Trim(), "MM/yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
        return false;
      return parsed.AddMonths(1) > DateTime.Today;
    }
  }
}
