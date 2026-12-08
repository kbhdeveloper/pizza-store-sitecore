using System;
using System.Collections.Generic;
using System.Linq;

namespace SampleMvc.Models
{
  public class Pizza
  {
    public string Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Badge { get; set; }
    public string ImageUrl { get; set; }

    public decimal PriceFor(string size)
    {
      return Math.Round(Price * PizzaSizes.Multiplier(size), 2);
    }
  }

  public static class PizzaSizes
  {
    public static readonly string[] All = { "Small", "Medium", "Large" };

    public static decimal Multiplier(string size)
    {
      switch (size)
      {
        case "Small": return 0.8m;
        case "Large": return 1.3m;
        default: return 1.0m;
      }
    }

    public static string Normalize(string size)
    {
      return All.FirstOrDefault(s => string.Equals(s, size, StringComparison.OrdinalIgnoreCase)) ?? "Medium";
    }
  }

  [Serializable]
  public class CartLine
  {
    public string PizzaId { get; set; }
    public string Name { get; set; }
    public string Size { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string Key { get { return PizzaId + "|" + Size; } }
    public decimal Total { get { return UnitPrice * Quantity; } }
  }

  [Serializable]
  public class Cart
  {
    public const decimal TaxRate = 0.13m;
    public const decimal DeliveryCharge = 2.99m;

    public Cart()
    {
      Lines = new List<CartLine>();
    }

    public List<CartLine> Lines { get; set; }
    public int Count { get { return Lines.Sum(l => l.Quantity); } }
    public decimal Subtotal { get { return Lines.Sum(l => l.Total); } }
    public decimal DeliveryFee { get { return Lines.Any() ? DeliveryCharge : 0m; } }
    public decimal Tax { get { return Math.Round(Subtotal * TaxRate, 2); } }
    public decimal Total { get { return Subtotal + DeliveryFee + Tax; } }
  }

  [Serializable]
  public class CheckoutModel
  {
    public CheckoutModel()
    {
      Errors = new List<string>();
    }

    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string PostalCode { get; set; }
    public string CardName { get; set; }
    public string CardNumber { get; set; }
    public string Expiry { get; set; }
    public string Cvv { get; set; }
    public List<string> Errors { get; set; }
  }

  [Serializable]
  public class Order
  {
    public string OrderNumber { get; set; }
    public DateTime PlacedAt { get; set; }
    public string CustomerName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string DeliveryAddress { get; set; }
    public List<CartLine> Lines { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public string CardLast4 { get; set; }
    public string TransactionId { get; set; }
  }

  public class CheckoutViewModel
  {
    public Cart Cart { get; set; }
    public CheckoutModel Form { get; set; }
  }
}
