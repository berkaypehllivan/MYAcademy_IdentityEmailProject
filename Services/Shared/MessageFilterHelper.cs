using MYAcademy_IdentityEmailProject.Entities;

namespace MYAcademy_IdentityEmailProject.Services.Shared;

public static class MessageFilterHelper
{
    public static IQueryable<Message> FilterByCategory(this IQueryable<Message> query, int? categoryId)
    {
        if (!categoryId.HasValue)
            return query;

        return query.Where(m => m.MessageCategories.Any(mc => mc.CategoryId == categoryId.Value));
    }

    public static IQueryable<MessageUserState> FilterByCategory(this IQueryable<MessageUserState> query, int? categoryId)
    {
        if (!categoryId.HasValue) return query;
        return query.Where(s => s.Message.MessageCategories.Any(mc => mc.CategoryId == categoryId.Value));
    }
}
