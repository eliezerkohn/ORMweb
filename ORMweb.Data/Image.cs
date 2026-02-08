using System.ComponentModel.DataAnnotations;

namespace ORMweb.Data
{
    public class Image
    {
        public int ID { get; set; }

        public string Title { get; set; }

        public string FileName { get; set; }

        public DateTime DateUploaded { get; set; }

        public int Likes { get; set; }


    }
}
