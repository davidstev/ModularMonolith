namespace Submission.Persistence
{
    public class Repository<TEntity>(SubmissionDbContext dbContext) : Blocks.EntityFramework.Repository<SubmissionDbContext, TEntity>(dbContext) where TEntity : class, Blocks.Domain.IEntity
    {
    }
}
