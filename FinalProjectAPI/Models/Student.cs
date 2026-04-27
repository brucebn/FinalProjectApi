using System.ComponentModel.DataAnnotations; 
    
    namespace FinalProjectAPI.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }

        public string Program { get; set; }
        
        public string Year { get; set; }

        public string FavoriteMajorCourse { get; set; }

        public string FavoriteElectiveCourse { get; set; }
    }
  }
