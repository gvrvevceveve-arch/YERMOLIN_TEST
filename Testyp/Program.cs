using System;
using MyLibrary;

namespace TestYP 
{
    class Program
    {
        static void Main(string[] args)
        {
            // Создаем объект нашей библиотеки
            LibraryFunctions lib = new LibraryFunctions();

            Console.WriteLine("--- ТЕСТИРОВАНИЕ БИБЛИОТЕКИ ---\n");

            // 1. Получение данных
            Console.WriteLine($"Название: {lib.GetLibraryName()}");
            Console.WriteLine($"Главный библиотекарь: {lib.GetChiefLibrarian()}\n");

            // 2. Список сотрудников
            Console.WriteLine("Список сотрудников:");
            foreach (var staff in lib.GetStaff())
            {
                Console.WriteLine($"- {staff}");
            }
            Console.WriteLine();

            // 3. Смена главного библиотекаря (с проверкой)
            lib.SetChiefLibrarian("Неизвестный В.В."); // Выдаст ошибку
            lib.SetChiefLibrarian("Петров П.С.");      // Сработает
            Console.WriteLine($"Новый главный библиотекарь: {lib.GetChiefLibrarian()}\n");

            // 4. Генерация кода книги
            string bookCode = lib.GenerateBookCode("FICTION", 12345);
            Console.WriteLine($"Сгенерированный код книги: {bookCode}\n");

            // 5. Добавление нового сотрудника
            lib.AddStaff("Смирнов А.А.");
            Console.WriteLine("Обновленный список сотрудников:");
            foreach (var staff in lib.GetStaff())
            {
                Console.WriteLine($"- {staff}");
            }

            Console.ReadKey();
        }
    }
}