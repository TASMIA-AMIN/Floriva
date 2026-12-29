namespace FlorivaMVC.Helpers
{
   
    public static class ImageHelper
    {
       
        public static bool IsValid(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            var isImage = extension == ".jpg" || extension == ".jpeg" || extension == ".png";
            return isImage && file.Length > 0 && file.Length <= 2 * 1024 * 1024;
        }

        
        public static string Save(IFormFile file, string webRootPath, string folder)
        {
            var directory = Path.Combine(webRootPath, "images", folder);
            Directory.CreateDirectory(directory);

          
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName).ToLower();
            using (var stream = new FileStream(Path.Combine(directory, fileName), FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return "/images/" + folder + "/" + fileName;
        }
    }
}