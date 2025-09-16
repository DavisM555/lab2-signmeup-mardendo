using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace lab2_signmeup_mardendo.Pages
{
    public class signupModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string GuestName { get; set; } = string.Empty;
        [BindProperty]
        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;
        [BindProperty]
        [Required(ErrorMessage = "Please select a year")]
        [Range(1, 4, ErrorMessage = "Please select a year between 1 and 4")]
        public int Year { get; set; }
        [BindProperty]
        [Required(ErrorMessage = "Please select a RSVP option")]
        public string RSVP { get; set; } = string.Empty;
        [BindProperty]
        [StringLength(500, ErrorMessage = "T shirt sizes cannot exceed 500 characters")]
        //Used chatgpt to figure out how to make it optional
        public string? TShirtSize { get; set; }
        // We'll add properties here in the next step
        public void OnGet()
        {
            // This runs when someone visits the page
        }
        public IActionResult OnPost()
        {
            // Check if all validation rules passed
            if (!ModelState.IsValid)
            {
                // If validation failed, stay on the same page and show errors
                return Page();
            }
            // If we get here, all validation passed!
            // Create a confirmation message
            var confirmationMessage = $"Thank you {GuestName}! Your year is {Year}. " + $"RSVP Status: {RSVP}. We'll send details to {Email}."; ViewData["SuccessMessage"] = confirmationMessage;
            // Clear the form after successful submission
            ClearForm();
            return Page();
        }
        // Helper method to clear all form fields
        private void ClearForm()
        {
            GuestName = string.Empty;
            Email = string.Empty;
            Year = 0;
            RSVP = string.Empty;
            TShirtSize = string.Empty;
        }

        // We'll add form processing logic here later
    }
}