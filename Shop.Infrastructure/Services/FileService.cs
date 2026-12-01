using Microsoft.AspNetCore.Http;

namespace Shop.Infrastructure.Services;

public class FileService
{
    private readonly string _webRootPath;
    private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long _maxFileSize = 2 * 1024 * 1024; // 2 مگابایت

    public FileService(string webRootPath)
    {
        _webRootPath = webRootPath;
    }

    public async Task<string> UploadImageAsync(IFormFile file, string folderName = "products")
    {
        if (file == null || file.Length == 0)
            throw new Exception("فایلی انتخاب نشده است.");

        var extension = Path.GetExtension(file.FileName).ToLower();
        if (!_allowedExtensions.Contains(extension))
            throw new Exception("فرمت فایل مجاز نیست. (فقط jpg, png, webp)");

        if (file.Length > _maxFileSize)
            throw new Exception("حجم فایل نباید بیشتر از ۲ مگابایت باشد.");

        // ساخت پوشه در صورت نیاز
        var uploadDir = Path.Combine(_webRootPath, "uploads", folderName);
        if (!Directory.Exists(uploadDir))
            Directory.CreateDirectory(uploadDir);

        // ساخت اسم رندوم برای فایل
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadDir, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // مسیر نسبی برای ذخیره در دیتابیس
        return $"/uploads/{folderName}/{fileName}";
    }

    public void DeleteImage(string? relativePath)
    {
        if (string.IsNullOrEmpty(relativePath)) return;

        var fullPath = Path.Combine(_webRootPath, relativePath.TrimStart('/'));
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}