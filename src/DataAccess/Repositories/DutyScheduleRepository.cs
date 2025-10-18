using DataAccess.Interfaces;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public class DutyScheduleRepository : RepositoryBase<РасписаниеДежурств>, IDutyScheduleRepository
    {
        public DutyScheduleRepository(Proect1Context repositoryContext)
            : base(repositoryContext)
        {
        }
    }
}