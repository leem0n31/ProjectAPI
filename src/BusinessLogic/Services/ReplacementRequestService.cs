using BusinessLogic.Interfaces;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services
{
    public class ReplacementRequestService : IReplacementRequestService
    {
        private IRepositoryWrapper _repositoryWrapper;

        public ReplacementRequestService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public Task<List<ЗапросыНаЗамену>> GetAll()
        {
            return _repositoryWrapper.ЗапросыНаЗамену.FindAll().ToListAsync();
        }

        public Task<ЗапросыНаЗамену> GetById(int id)
        {
            var request = _repositoryWrapper.ЗапросыНаЗамену
                .FindByCondition(x => x.IdЗапроса == id).First();
            return Task.FromResult(request);
        }

        public Task Create(ЗапросыНаЗамену model)
        {
            _repositoryWrapper.ЗапросыНаЗамену.Create(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Update(ЗапросыНаЗамену model)
        {
            _repositoryWrapper.ЗапросыНаЗамену.Update(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var request = _repositoryWrapper.ЗапросыНаЗамену
                .FindByCondition(x => x.IdЗапроса == id).First();

            _repositoryWrapper.ЗапросыНаЗамену.Delete(request);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }
    }
}