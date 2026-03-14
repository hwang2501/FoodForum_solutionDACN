using BusinessObject.Models;
using BusinessObject.Models.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public interface INotificationRepository : IGenericRepository<NotificationEvent>
    {
        Task<(int, string, List<long>)> CreateNotification(NotificationType type, NotificationTarget target, long actorId, long targetId, bool isAdmin = false);
    }
}
