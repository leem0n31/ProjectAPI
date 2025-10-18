using DataAccess.Interfaces;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public class GroupMembershipRepository : RepositoryBase<ЧленствоВгруппах>, IGroupMembershipRepository
    {
        public GroupMembershipRepository(Proect1Context repositoryContext)
            : base(repositoryContext)
        {
        }
    }
}