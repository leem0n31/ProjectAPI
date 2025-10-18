using BusinessLogic.Interfaces;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services
{
    public class UserService : IUserService
    {
        private IRepositoryWrapper _repositoryWrapper;

        public UserService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public Task<List<Пользователи>> GetAll()
        {
            return _repositoryWrapper.Пользователи.FindAll().ToListAsync();
        }

        public Task<Пользователи> GetById(int id)
        {
            var user = _repositoryWrapper.Пользователи
                .FindByCondition(x => x.IdПользователя == id).First();
            return Task.FromResult(user);
        }

        public Task Create(Пользователи model)
        {
            _repositoryWrapper.Пользователи.Create(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Update(Пользователи model)
        {
            _repositoryWrapper.Пользователи.Update(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var user = _repositoryWrapper.Пользователи
                .FindByCondition(x => x.IdПользователя == id).First();

            _repositoryWrapper.Пользователи.Delete(user);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }
    }
}