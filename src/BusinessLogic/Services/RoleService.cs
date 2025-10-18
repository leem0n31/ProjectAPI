using BusinessLogic.Interfaces;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services
{
    public class RoleService : IRoleService
    {
        private IRepositoryWrapper _repositoryWrapper;

        public RoleService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public Task<List<Роли>> GetAll()
        {
            return _repositoryWrapper.Роли.FindAll().ToListAsync();
        }

        public Task<Роли> GetById(int id)
        {
            var role = _repositoryWrapper.Роли
                .FindByCondition(x => x.IdРоли == id).First();
            return Task.FromResult(role);
        }

        public Task Create(Роли model)
        {
            _repositoryWrapper.Роли.Create(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Update(Роли model)
        {
            _repositoryWrapper.Роли.Update(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var role = _repositoryWrapper.Роли
                .FindByCondition(x => x.IdРоли == id).First();

            _repositoryWrapper.Роли.Delete(role);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }
    }
}