using CalculatorApplication.Infrastructure;
using System.ComponentModel.DataAnnotations;

namespace CalculatorApplication.Models
{
        public class Calc
        {
            [Key]//Indicates primary key
            [Required(ErrorMessage = "The serial is required.")]
            [StringLength(4, MinimumLength = 4, ErrorMessage = "The serial nummber must have a length of 4")]
            [Display(Name = "Serial number")]
            public string SerialNr { get; set; }

            [Required(ErrorMessage = "The calculator manufacturer is required.")]
            [Display(Name = "Manufacturer")]
            public string Make { get; set; }
            [Required(ErrorMessage = "The calculator model is required")]
            [Display(Name = "Model")]
            public string Model { get; set; }
            [VerifyFunctions]
            [Required(ErrorMessage = "The number of functions is required")]
            [Range(315, 640, ErrorMessage = "The number of functions must be between 315 and 640 inclusive.")]
            [Display(Name = "Nr of functions")]
            public int? Functions { get; set; }

            public Calc() { }
           

            public Calc(string serialNr, string make, string model, int functions)
            {
                SerialNr = serialNr;
                Make = make;
                Model = model;
                Functions = functions;
            }

            public override string ToString()
            {
                return $"{SerialNr}: {Make} {Model} with {Functions} functions";
            }
        }
    }
