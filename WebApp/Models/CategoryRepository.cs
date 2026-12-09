namespace WebApp.Models
{
    public static class CategoryRepository
    {
        private static List<Category> _categories = new List<Category>
{
    new Category
    {
        CategoryId = 1,
        Name = "Computadoras",
        Description = "Computadoras de escritorio y laptops."
    },
    new Category
    {
        CategoryId = 2,
        Name = "Componentes",
        Description = "Procesadores, memorias RAM y tarjetas gráficas."
    },
    new Category
    {
        CategoryId = 3,
        Name = "Periféricos",
        Description = "Teclados, mouse, monitores y auriculares."
    },
    new Category
    {
        CategoryId = 4,
        Name = "Networking",
        Description = "Routers, switches y equipos de redes."
    },
    new Category
    {
        CategoryId = 5,
        Name = "Almacenamiento",
        Description = "Discos duros, SSD y dispositivos NAS."
    },
    new Category
    {
        CategoryId = 6,
        Name = "Servidores",
        Description = "Servidores y equipos de infraestructura IT."
    },
    new Category
    {
        CategoryId = 7,
        Name = "Software",
        Description = "Sistemas operativos y licencias de aplicaciones."
    },
    new Category
    {
        CategoryId = 8,
        Name = "Accesorios",
        Description = "Cables, adaptadores y accesorios tecnológicos."
    }
};

        public static void AddCategory(Category category)
        {
            var maxId = _categories.Max(c => c.CategoryId);
            category.CategoryId = maxId + 1;
            _categories.Add(category);
        }
        public static List<Category> GetCategories() => _categories;

        public static Category? GetCategoryById(int id) => _categories.FirstOrDefault(c => c.CategoryId == id);

        public static void UpdateCategory(Category category)
        {
            var existingCategory = _categories.FirstOrDefault(c => c.CategoryId == category.CategoryId);
            if (existingCategory != null)
            {
                existingCategory.Name = category.Name;
                existingCategory.Description = category.Description;
            }

        }

        public static void DeleteCategory(int id)
        {
            var categoryToDelete = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (categoryToDelete != null)
            {
                _categories.Remove(categoryToDelete);
            }
        }


    }
}
