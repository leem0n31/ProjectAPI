using DataAccess.Interfaces;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public class AbsenceRepository : RepositoryBase<Пропуски>, IAbsenceRepository
    {
        public AbsenceRepository(Proect1Context repositoryContext)
            : base(repositoryContext)
        {
        }
    }
}