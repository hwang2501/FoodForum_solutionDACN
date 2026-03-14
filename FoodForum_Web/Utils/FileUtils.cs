using Azure;
using FoodForum_Web.Areas.Admin.Models;
using System.Net.Http.Headers;

namespace FoodForum_Web.Utils
{
    public class FileUtils
    {
        public static string GetImageNameOnly(IFormFile file)
        {
            return ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
        }
        public static ResultMessage SaveImageFile(IFormFile file, string webRootPath, string? nFolder = null)
        {
            string ext = Path.GetExtension(file.FileName);
            var filename = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
            if (!ext.Equals(".png") && !ext.Equals(".jpg") && !ext.Equals(".jpeg"))
            {
                return new ResultMessage()
                {
                    Message = "Chỉ có thể sử dụng định dạng: .png, .jpg, .jpeg!",
                    StatusCode = -1
                };
            }
            // Create a new directory, if it does not exists
            if (!Directory.Exists(webRootPath + "\\img"))
            {
                Directory.CreateDirectory(webRootPath + "\\img");
            }
            string customeName = Guid.NewGuid() + ext;
            if(nFolder != null)
            {
                if (!Directory.Exists(webRootPath + "\\img" + "\\" + nFolder))
                {
                    Directory.CreateDirectory(webRootPath + "\\img" + "\\" + nFolder);
                }
                filename = webRootPath + "\\img" + "\\" + nFolder + "\\" + customeName;
                customeName = nFolder + "\\" + customeName;
            }
            else
            {
                filename = webRootPath + "\\img\\" + customeName;
            }
            if (!File.Exists(filename))
            {
                using (FileStream fs = File.Create(filename))
                {
                    file.CopyTo(fs);
                    fs.Flush();
                }
                return new ResultMessage()
                {
                    Message = customeName,
                    StatusCode = 1
                };
            }
            return new ResultMessage()
            {
                Message = "Chỉ có thể sử dụng định dạng: .png, .jpg, .jpeg!",
                StatusCode = -1
            };
        }

        public static int DeleteFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
                return 1;
            }
            return -1;
        }
    }
}
