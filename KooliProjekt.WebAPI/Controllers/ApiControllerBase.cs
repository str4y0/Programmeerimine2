using KooliProjekt.Application.Infrastructure.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace KooliProjekt.WebAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]    
    public abstract class ApiControllerBase : Controller
    {
        private static JsonSerializerSettings _serializerSettings =
            new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                // Enumid (MatchStage, UserRole) tekstina, mitte numbrina
                Converters = { new StringEnumConverter() },
#if (DEBUG)
                Formatting = Formatting.Indented,
#endif
                NullValueHandling = NullValueHandling.Ignore
            };

        // Vastus on JSON ja seda ka kliendile teatatakse (Content-Type: application/json).
        // Seda on vaja, et veebileht/äpp (fetch, axios jne) ja .http failid oskaksid vastust JSON-ina lugeda.
        private static IActionResult JsonContent(string serialized, int statusCode)
        {
            return new ContentResult
            {
                Content = serialized,
                ContentType = "application/json",
                StatusCode = statusCode
            };
        }

        protected IActionResult Result(OperationResult result)
        {
            var serialized = JsonConvert.SerializeObject(result, _serializerSettings);

            if (result.HasErrors)
            {
                return JsonContent(serialized, StatusCodes.Status400BadRequest);
            }

            return JsonContent(serialized, StatusCodes.Status200OK);
        }

        protected IActionResult Result<T>(OperationResult<T> result)
        {
            var serialized = JsonConvert.SerializeObject(result, _serializerSettings);

            if (result.HasErrors)
            {
                return JsonContent(serialized, StatusCodes.Status400BadRequest);
            }

            if (result.Value == null)
            {
                return NotFound();
            }

            return JsonContent(serialized, StatusCodes.Status200OK);
        }
    }
}