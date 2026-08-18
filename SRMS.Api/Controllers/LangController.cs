using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SRMS.Api.Controllers
{

    [ApiController]
    [Route("/assets/i18n")]
    public class LangController : ControllerBase
    {
        [HttpGet("{lang}.json")]
        public IActionResult GetTranslation(string lang)
        {
            var assembly = typeof(SRMS.Core.ModuleCoreDependencies).Assembly;

            var resourceName = assembly
                .GetManifestResourceNames()
                .FirstOrDefault(x =>
                    x.EndsWith($"i18n.{lang}.json"));

            if (resourceName == null)
                return NotFound(new { message = "Translation not found" });

            using var stream = assembly.GetManifestResourceStream(resourceName);
            using var reader = new StreamReader(stream!);
            var json = reader.ReadToEnd();

            return Content(json, "application/json");
        }
    }

}
