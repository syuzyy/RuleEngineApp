using RuleEngineApp.Interfaces;

namespace RuleEngineApp.Models
{
    class Product : IEntity
    {
        public int Id { get; }
        public string EntityType => "Product";
        public string Name { get; }
        public decimal Price { get; }
        public int Stock { get; }

        public Product(int id, string name, decimal price, int stock)
        {
            Id = id;
            Name = name;
            Price = price;
            Stock = stock;
        }
    }

    class Customer : IEntity
    {
        public int Id { get; }
        public string EntityType => "Customer";
        public string FullName { get; }
        public string Email { get; }
        public int Age { get; }

        public Customer(int id, string fullName, string email, int age)
        {
            Id = id;
            FullName = fullName;
            Email = email;
            Age = age;
        }
    }
}
