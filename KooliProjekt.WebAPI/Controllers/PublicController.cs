using System.IO;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace KooliProjekt.WebAPI.Controllers
{
    // Lõppkasutaja (osaleja) avalik API.
    // Pärineb ApiControllerBase'ist: kõik toimingud nõuavad sisselogimist (JWT), välja arvatud registreerimine.
    // Kasutajat EI anta kunagi kliendilt: iga handler tuvastab kasutaja tokenist (IUserProvider)
    // ja töötab ainult selle kasutaja andmetega või avaliku infoga (turniirid, mängud, edetabel).
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ---------- Konto ja profiil ----------

        // Registreeru kasutajaks (ainus toiming, mis ei nõua sisselogimist)
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        // Vaata oma profiili
        [HttpGet("myprofile")]
        public async Task<IActionResult> MyProfile()
        {
            var result = await _mediator.Send(new MyProfileQuery());

            return Result(result);
        }

        // Muuda oma profiili andmeid (nimi, e-post)
        [HttpPut("updatemyprofile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateMyProfileCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        // Vaheta oma parooli
        [HttpPost("changemypassword")]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangeMyPasswordCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        // ---------- Turniirid, mängud ja võistkonnad (avalik info) ----------

        // Sirvi turniire (valikuline otsing nime järgi)
        [HttpGet("tournaments")]
        public async Task<IActionResult> BrowseTournaments(int page = 1, int pageSize = 10, string search = null)
        {
            var query = new BrowseTournamentsQuery
            {
                Page = page,
                PageSize = pageSize,
                Search = search
            };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        // Vaata ühe turniiri mänge koos oma ennustustega
        [HttpGet("tournament/{id}")]
        public async Task<IActionResult> TournamentDetails(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new TournamentDetailsQuery { Id = id });

            return Result(result);
        }

        // Vaata mänge, millele saab veel ennustada (valikuliselt ainult need, millele pole veel ennustanud)
        [HttpGet("upcomingmatches")]
        public async Task<IActionResult> UpcomingMatches(
            int page = 1,
            int pageSize = 10,
            int? tournamentId = null,
            bool onlyWithoutMyPrediction = false)
        {
            var query = new UpcomingMatchesQuery
            {
                Page = page,
                PageSize = pageSize,
                TournamentId = tournamentId,
                OnlyWithoutMyPrediction = onlyWithoutMyPrediction
            };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        // Vaata ühe mängu andmeid koos oma ennustusega
        [HttpGet("match/{id}")]
        public async Task<IActionResult> MatchDetails(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new MatchDetailsQuery { Id = id });

            return Result(result);
        }

        // Võistkonna lipp (pilt). 404, kui võistkonda või lippu pole.
        [HttpGet("teamflag/{teamId}")]
        public async Task<IActionResult> TeamFlag(int teamId)
        {
            if (teamId <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new TeamFlagQuery { TeamId = teamId });

            // Valideerimisviga (400) või lippu pole (404)
            if (result.HasErrors || result.Value == null)
            {
                return Result(result);
            }

            var contentTypeProvider = new FileExtensionContentTypeProvider();
            if (!contentTypeProvider.TryGetContentType(result.Value.FileName, out var contentType))
            {
                contentType = "application/octet-stream";
            }

            // File() sulgeb voo pärast vastuse saatmist
            return File(result.Value.Content, contentType);
        }

        // ---------- Ennustused ----------

        // Tee mängule ennustus
        [HttpPost("makeprediction")]
        public async Task<IActionResult> MakePrediction([FromBody] MakePredictionCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        // Muuda oma ennustust (kuni mängu alguseni)
        [HttpPut("changemyprediction")]
        public async Task<IActionResult> ChangeMyPrediction([FromBody] ChangeMyPredictionCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        // Tühista oma ennustus (kuni mängu alguseni)
        [HttpDelete("cancelmyprediction/{predictionId}")]
        public async Task<IActionResult> CancelMyPrediction(int predictionId)
        {
            var result = await _mediator.Send(new CancelMyPredictionCommand { PredictionId = predictionId });

            return Result(result);
        }

        // ---------- Ajalugu, punktid ja edetabel ----------

        // Minu ennustuste ajalugu. filter: All (vaikimisi), Upcoming, Past
        [HttpGet("mypredictions")]
        public async Task<IActionResult> MyPredictions(int page = 1, int pageSize = 10, MyPredictionsFilter filter = MyPredictionsFilter.All)
        {
            var query = new MyPredictionsQuery
            {
                Page = page,
                PageSize = pageSize,
                Filter = filter
            };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        // Vaata ühte oma ennustust (teise kasutaja ennustus annab 404)
        [HttpGet("myprediction/{id}")]
        public async Task<IActionResult> MyPrediction(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new MyPredictionQuery { Id = id });

            return Result(result);
        }

        // Minu punktid, ennustuste arv ja koht edetabelis
        [HttpGet("mystatistics")]
        public async Task<IActionResult> MyStatistics()
        {
            var result = await _mediator.Send(new MyStatisticsQuery());

            return Result(result);
        }

        // Edetabel (nimed ja punktid)
        [HttpGet("leaderboard")]
        public async Task<IActionResult> Leaderboard(int page = 1, int pageSize = 10)
        {
            var query = new LeaderboardQuery
            {
                Page = page,
                PageSize = pageSize
            };
            var result = await _mediator.Send(query);

            return Result(result);
        }
    }
}
