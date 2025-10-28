namespace Game_Zone.Services;

public class CategotiesService : ICategotiesService
{

    private readonly ApplicationDbContext _context;

    public CategotiesService(ApplicationDbContext context)
    {
        _context = context;
    }
    public IEnumerable<SelectListItem> GetSelectListItems()
    {
        return _context.Categories
             .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
             .OrderBy(c => c.Text)
              .AsNoTracking()
             .ToList(); 
    }
}
