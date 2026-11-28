using BakeryControlSystem.Data.RepositoriesInterfaces;

namespace BakeryControlSystem.Helpers
{
    public static partial class IngredientHelper
    {
        private static void Update(IUnitOfWork unitOfWork)
        {
            try
            {
                Console.Clear();
                Console.WriteLine("/// UPDATE INGREDIENT ///\n");

                Console.Write("Ingredient ID: ");
                if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
                {
                    Console.WriteLine("Invalid ID.");
                    return;
                }

                var ingredient = unitOfWork.Ingredients.GetById(id);
                if (ingredient == null)
                {
                    Console.WriteLine("Ingredient not found.");
                    return;
                }

                Console.WriteLine("\nPress Enter to keep the current value.\n");

                Console.Write($"Name [{ingredient.Name}]: ");
                var name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name))
                    ingredient.Name = name;

                Console.Write($"Description [{ingredient.Description}]: ");
                var description = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(description))
                    ingredient.Description = description;

                Console.Write($"Supplier [{ingredient.Supplier}]: ");
                var supplier = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(supplier))
                    ingredient.Supplier = supplier;

                ingredient.CurrentStock = ReadDecimal("Current stock", ingredient.CurrentStock, allowZero: true);
                ingredient.MinimumStock = ReadDecimal("Minimum stock", ingredient.MinimumStock, allowZero: true);
                ingredient.UnitPrice = ReadDecimal("Price per unit", ingredient.UnitPrice, allowZero: false);

                unitOfWork.Ingredients.Update(ingredient);
                unitOfWork.Complete();

                Console.WriteLine("\nIngredient updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.ReadLine();
            }
        }

        private static decimal ReadDecimal(string label, decimal current, bool allowZero)
        {
            Console.Write($"{label} [{current}]: ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            if (decimal.TryParse(input, out decimal value) && (value > 0 || (allowZero && value == 0)))
                return value;

            Console.WriteLine("Invalid value. Keeping the current one.");
            return current;
        }
    }
}
