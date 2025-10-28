using Microsoft.EntityFrameworkCore;

namespace Game_Zone.Services;

public class DevicesServices : IDevicesServices
{
    private readonly ApplicationDbContext _context;
    public DevicesServices(ApplicationDbContext context)
    {
        _context = context;
    }
    public IEnumerable<SelectListItem> GetSelectedDevices()
    {
        return _context.Devices
            .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name })
            .OrderBy(d => d.Text)
            .AsNoTracking()
            .ToList();
    }
}
