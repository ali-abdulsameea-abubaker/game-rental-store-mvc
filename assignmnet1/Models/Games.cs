

///<summary>
/// I, Ali  Abubaker, student number 123456789, certify that this material is my original work. No other person's work has been used without due acknowledgment and I have not made my work available to anyone else.
/// 
/// this class create all constaractions and signiguers for id and title and other filed and makse shoure will be handling any error
/// </summary>
/// 

using System;
using System.ComponentModel.DataAnnotations;

namespace assignment1.Models
{
    public class Game
    {
        public int GameId { get; set; } // Primary key

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Developer is required.")]
        public string Developer { get; set; }

        [Required(ErrorMessage = "Genre is required.")]
        [CustomValidation(typeof(Game), "ValidateGenre")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "Release Year is required.")]
        [CustomValidation(typeof(Game), "ValidateReleaseYear")]
        [Display(Name = "Release Year")]
        public int ReleaseYear { get; set; }

        [Display(Name = "Purchase Date")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(Game), "ValidatePurchaseDate")]
        public DateTime? PurchaseDate { get; set; } // Nullable

        [Range(1, 100, ErrorMessage = "Rating must be between 1 and 100.")]
        public int? Rating { get; set; } // Nullable

        // Custom validation for Genre
        public static ValidationResult ValidateGenre(string genre, ValidationContext context)
        {
            string[] validGenres = { "Action", "Driving", "FPS" }; // Replace with your genres
            if (validGenres.Contains(genre))
            {
                return ValidationResult.Success;
            }
            return new ValidationResult($"Genre must be one of: {string.Join(", ", validGenres)}");
        }

        // Custom validation for Release Year
        public static ValidationResult ValidateReleaseYear(int releaseYear, ValidationContext context)
        {
            int currentYear = DateTime.Now.Year;
            if (releaseYear <= currentYear - 3)
            {
                return ValidationResult.Success;
            }
            return new ValidationResult($"Release year must be at least 3 years old (e.g., {currentYear - 3} or earlier).");
        }

        // Custom validation for Purchase Date
        public static ValidationResult ValidatePurchaseDate(DateTime? purchaseDate, ValidationContext context)
        {
            if (purchaseDate == null || purchaseDate <= DateTime.Now)
            {
                return ValidationResult.Success;
            }
            return new ValidationResult("Purchase date cannot be in the future.");
        }
    }
}