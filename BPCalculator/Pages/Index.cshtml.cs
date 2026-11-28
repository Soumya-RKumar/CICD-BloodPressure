using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace BPCalculator.Pages
{
    public class BloodPressureModel : PageModel
    {
        private readonly ILogger<BloodPressureModel> _logger;

        public BloodPressureModel(ILogger<BloodPressureModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        public BloodPressure BP { get; set; }

        public void OnGet()
        {
            _logger.LogInformation(
                "BP calculator page requested: {PageName}", "Index");

            BP = new BloodPressure()
            {
                Systolic = 100,
                Diastolic = 60
            };
        }

        public IActionResult OnPost()
        {
            _logger.LogInformation(
                "BP calculator form submitted: {PageName}", "Index");

            if (!(BP.Systolic > BP.Diastolic))
            {
                _logger.LogWarning(
                    "BP form validation failed: {ValidationRule}",
                    "SystolicMustExceedDiastolic");

                ModelState.AddModelError(
                    "", "Systolic must be greater than Diastolic");
            }

            return Page();
        }
    }
}
