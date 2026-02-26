using System;
using System.Collections;

namespace practicalwork7 { 
    //тест
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- ЗАДАНИЕ 4: Добавляем 1000 изделий ---");

            DynamicContainer<Product> container = new DynamicContainer<Product>();

            for (int i = 0; i < 1000; i++)
            {
                string material;
                if (i % 3 == 0) material = "Сталь";
                else if (i % 3 == 1) material = "Пластик";
                else material = "Дерево";

                string quality;
                if (i % 5 == 0) quality = "Высокое";
                else if (i % 5 == 1) quality = "Среднее";
                else quality = "Стандартное";

                Product product = new Product(
                    "Изделие-" + (i + 1),
                    material,
                    1000 + i,
                    quality
                );
                container.Add(product);
            }

            Console.WriteLine("  Всего добавлено: " + container.Count + " шт.");
            Console.WriteLine("  Ёмкость контейнера: " + container.Capacity);
            Console.WriteLine("\n  Проверка доступа по индексам:");
            Console.WriteLine("    Индекс [0]:   " + container[0]);
            Console.WriteLine("    Индекс [500]: " + container[500]);
            Console.WriteLine("    Индекс [999]: " + container[999]);

            Console.WriteLine("\n\n--- ЗАДАНИЕ 5: Тестирование RemoveAt и Insert ---");

            DynamicContainer<Product> testContainer = new DynamicContainer<Product>();

            testContainer.Add(new Product("Стол", "Дерево", 101, "Высокое"));
            testContainer.Add(new Product("Стул", "Дерево", 102, "Стандартное"));
            testContainer.Add(new Product("Шкаф", "ЛДСП", 103, "Высокое"));
            testContainer.Add(new Product("Кресло", "Кожа", 104, "Экстра"));
            testContainer.Add(new Product("Диван", "Ткань", 105, "Стандартное"));

            // тест RemoveAt
            Console.WriteLine("  Удаляем элемент с индексом 1 (Стул):");
            testContainer.RemoveAt(1);
            testContainer.All();

            // тест Insert
            Console.WriteLine("  Вставляем 'Тумба' на позицию 2:");
            testContainer.Insert(2, new Product("Тумба", "Пластик", 106, "Среднее"));
            testContainer.All();

            Console.WriteLine("\n--- ЗАДАНИЕ 5: Проверка обработки некорректных индексов ---");

            Console.WriteLine("\n Обращение по отрицательному индексу [-1]:");
            try
            {
                Product p = testContainer[-1];
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine( ex.Message);
            }

          
        }
    }
}