using System.Collections.Generic;
using System.Threading.Tasks;
using back_blog.Controllers;

namespace back_blog.Service;

public interface ICourService
{
    Task<IEnumerable<Cours>> GetAll();
    Task<Cours?> GetById(int id);
    Task<Cours> Add(Cours cours);
    Task<Cours?> Update(int id, Cours cours);
    Task<bool> Delete(int id);
}