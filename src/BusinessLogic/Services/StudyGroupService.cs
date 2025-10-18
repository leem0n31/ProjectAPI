using BusinessLogic.Interfaces;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services
{
    public class StudyGroupService : IStudyGroupService
    {
        private IRepositoryWrapper _repositoryWrapper;

        public StudyGroupService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public Task<List<УчебныеГруппы>> GetAll()
        {
            return _repositoryWrapper.УчебныеГруппы.FindAll().ToListAsync();
        }

        public Task<УчебныеГруппы> GetById(int id)
        {
            var group = _repositoryWrapper.УчебныеГруппы
                .FindByCondition(x => x.IdГруппы == id).First();
            return Task.FromResult(group);
        }

        public Task Create(УчебныеГруппы model)
        {
            _repositoryWrapper.УчебныеГруппы.Create(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Update(УчебныеГруппы model)
        {
            _repositoryWrapper.УчебныеГруппы.Update(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var group = _repositoryWrapper.УчебныеГруппы
                .FindByCondition(x => x.IdГруппы == id).First();

            _repositoryWrapper.УчебныеГруппы.Delete(group);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }
    }
}