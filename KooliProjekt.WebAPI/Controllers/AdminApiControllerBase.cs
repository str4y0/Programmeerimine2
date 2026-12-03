using Microsoft.AspNetCore.Authorization;

namespace KooliProjekt.WebAPI.Controllers
{
    // Kõik halduse (admin) kontrollerid pärinevad sellest klassist.
    // Ligipääs on ainult kasutajatel, kelle tokenis on roll "Admin"
    // (see lisatakse tokenisse AuthenticateCommandHandler'is, kui User.IsAdmin == true).
    // Lisaks siin määratud rollile kehtib ka ApiControllerBase'i [Authorize] (peab olema sisse logitud).
    [Authorize(Roles = "Admin")]
    public abstract class AdminApiControllerBase : ApiControllerBase
    {
    }
}
