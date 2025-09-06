using Microsoft.AspNetCore.Mvc;

namespace back_blog.Controllers;

public class CoursController : ControllerBase
{
    private readonly Data.BlogContext _context;

    public CoursController(Data.BlogContext context)
    {
        _context = context;
    }

    [HttpGet("/api/cours")]
    public IActionResult GetAllCours()
    {
        var cours = _context.Cours.ToList();
        return Ok(cours);
    }

    [HttpGet("/api/cours/{id}")]
    public IActionResult GetCoursById(int id)
    {
        var cours = _context.Cours.Find(id);
        if (cours == null)
        {
            return NotFound();
        }
        return Ok(cours);
    }

    [HttpPost("/api/cours")]
    public IActionResult CreateCours([FromBody] Cours cours)
    {
        _context.Cours.Add(cours);
        _context.SaveChanges();
        return CreatedAtAction(nameof(GetCoursById), new { id = cours.Id }, cours);
    }

    [HttpPut("/api/cours/{id}")]
    public IActionResult UpdateCours(int id, [FromBody] Cours updatedCours)
    {
        var cours = _context.Cours.Find(id);
        if (cours == null)
        {
            return NotFound();
        }
        cours.Titre = updatedCours.Titre;
        cours.Contenu = updatedCours.Contenu;
        _context.SaveChanges();
        return NoContent();
    }

    [HttpDelete("/api/cours/{id}")]
    public IActionResult DeleteCours(int id)
    {
        var cours = _context.Cours.Find(id);
        if (cours == null)
        {
            return NotFound();
        }
        _context.Cours.Remove(cours);
        _context.SaveChanges();
        return NoContent();
    }
}