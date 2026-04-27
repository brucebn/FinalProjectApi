using System.ComponentModel.DataAnnotations;

    namespace FinalProjectAPI.Models
{
    public class Hobby
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Frequency { get; set; }

        public string SkillLevel { get; set; }

        public string FavoriteTool { get; set; }
        }
    }

