namespace MauiAppTest1.Shared.Services
{
    public interface IDataService
    {
        Task<List<T>> GetDataAsync<T>();
        Task<T> GetByIdAsync<T>(int id);
        Task<bool> SaveAsync<T>(T item);
        Task<bool> DeleteAsync<T>(int id);
    }
}