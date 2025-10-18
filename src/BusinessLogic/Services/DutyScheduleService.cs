using BusinessLogic.Interfaces;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services
{
    public class DutyScheduleService : IDutyScheduleService
    {
        private IRepositoryWrapper _repositoryWrapper;

        public DutyScheduleService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public Task<List<РасписаниеДежурств>> GetAll()
        {
            return _repositoryWrapper.РасписаниеДежурств.FindAll().ToListAsync();
        }

        public Task<РасписаниеДежурств> GetById(int id)
        {
            var schedule = _repositoryWrapper.РасписаниеДежурств
                .FindByCondition(x => x.IdРасписания == id).First();
            return Task.FromResult(schedule);
        }

        public Task Create(РасписаниеДежурств model)
        {
            _repositoryWrapper.РасписаниеДежурств.Create(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Update(РасписаниеДежурств model)
        {
            _repositoryWrapper.РасписаниеДежурств.Update(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var schedule = _repositoryWrapper.РасписаниеДежурств
                .FindByCondition(x => x.IdРасписания == id).First();

            _repositoryWrapper.РасписаниеДежурств.Delete(schedule);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }
    }
}