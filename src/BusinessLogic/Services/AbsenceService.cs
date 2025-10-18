using BusinessLogic.Interfaces;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services
{
    public class AbsenceService : IAbsenceService
    {
        private IRepositoryWrapper _repositoryWrapper;

        public AbsenceService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public Task<List<Пропуски>> GetAll()
        {
            return _repositoryWrapper.Пропуски.FindAll().ToListAsync();
        }

        public Task<Пропуски> GetById(int id)
        {
            var absence = _repositoryWrapper.Пропуски
                .FindByCondition(x => x.IdПропуска == id).First();
            return Task.FromResult(absence);
        }

        public Task Create(Пропуски model)
        {
            _repositoryWrapper.Пропуски.Create(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Update(Пропуски model)
        {
            _repositoryWrapper.Пропуски.Update(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var absence = _repositoryWrapper.Пропуски
                .FindByCondition(x => x.IdПропуска == id).First();

            _repositoryWrapper.Пропуски.Delete(absence);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }
    }
}