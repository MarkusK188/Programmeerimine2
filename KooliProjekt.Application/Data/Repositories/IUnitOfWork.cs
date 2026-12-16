namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        IAssignmentRepository AssignmentRepository { get; }

        IAttachementRepository AttachementRepository { get; }

        IProjectRepository ProjectRepository { get; }

        ITeamRepository TeamRepository { get; }

        IUserRepository UserRepository { get; }

        IWorkLogRepository WorkLogRepository { get; }

        void BeginTransaction();

        void Commit();

        void Rollback();
    }
}