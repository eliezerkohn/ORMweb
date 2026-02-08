using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORMweb.Data
{
    public class ImageRepository
    {
        private readonly string _connectionString;

        public ImageRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Image> GetAllImages()
        {
            using var context = new ImageDataContext(_connectionString);
            return context.Images.ToList();
        }

        public void AddImage(Image image)
        {
            image.DateUploaded = DateTime.Now;
            using var context = new ImageDataContext(_connectionString);
            context.Images.Add(image);
            context.SaveChanges();
        }

        public Image GetImage(int id)
        {
            using var context = new ImageDataContext(_connectionString);
            return context.Images.FirstOrDefault(a => a.ID == id);
        }

        public int AddLike(int  id)
        {
            using var context = new ImageDataContext(_connectionString);
            var image = context.Images.Find(id);
            if(image != null)
            {
                image.Likes++;
                context.SaveChanges();
                return image.Likes;
            }
            return -1;
        }
    }
}
