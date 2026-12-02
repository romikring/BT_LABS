using Habrusionok.Domain.Entities;
using Habrusionok.Domain.Models;

namespace Habrusionok.UI.Services;

public class MemoryProductService : IProductService
{
    List<Dish> _dishes;
    List<Category> _categories;

    public MemoryProductService(ICategoryService categoryService)
    {
        _categories = categoryService.GetCategoryListAsync()
                                    .Result
                                    .Data;
        SetupData();
    }

    private void SetupData()
    {
        _dishes = new List<Dish>
        {
            new Dish {Id = 1, Name="Суп-харчо",
                Description="Очень острый, невкусный",
                Calories =200, Image="Images/soup.png",
                CategoryId=
_categories.Find(c=>c.NormalizedName.Equals("soups")).Id},
            new Dish { Id = 2, Name="Борщ",
                Description="Много сала, без сметаны",
                Calories =330, Image="Images/borsch.png",
                CategoryId=
_categories.Find(c=>c.NormalizedName.Equals("soups")).Id},
            new Dish { Id = 3, Name="Цезарь",
                Description="С курицей и соусом",
                Calories =250, Image="Images/salad.png",
                CategoryId=
_categories.Find(c=>c.NormalizedName.Equals("salads")).Id},
            new Dish { Id = 4, Name="Брускетта",
                Description="С томатами",
                Calories =180, Image="Images/starter.png",
                CategoryId=
_categories.Find(c=>c.NormalizedName.Equals("starters")).Id},
            new Dish { Id = 5, Name="Сок",
                Description="Апельсиновый",
                Calories =90, Image="Images/juice.png",
                CategoryId=
_categories.Find(c=>c.NormalizedName.Equals("drinks")).Id},
        };
    }

    public Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
    {
        var result = new ResponseData<ListModel<Dish>>();
        int? categoryId = null;

        if (categoryNormalizedName != null)
            categoryId = _categories
            .Find(c =>
c.NormalizedName.Equals(categoryNormalizedName))
             ?.Id;

        var data = _dishes
            .Where(d => categoryId == null ||
d.CategoryId.Equals(categoryId))?
            .ToList();

        result.Data = new ListModel<Dish>() { Items = data };

        if (data.Count == 0)
        {
            result.Success = false;
            result.ErrorMessage = "Нет объектов в выбраннной категории";
        }
        return Task.FromResult(result);
    }

    public Task<ResponseData<Dish>> GetProductByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
    {
        throw new NotImplementedException();
    }

    public Task DeleteProductAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
    {
        throw new NotImplementedException();
    }
}
