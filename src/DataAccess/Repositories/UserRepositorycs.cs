using DataAccess.Interfaces;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public class UserRepository : RepositoryBase<Пользователи>, IUserRepository
    {
        public UserRepository(Proect1Context repositoryContext)
            : base(repositoryContext)
        {
        }
    }
}