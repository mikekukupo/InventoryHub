// Copilot helped align the frontend model with the backend JSON structure,
// including support for the nested Category object.
 public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public int Stock { get; set; }
        public Category? Category { get; set; }
    }