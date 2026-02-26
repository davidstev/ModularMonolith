using Blocks.Domain;
using Submission.Domain.ValueObjects;
using System.Net.Mail;

namespace Submission.Domain.Entities;

public partial class Person : IEntity
{
    public int Id { get; init; }

    public required string Title { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string FullName => FirstName + " " + LastName;

   
    public required EmailAddress Email { get; init; }
    public required string Affiliation { get; init; }

    public int? UserId { get; init; }

    public IReadOnlyCollection<ArticleActor> ArticleActors { get; private set; } = new HashSet<ArticleActor>();

    public string TypeDiscriminator { get; init; } = null!; // EF discriminator
}