using BusinessLogic.Interfaces;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services
{
    public class RoleAssignmentService : IRoleAssignmentService
    {
        private IRepositoryWrapper _repositoryWrapper;

        public RoleAssignmentService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public Task<List<НазначенияРолей>> GetAll()
        {
            return _repositoryWrapper.НазначенияРолей.FindAll().ToListAsync();
        }

        public Task<НазначенияРолей> GetById(int id)
        {
            var assignment = _repositoryWrapper.НазначенияРолей
                .FindByCondition(x => x.IdНазначения == id).First();
            return Task.FromResult(assignment);
        }

        public Task Create(НазначенияРолей model)
        {
            _repositoryWrapper.НазначенияРолей.Create(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Update(НазначенияРолей model)
        {
            _repositoryWrapper.НазначенияРолей.Update(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var assignment = _repositoryWrapper.НазначенияРолей
                .FindByCondition(x => x.IdНазначения == id).First();

            _repositoryWrapper.НазначенияРолей.Delete(assignment);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }
    }
}