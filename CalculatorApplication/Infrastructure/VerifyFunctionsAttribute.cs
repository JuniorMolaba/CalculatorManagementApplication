using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CalculatorApplication.Infrastructure
{
    public class VerifyFunctionsAttribute : Attribute, IModelValidator
    {
        public bool IsRequired => true;

        public string ErrorMessage { get; set; } =
            "Valid function values are: 240, 300, 315, 400, 417, 422, 552, 605, 640";

        // Valid function values
        private readonly List<int> ValidFunctions = new List<int>
        {
            240, 300, 315, 400, 417, 422, 552, 605, 640
        };

        public IEnumerable<ModelValidationResult> Validate(ModelValidationContext context)
        {
            int? value = context.Model as int?;

            
            
            if (!value.HasValue || !ValidFunctions.Contains(value.Value))
            {
                return new List<ModelValidationResult>
                {
                    new ModelValidationResult("", ErrorMessage)
                };
            }

            //Passes if value is valid
            return Enumerable.Empty<ModelValidationResult>();
        }
    }
}