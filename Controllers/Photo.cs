namespace LAB100.Controllers
{
    public static class Photo
    {
        private static readonly string[] Allowed = { ".jpg", ".jpeg", ".png", ".webp" };

        public static bool IsValid(IFormFile f) =>
            f.Length <= 2 * 1024 * 1024 && Allowed.Contains(Path.GetExtension(f.FileName).ToLowerInvariant());

        public static async Task<string> SaveAsync(IFormFile f, IWebHostEnvironment env, string folder)
        {
            var dir = Path.Combine(env.WebRootPath, "images", folder);
            Directory.CreateDirectory(dir);
            var name = Guid.NewGuid() + Path.GetExtension(f.FileName).ToLowerInvariant();
            await using var stream = File.Create(Path.Combine(dir, name));
            await f.CopyToAsync(stream);
            return name;
        }
    }
}
