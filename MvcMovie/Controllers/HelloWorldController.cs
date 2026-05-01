using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace MvcMovie.Controllers
{
    public class HelloWorldController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public string Welcome()
        {
            return "WELCOME ----- ";
        }
        public string ParamMethod(string name)
        { 
            return HtmlEncoder.Default.Encode($"param:{name}");

        }
    }
}
