using back_blog.Controllers;
using back_blog.Data;
using Microsoft.EntityFrameworkCore;
namespace back_blog.Service;

public class CourService: ICourService
{
    private readonly BlogContext _context;
    public CourService(BlogContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<Cours>> GetAll() =>
    
        await _context.Cours.ToListAsync();
    
    
    public async Task<Cours?> GetById(int id) =>
    
        await _context.Cours.FindAsync(id);

    public async Task<Cours> Add(Cours cours)
    {
        _context.Cours.Add(cours);
        await _context.SaveChangesAsync();
        return cours;
    }

    public async Task<Cours?> Update(int id, Cours cours)
    {
        var existingCours = await _context.Cours.FindAsync(id);
        if (existingCours == null)
        {
            return null;
        }
        _context.Cours.Update(cours);
        await _context.SaveChangesAsync();
        return cours;
    }

    public async Task<bool> Delete(int id)
    {
        var existingCours = await _context.Cours.FindAsync(id);
        if (existingCours == null)
        {
            return false;   
        }
        _context.Cours.Remove(existingCours);
        await _context.SaveChangesAsync();
        return true;
    }
}