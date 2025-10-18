using BusinessLogic.Interfaces;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services
{
    public class NotificationService : INotificationService
    {
        private IRepositoryWrapper _repositoryWrapper;

        public NotificationService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public Task<List<Уведомления>> GetAll()
        {
            return _repositoryWrapper.Уведомления.FindAll().ToListAsync();
        }

        public Task<Уведомления> GetById(int id)
        {
            var notification = _repositoryWrapper.Уведомления
                .FindByCondition(x => x.IdУведомления == id).First();
            return Task.FromResult(notification);
        }

        public Task Create(Уведомления model)
        {
            _repositoryWrapper.Уведомления.Create(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Update(Уведомления model)
        {
            _repositoryWrapper.Уведомления.Update(model);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var notification = _repositoryWrapper.Уведомления
                .FindByCondition(x => x.IdУведомления == id).First();

            _repositoryWrapper.Уведомления.Delete(notification);
            _repositoryWrapper.Save();
            return Task.CompletedTask;
        }
    }
}