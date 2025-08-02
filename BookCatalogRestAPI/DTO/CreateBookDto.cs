using System.ComponentModel.DataAnnotations;

namespace BookCatalogRESTAPI.DTO
{
    public class CreateBookDto
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        [Required]
        public int Year { get; set; }
    }

}
