namespace Web_353501_Slusar.UI.Services.FileService;

public class LocalFileService(IWebHostEnvironment environment) : IFileService
{
    public async Task<string> SaveFileAsync(IFormFile file)
    {
        // Сгенерировать имя файла
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        
        // Получить путь к сохраняемому файлу
        var imagesPath = Path.Combine(environment.WebRootPath, "images");
        Directory.CreateDirectory(imagesPath);
        var filePath = Path.Combine(imagesPath, fileName);
        
        // Скопировать файл в поток
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        
        return Path.Combine("images", fileName);
    }
}

