namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(
            ApplicationDbContext dbContext,
            IAssignmentRepository assignmentRepository,
            IAttachementRepository attachementRepository,
            IProjectRepository projectRepository,
            ITeamRepository teamRepository,
            IUserRepository userRepository,
            IWorkLogRepository workLogRepository)
        {
            _dbContext = dbContext;

            AssignmentRepository = assignmentRepository;
            AttachementRepository = attachementRepository;
            ProjectRepository = projectRepository;
            TeamRepository = teamRepository;
            UserRepository = userRepository;
            WorkLogRepository = workLogRepository;
        }

        public IAssignmentRepository AssignmentRepository { get; }

        public IAttachementRepository AttachementRepository { get; }

        public IProjectRepository ProjectRepository { get; }

        public ITeamRepository TeamRepository { get; }

        public IUserRepository UserRepository { get; }

        public IWorkLogRepository WorkLogRepository { get; }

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