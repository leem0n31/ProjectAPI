using DataAccess.Interfaces;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public class StudyGroupRepository : RepositoryBase<УчебныеГруппы>, IStudyGroupRepository
    {
        public StudyGroupRepository(Proect1Context repositoryContext)
            : base(repositoryContext)
        {
        }
    }
}