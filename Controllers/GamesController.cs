using Microsoft.AspNetCore.Http.HttpResults;

namespace Game_Zone.Controllers;
public class GamesController : Controller
{
    private readonly ICategotiesService _categoriesService;
    private readonly IDevicesServices _devicesServices;
    private readonly IGamesService _gamesService;
    public GamesController(ApplicationDbContext context
        , ICategotiesService categoriesService
        , IDevicesServices devicesServices
        , IGamesService gamesService)
    {

        _categoriesService = categoriesService;
        _devicesServices = devicesServices;
        _gamesService = gamesService;
    }

    public IActionResult Index()
    {
        var games = _gamesService.GetAll();
        return View(games);
    }

    public IActionResult Details (int id)
    {
        var game = _gamesService.GetById(id);
        if (game is null)
            return NotFound();
        return View(game);
    } 


    [HttpGet]
    public IActionResult Create ()
    {
        CreateGameFormViewModel viewModel = new()
        {
            Categories = _categoriesService.GetSelectListItems(),
            Devices = _devicesServices.GetSelectedDevices()
        };   
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create (CreateGameFormViewModel  model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = _categoriesService.GetSelectListItems(); 
            model.Devices = _devicesServices.GetSelectedDevices();
           
            return View(model); 
        }

       await _gamesService.Create(model);

        return RedirectToAction(nameof(Index)); 
    }

    [HttpGet] 
    public IActionResult Edit(int id) {

        var game = _gamesService.GetById(id); 
        
        if (game is null)   
            return NotFound();

        EditGameFormViewModel ViewModel = new()
        {
            Id = id,
            Name = game.Name,
            Description = game.Description,
            CategoryId = game.CategoryId,
            SelectedDevices = game.Devices.Select(d => d.DeviceId).ToList(),
            Categories = _categoriesService.GetSelectListItems(),
            Devices = _devicesServices.GetSelectedDevices(), 
            CurrentCover = game.Cover
          
        };

        return View(ViewModel); 
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditGameFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = _categoriesService.GetSelectListItems();
            model.Devices = _devicesServices.GetSelectedDevices();

            return View(model);
        }

    var game = await _gamesService.Update(model);

        if (game is null)   
            return BadRequest();

        return RedirectToAction(nameof(Index));
    }

    [HttpDelete]
    public IActionResult Delete(int id) {

        var isDeleted = _gamesService.Delete(id);
        return isDeleted ? Ok() :BadRequest();

    }

}
