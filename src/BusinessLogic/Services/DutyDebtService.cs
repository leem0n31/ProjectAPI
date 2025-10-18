using BusinessLogic.Interfaces;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services
{
    public class DutyDebtService : IDutyDebtService
    {
        private IRepositoryWrapper _repositoryWrapper;

        public DutyDebtService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public Task<List<ДолгиПоДежурствам>> GetAll()
        {
            return _repositoryWrapper.ДолгиПоДежурствам.FindAll().ToListAsync();
        }

        public Task<ДолгиПоДежурствам> GetById(int id)
        {
            var debt = _repositoryWrapper.ДолгиПоДежурствам
                .FindByCondition(x => x.IdДолга == id).First();
            return Task.FromResult(debt);
        }

        public Task Create(ДолгиПоДежурствам model)
        {
            _repositoryWrapper.ДолгиПоДежурствам.Create(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Update(ДолгиПоДежурствам model)
        {
            _repositoryWrapper.ДолгиПоДежурствам.Update(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var debt = _repositoryWrapper.ДолгиПоДежурствам
                .FindByCondition(x => x.IdДолга == id).First();

            _repositoryWrapper.ДолгиПоДежурствам.Delete(debt);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }
    }
}