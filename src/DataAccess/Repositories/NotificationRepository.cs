using DataAccess.Interfaces;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public class NotificationRepository : RepositoryBase<Уведомления>, INotificationRepository
    {
        public NotificationRepository(Proect1Context repositoryContext)
            : base(repositoryContext)
        {
        }
    }
}