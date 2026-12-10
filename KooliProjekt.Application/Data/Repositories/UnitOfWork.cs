namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(
            ApplicationDbContext dbContext,
            IUserRepository userRepository,
            ITournamentRepository tournamentRepository,
            ITeamRepository teamRepository,
            IMatchRepository matchRepository,
            IPredictionRepository predictionRepository)
        {
            _dbContext = dbContext;
            UserRepository = userRepository;
            TournamentRepository = tournamentRepository;
            TeamRepository = teamRepository;
            MatchRepository = matchRepository;
            PredictionRepository = predictionRepository;
        }

        public IUserRepository UserRepository { get; }
        public ITournamentRepository TournamentRepository { get; }
        public ITeamRepository TeamRepository { get; }
        public IMatchRepository MatchRepository { get; }
        public IPredictionRepository PredictionRepository { get; }

        public void BeginTransaction()
        {
            _dbContext.Database.BeginTransaction();
        }

        public void Commit()
        {
            _dbContext.SaveChanges();
            _dbContext.Database.CommitTransaction();
        }

        public void Rollback()
        {
            _dbContext.Database.RollbackTransaction();
        }
    }
}
