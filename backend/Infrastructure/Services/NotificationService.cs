using Core.Entities;
using Core.Interfaces;
using Core.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
namespace Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly StoreContext _context;
    private readonly IRealtimeEventSender eventSender;
    private readonly IServiceScopeFactory scopes;
    private readonly ILogger<NotificationService> logger;
    public NotificationService(StoreContext context, IRealtimeEventSender eventSender,
        IServiceScopeFactory scopes, ILogger<NotificationService> logger)
    {
        _context = context;
        this.eventSender = eventSender;
        this.scopes = scopes;
        this.logger = logger;
    }

    public async Task CreateNotificationAsync(string userId, NotificationType type, int? referenceId, string? referenceName)
    {
        var notification = new Notification
        {
            UserId = userId,
            Type = type,
            IsRead = false,
            CreatedAt = DateTime.UtcNow,
            ReferenceId = referenceId,
            ReferenceName = referenceName
        };

        try
        {
            // The caller's business operation has already committed. Keep this
            // best-effort write in a separate context so it cannot save or leave
            // failed changes tracked in the caller's context.
            using var scope = scopes.CreateScope();
            var notificationContext = scope.ServiceProvider.GetRequiredService<StoreContext>();
            notificationContext.Notifications.Add(notification);
            await notificationContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not save {NotificationType} notification for user {UserId}", type, userId);
            return;
        }

        var Notif = new
        {
            notification.Id,
            Type = notification.Type.ToString(),
            notification.IsRead,
            notification.CreatedAt,
            notification.ReferenceId,
            notification.ReferenceName
        };

        try
        {
            await eventSender.SendToUserAsync(userId, "ReceivedNotification", Notif);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not send notification {NotificationId} to user {UserId}", notification.Id, userId);
        }
    }

    public async Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(string userId)
    {
        return await _context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Notification>> GetUnreadNotificationsAsync(string userId)
    {
        return await _context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }
 
    public async Task<bool> MarkAsReadAsync(int notificationId, string userId)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

        if (notification == null)
            return false;

        notification.IsRead = true;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task MarkAllAsReadAsync(string userId)
    {
        var notifications = await _context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();

        foreach (var notification in notifications)
            notification.IsRead = true;

        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteNotificationAsync(int notificationId, string userId)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

        if (notification == null)
            return false;

        _context.Notifications.Remove(notification);
        await _context.SaveChangesAsync();

        return true;
    }


}
