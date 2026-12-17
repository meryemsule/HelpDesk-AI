using ChatBotApi.Models;

namespace ChatBotApi.Services;

public interface IHelpDeskService
{
    Task<List<FAQ>> GetFaqsByCategoryAsync(
        int categoryId);
}