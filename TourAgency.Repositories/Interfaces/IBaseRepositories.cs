namespace TourAgency.Repositories.Interfaces;

public interface IBaseRepositories<T>
{
    public T GetById(int id);
    public IEnumerable<T> GetAll();
    public void Insert(T enitity);
    public void Update(T enitity);
    public void Delete(int id);
}
