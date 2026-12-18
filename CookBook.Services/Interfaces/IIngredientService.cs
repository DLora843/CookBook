using CookBook.Data.Models;

namespace CookBook.Services.Interfaces
{
    public interface IIngredientService
    {
        Task<IEnumerable<Ingredient>> GetAllAsync();

        Task<Ingredient?> GetByIdAsync(int id);

        Task<bool> AddAsync(Ingredient ingredient);

        Task<bool> UpdateAsync(Ingredient ingredient);

        Task<bool> DeleteAsync(int id);
    }
}
