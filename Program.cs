using RuleEngineApp.Exceptions;
using RuleEngineApp.Interfaces;
using RuleEngineApp.Models;
using RuleEngineApp.Services;

namespace RuleEngineApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            RuleEngine engine = new RuleEngine();
            RegisterRules(engine);

            IEntity[] entities = new IEntity[]
            {
                new Product(1, "Laptop", 999.99m, 10),
                new Product(2, "", -5.00m, -1),
                new Customer(3, "Syuzanna", "syuzanna@gmail.com", 25),
                new Customer(4, "", "not-email", 15)
            };

            Console.WriteLine("Fail Fast Mode");
            foreach (IEntity entity in entities)
            {
                try
                {
                    engine.ValidateFailFast(entity);
                    Console.WriteLine($"[OK] {entity.EntityType} #{entity.Id} passed validation.");
                }
                catch (RuleViolationException rve)
                {
                    Console.WriteLine($"[FAIL] {entity.EntityType} #{entity.Id} - Rule '{rve.RuleName}': {rve.Message}");
                }
            }

            Console.WriteLine();

            Console.WriteLine("Collect All Mode");
            foreach (IEntity entity in entities)
            {
                try
                {
                    engine.ValidateCollectAll(entity);
                    Console.WriteLine($"[OK] {entity.EntityType} #{entity.Id} passed validation.");
                }
                catch (EntityValidationException eve)
                {
                    Console.WriteLine($"[FAIL] {eve.Message}");
                    foreach (RuleViolationException rve in eve.Violations)
                    {
                        Console.WriteLine($"- Rule '{rve.RuleName}': {rve.Message}");
                    }
                }
            }
        }

        static void RegisterRules(RuleEngine engine)
        {
            engine.AddRule(new Rule(
                "ProductNameRequired",
                "Product",
                delegate (IEntity entity)
                {
                    Product p = (Product)entity;
                    if (string.IsNullOrWhiteSpace(p.Name))
                    throw new RuleViolationException("ProductNameRequired", "Product name must not be empty.");
                }));

            engine.AddRule(new Rule(
                "ProductPricePositive",
                "Product",
                delegate (IEntity entity)
                {
                    Product p = (Product)entity;
                    if (p.Price <= 0)
                        throw new RuleViolationException("ProductPricePositive", "Product price must be greater than zero.");
                }));

            engine.AddRule(new Rule(
                "ProductStockNonNegative",
                "Product",
                delegate (IEntity entity)
                {
                    Product p = (Product)entity;
                    if (p.Stock < 0)
                        throw new RuleViolationException("ProductStockNonNegative", "Product stock must not be negative.");
                }));

            engine.AddRule(new Rule(
                "CustomerNameRequired",
                "Customer",
                delegate (IEntity entity)
                {
                    Customer c = (Customer)entity;
                    if (string.IsNullOrWhiteSpace(c.FullName))
                        throw new RuleViolationException("CustomerNameRequired", "Customer full name must not be empty.");
            }));

            engine.AddRule(new Rule(
                "CustomerEmailValid",
                "Customer",
                delegate (IEntity entity)
                {
                    Customer c = (Customer)entity;
                    if (!c.Email.Contains("@"))
                        throw new RuleViolationException("CustomerEmailValid", "Customer email must contain '@'.");
                }));

            engine.AddRule(new Rule(
                "CustomerAgeAdult",
                "Customer",
                delegate (IEntity entity)
                {
                    Customer c = (Customer)entity;
                    if (c.Age < 18)
                        throw new RuleViolationException("CustomerAgeAdult", "Customer must be at least 18 years old.");
                }));
        }
    }
}
