namespace Game_Zone.Attributes;

public class AllowedExtentionAttribute : ValidationAttribute
{
    private readonly string _allowedExtentions;
    public AllowedExtentionAttribute(string allowedExtentions)
    {
        _allowedExtentions = allowedExtentions;
    }

    protected override ValidationResult? IsValid
        (object? value, ValidationContext validationContext)
    {
        var file = value as IFormFile;
        
        if (file is not null) { 
            var extention = Path.GetExtension(file.FileName);
            var isAlllowed =_allowedExtentions.Split(',').Contains(extention ,StringComparer.OrdinalIgnoreCase);

            if (!isAlllowed)
            {
                return new ValidationResult($"only  {_allowedExtentions} are allowed! ");
            }

        }
        return ValidationResult.Success; 

    }

}
