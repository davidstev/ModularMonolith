using Blocks.Domain;
using Blocks.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Blocks.EntityFramework
{
    public static class RepositoryExtensions
    {

        public static async Task<TEntity> FindByIdOrThrowAsync<TEntity, TContext>(this Repository<TContext, TEntity> repository, int id) 
            where TContext : DbContext 
            where TEntity : class, IEntity
        {
            var entity = await repository.FindByIdAsync(id);

            if(entity is null)
            {
                throw new NotFoundException($"{typeof(TEntity).ToString()} Not Found");
            }

            return entity;
        }
    }
}
