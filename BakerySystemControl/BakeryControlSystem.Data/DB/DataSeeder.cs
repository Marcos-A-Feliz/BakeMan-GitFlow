using BakeryControlSystem.Domain;

namespace BakeryControlSystem.Data.DB
{
    /// <summary>
    /// Carga datos de ejemplo la primera vez que se crea la base de datos local.
    /// Solo inserta si las tablas están vacías.
    /// </summary>
    public static class DataSeeder
    {
        public static void Seed(BakeryDbContext context)
        {
            SeedIngredients(context);
            SeedProducts(context);
            context.SaveChanges();
        }

        private static void SeedIngredients(BakeryDbContext context)
        {
            if (context.Ingredients.Any())
                return;

            context.Ingredients.AddRange(
                new Ingredient
                {
                    Name = "Harina de trigo",
                    Description = "Harina de trigo para pan",
                    Unit = MeasurementUnit.Kilogram,
                    CurrentStock = 80,
                    MinimumStock = 30,
                    MaximumStock = 200,
                    UnitPrice = 45m,
                    Supplier = "Distribuidora Central",
                    LastRestockDate = DateTime.Now,
                    ExpirationDate = DateTime.Now.AddDays(90)
                },
                new Ingredient
                {
                    Name = "Azúcar",
                    Description = "Azúcar blanca refinada",
                    Unit = MeasurementUnit.Kilogram,
                    CurrentStock = 40,
                    MinimumStock = 15,
                    MaximumStock = 100,
                    UnitPrice = 38m,
                    Supplier = "Distribuidora Central",
                    LastRestockDate = DateTime.Now,
                    ExpirationDate = DateTime.Now.AddDays(180)
                },
                new Ingredient
                {
                    Name = "Mantequilla",
                    Description = "Mantequilla sin sal",
                    Unit = MeasurementUnit.Kilogram,
                    CurrentStock = 5,
                    MinimumStock = 10,
                    MaximumStock = 50,
                    UnitPrice = 320m,
                    Supplier = "Lácteos del Valle",
                    LastRestockDate = DateTime.Now,
                    ExpirationDate = DateTime.Now.AddDays(20)
                },
                new Ingredient
                {
                    Name = "Huevos",
                    Description = "Huevos frescos",
                    Unit = MeasurementUnit.Dozen,
                    CurrentStock = 25,
                    MinimumStock = 10,
                    MaximumStock = 60,
                    UnitPrice = 110m,
                    Supplier = "Granja Los Pinos",
                    LastRestockDate = DateTime.Now,
                    ExpirationDate = DateTime.Now.AddDays(15)
                },
                new Ingredient
                {
                    Name = "Levadura",
                    Description = "Levadura seca instantánea",
                    Unit = MeasurementUnit.Package,
                    CurrentStock = 30,
                    MinimumStock = 10,
                    MaximumStock = 80,
                    UnitPrice = 55m,
                    Supplier = "Distribuidora Central",
                    LastRestockDate = DateTime.Now,
                    ExpirationDate = DateTime.Now.AddDays(120)
                });
        }

        private static void SeedProducts(BakeryDbContext context)
        {
            if (context.Products.Any())
                return;

            context.Products.AddRange(
                new Product
                {
                    Name = "Pan de agua",
                    Description = "Pan tradicional de corteza crujiente",
                    Category = "Pan",
                    SalePrice = 10m,
                    ProductionCost = 6m,
                    ProfitMargin = 40m
                },
                new Product
                {
                    Name = "Croissant",
                    Description = "Croissant de mantequilla",
                    Category = "Repostería",
                    SalePrice = 60m,
                    ProductionCost = 35m,
                    ProfitMargin = 41.67m
                },
                new Product
                {
                    Name = "Bizcocho de vainilla",
                    Description = "Bizcocho esponjoso de vainilla",
                    Category = "Bizcochos",
                    SalePrice = 350m,
                    ProductionCost = 200m,
                    ProfitMargin = 42.86m
                });
        }
    }
}
