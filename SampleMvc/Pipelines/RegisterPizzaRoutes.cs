using System.Web.Mvc;
using System.Web.Routing;
using Sitecore.Pipelines;

namespace SampleMvc.Pipelines
{
  public class RegisterPizzaRoutes
  {
    public void Process(PipelineArgs args)
    {
      RouteTable.Routes.MapRoute(
        "PizzaApi",
        "pizza-api/{action}",
        new { controller = "PizzaApi" },
        new[] { "SampleMvc.Controllers" });
    }
  }
}
