using BusinessLogic.Interfaces;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services
{
    public class GroupMembershipService : IGroupMembershipService
    {
        private IRepositoryWrapper _repositoryWrapper;

        public GroupMembershipService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public Task<List<ЧленствоВгруппах>> GetAll()
        {
            return _repositoryWrapper.ЧленствоВгруппах.FindAll().ToListAsync();
        }

        public Task<ЧленствоВгруппах> GetById(int id)
        {
            var membership = _repositoryWrapper.ЧленствоВгруппах
                .FindByCondition(x => x.IdЧленства == id).First();
            return Task.FromResult(membership);
        }

        public Task Create(ЧленствоВгруппах model)
        {
            _repositoryWrapper.ЧленствоВгруппах.Create(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Update(ЧленствоВгруппах model)
        {
            _repositoryWrapper.ЧленствоВгруппах.Update(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var membership = _repositoryWrapper.ЧленствоВгруппах
                .FindByCondition(x => x.IdЧленства == id).First();

            _repositoryWrapper.ЧленствоВгруппах.Delete(membership);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }
    }
}