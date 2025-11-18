using MediatR;

namespace Web_353501_Slusar.API.Use_Cases;

public sealed record SaveImage(IFormFile file) : IRequest<string>;

public class SaveImageHandler(
    IWebHostEnvironment env)
    : IRequestHandler<SaveImage, string>
{
    public Task<string> Handle(SaveImage request, CancellationToken cancellationToken)
    {
        if (request.file == null || request.file.Length == 0)
        {
            throw new ArgumentException("File is null or empty");
        }

        // Создаем уникальное имя файла
        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(request.file.FileName);
        
        // Путь к папке wwwroot/Images
        var imagesPath = Path.Combine(env.WebRootPath, "Images");
        
        // Создаем папку если её нет
        if (!Directory.Exists(imagesPath))
        {
            Directory.CreateDirectory(imagesPath);
        }

        // Полный путь к файлу
        var filePath = Path.Combine(imagesPath, fileName);

        // Сохраняем файл
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            request.file.CopyTo(stream);
        }

        // Формируем относительный путь для сохранения в базе данных
        var relativePath = $"Images/{fileName}";

        return Task.FromResult(relativePath);
    }
}
