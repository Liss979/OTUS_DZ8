namespace DZ8_IAV
{
    public class Program
    {
        static void Main(string[] args)
        {
            string targetDirectory = args.Length > 0
                ? args[0]
                : @"C:\71";     // путь к папке сканирования

            var products = new List<Product>
            {
                new Product { Name = "Notebook", Price = 1200f, Weight = 2.5f },
                new Product { Name = "Phone",    Price = 1500f,  Weight = 0.2f },
                new Product { Name = "HDD",  Price = 150f, Weight = 0.8f }
            };

            Func<Product, float> getPrice;      // 1 способ - все отдельно и подробно  == Анонимный метод через delegate
            getPrice = delegate (Product product)
            {
                return product.Price; 
            };

            Func<Product, float> getWeight = product => product.Weight;     // 2 способ - короче запись - серез Лямбду

            //Product mostExpensive = products.GetMax(p => p.Price);
            // явная передача делегата getPrice как параметра в GetMax
            Product mostExpensive = NumericExtensions.GetMax<Product>(products, getPrice);          //Product mostExpensive = products.GetMax(p => p.Price); // Красивая запись


            // Product heaviest = products.GetMax(p => p.Weight);  // 3 способ - самая короткая запись !!!
            Product heaviest = products.GetMax(getWeight);


            Console.WriteLine($"Самый дорогой: {mostExpensive.Name}, цена = {mostExpensive.Price}");
            Console.WriteLine($"Самый тяжелый: {heaviest.Name}, вес = {heaviest.Weight}");

            // ---------------------------------------------   Часть-2 Сканируем папку  -----------------------------------------
            var dExplorer = new DirectoryExplorer();
            dExplorer.FileFound += (sender, e) =>
            {
                Console.WriteLine($"Найдено: {e.FileName}");

                // условия отмены - например, встретили файл с расширением ".pdf"   // if (e.FileName.Contains("stop")) == в имени файла stop
                if (string.Equals(Path.GetExtension(e.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    e.Cancel = true;
                    Console.WriteLine("Поиск остановлен пользователем (встретили .pdf)");
                }
            };

            dExplorer.StartScan(targetDirectory);    // старт сканирования




        }


    }
}
