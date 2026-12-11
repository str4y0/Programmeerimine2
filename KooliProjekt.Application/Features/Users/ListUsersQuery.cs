using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQuery : IRequest<OperationResult<PagedResult<UserListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Otsing nime ja e-posti seest
        public string Name { get; set; }
        public string Email { get; set; }

        // Fikseeritud väärtused
        public UserRole? Role { get; set; }
        public bool? IsAdmin { get; set; }

        // Vahemik: kasutaja punktide summa
        public int? TotalPointsFrom { get; set; }
        public int? TotalPointsTo { get; set; }

        // Erijuht: true = kasutaja on vähemalt ühe ennustuse teinud, false = pole ühtegi ennustust teinud
        public bool? HasPredictions { get; set; }
    }
}
