using DataAccess.Interfaces;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public class DutyDebtRepository : RepositoryBase<ДолгиПоДежурствам>, IDutyDebtRepository
    {
        public DutyDebtRepository(Proect1Context repositoryContext)
            : base(repositoryContext)
        {
        }
    }
}