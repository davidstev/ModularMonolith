using Blocks.Domain;

namespace Submission.Domain
{
    public interface IArticleAction : IAuditableAction
    {
        int ArticleId { get; }
    }

    public interface IArticleAction<TActionType> : IAuditableAction<TActionType>, IArticleAction
        where TActionType : Enum
    {
    }
}
