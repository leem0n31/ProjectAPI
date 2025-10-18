using DataAccess.Interfaces;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public class RoleAssignmentRepository : RepositoryBase<НазначенияРолей>, IRoleAssignmentRepository
    {
        public RoleAssignmentRepository(Proect1Context repositoryContext)
            : base(repositoryContext)
        {
        }
    }
}