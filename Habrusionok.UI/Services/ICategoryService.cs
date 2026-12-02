using Habrusionok.Domain.Entities;
using Habrusionok.Domain.Models;

namespace Habrusionok.UI.Services;

public interface ICategoryService
{
    /// <summary>
    /// Получение списка всех категорий
    /// </summary>
    /// <returns></returns>
    public Task<ResponseData<List<Category>>> GetCategoryListAsync();
}
