using Game_Zone.Attributes;
using Game_Zone.Models;
using Microsoft.AspNetCore.Http.Metadata;


namespace Game_Zone.ViewModels;

public class CreateGameFormViewModel  : GameFormViewModel
{
    
    [AllowedExtention(FileSettings.AllowedExtensions) , MaxFileSize(FileSettings.MaxFileSizeInBytes)]
    public IFormFile Cover { get; set; } = default!;


}
