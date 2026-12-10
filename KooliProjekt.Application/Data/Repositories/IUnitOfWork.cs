namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        IUserRepository UserRepository { get; }
        ITournamentRepository TournamentRepository { get; }
        ITeamRepository TeamRepository { get; }
        IMatchRepository MatchRepository { get; }
        IPredictionRepository PredictionRepository { get; }

        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}
