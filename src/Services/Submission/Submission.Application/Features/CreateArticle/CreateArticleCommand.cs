using Articles.Abstractions;
using Articles.Abstractions.Enums;
using Blocks.Domain;
using FluentValidation;
using MediatR;
using System.Text.Json.Serialization;

namespace Submission.Application.Features.CreateArticle
{
    public record CreateArticleCommand(int JournalId, string Title, string Scope, ArticleType ArticleType) : IAuditableAction,  IRequest<IdResponse>
    {
        [JsonIgnore]
        public DateTime CreatedOn => DateTime.UtcNow;
        [JsonIgnore]
        public int CreatedById { get; set; }
    }

 

    public class CreateArticleCommandValidator : AbstractValidator<CreateArticleCommand>
    {
        public CreateArticleCommandValidator()
        {
            RuleFor(x => x.JournalId).GreaterThan(0).WithMessage("Invalid JournalId");
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200).WithMessage("Title Can Not Be Empty");
            RuleFor(x => x.Scope).NotEmpty().MaximumLength(1000).WithMessage("Scope Can Not Be Empty");
           // RuleFor(x => x.ArticleType).GreaterThan(0);
        }
    }
}
