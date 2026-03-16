namespace CalculatorApplication.Models
{
    public class Repository
    {
        // Backing store (static for the demo)
        private static List<Calc> calculators = new List<Calc>();


        // Expose read-only view of calculators (encapsulation)
        public static IEnumerable<Calc> Calculators => calculators;


        // Seed data (static contructor – no instantiation at declaration)
        static Repository()
        {
            calculators = new List<Calc>
            {
                new Calc("1001", "Casio", "fx-991EX", 552),
                new Calc("1002", "Casio", "fx-991ES PLUS", 417),
                new Calc("1003", "Texas Instruments", "TI-30XS MultiView", 300),
                new Calc("1004", "Sharp", "EL-W535T", 422),
                new Calc("1005", "HP", "300s+", 315),
                new Calc("1006", "Canon", "F-789SGA", 605),
                new Calc("1007", "Casio", "fx-82MS", 240),
                new Calc("1008", "Texas Instruments", "TI-36X Pro", 400),
                new Calc("1009", "Sharp", "EL-W506T", 640),
                new Calc("1010", "CTIfree", "UL-991ES PLUS", 417)
            };
        }

        // Find by SerialNr (returns null if not found)
        public static Calc? GetBySerialNr(string serialNr)
        {
            // FirstOrDefault returns null when not found
            return calculators.FirstOrDefault(c => c.SerialNr == serialNr);
        }

        // Add new calculator
        public static void AddCalculator(Calc calc)
        {
            calculators.Add(calc);
        }

        // Remove by SerialNr (reuses GetBySerialNr)
        public static void RemoveCalculator(string serialNr)
        {
            var existing = GetBySerialNr(serialNr);
            if (existing != null)
            {
                calculators.Remove(existing);
            }
        }

        // Update existing calculator (reuses GetBySerialNr)
        public static void UpdateCalculator(Calc updatedCalc)
        {
            var existing = GetBySerialNr(updatedCalc.SerialNr);

            if (existing != null)
            {
                // Only update the editable properties
                existing.Make = updatedCalc.Make;
                existing.Model = updatedCalc.Model;
                existing.Functions = updatedCalc.Functions;
            }
        }
    }
}
