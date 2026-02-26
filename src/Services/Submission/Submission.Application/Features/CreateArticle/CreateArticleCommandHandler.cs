using Articles.Abstractions;
using Articles.Abstractions.Enums;
using Blocks.EntityFramework;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Submission.Domain.Entities;
using Submission.Persistence;

namespace Submission.Application.Features.CreateArticle
{
    internal class CreateArticleCommandHandler(Repository<Journal> _journalRepository) : IRequestHandler<CreateArticleCommand, IdResponse>
    {
        public async Task<IdResponse> Handle(CreateArticleCommand command, CancellationToken ct)
        {
            var journal = await _journalRepository.FindByIdOrThrowAsync(command.JournalId);

            var article = journal.CreateArticle(command.Title, command.Scope, command.ArticleType);

            await AssignCurrentUserAsAuthor(article, command);

            await _journalRepository.SaveChangesAsync(ct);

            return new IdResponse(article.Id);
        }

        private async Task AssignCurrentUserAsAuthor(Article article, CreateArticleCommand command)
        {
            var author = _journalRepository.Context.Authors.SingleOrDefaultAsync(e => e.UserId == command.CreatedById).Result;
            if (author is not null)
                article.AssignAuthor(author, [ContributionArea.OriginalDraft], isCorrespondingAuthor: true);
        }
    }
}
