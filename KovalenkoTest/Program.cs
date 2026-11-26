using KovalenkoLibraryLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KovalenkoTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ТЕСТИРОВАНИЕ БИБЛИОТЕКИ ГОРОДСКОЙ БИБЛИОТЕКИ Г. ЧИТЫ ===\n");

            // Создаем экземпляр нашего класса
            LibraryFunctions library = new LibraryFunctions();

            // 1. Тест метода GetLibraryName()
            Console.WriteLine($"1. Название библиотеки: {library.GetLibraryName()}");

            // 2. Тест метода GetChiefLibrarian()
            Console.WriteLine($"2. Текущий главный библиотекарь: {library.GetChiefLibrarian()}");

            // 3. Тест метода GetStaff()
            Console.WriteLine("\n3. Список сотрудников:");
            foreach (var staffMember in library.GetStaff())
            {
                Console.WriteLine($"   - {staffMember}");
            }

            // 4. Тест метода AddStaff()
            Console.WriteLine("\n4. Добавляем нового сотрудника (Смирнов А.А.)...");
            library.AddStaff("Смирнов А.А.");
            Console.WriteLine("   Обновленный список сотрудников:");
            foreach (var staffMember in library.GetStaff())
            {
                Console.WriteLine($"   - {staffMember}");
            }

            // 5. Тест метода SetChiefLibrarian()
            Console.WriteLine("\n5. Пытаемся сменить главного библиотекаря:");

            // Попытка 1: Сотрудник есть в списке (успешно)
            string existingStaff = "Петров П.С.";
            bool result1 = library.SetChiefLibrarian(existingStaff);
            Console.WriteLine($"   Попытка назначить '{existingStaff}': {(result1 ? "Успешно" : "Отказано")}");
            Console.WriteLine($"   Новый главный библиотекарь: {library.GetChiefLibrarian()}");

            // Попытка 2: Сотрудника НЕТ в списке (отказ)
            string nonExistingStaff = "Неизвестный В.В.";
            bool result2 = library.SetChiefLibrarian(nonExistingStaff);
            Console.WriteLine($"   Попытка назначить '{nonExistingStaff}': {(result2 ? "Успешно" : "Отказано (нет в списке)")}");
            Console.WriteLine($"   Главный библиотекарь остался прежним: {library.GetChiefLibrarian()}");

            // 6. Тест метода GenerateBookCode()
            Console.WriteLine("\n6. Генерация кодов книг:");

            // Генерируем случайный номер (имитируем "случайный номер" из ТЗ)
            Random random = new Random();

            string category1 = "FIC"; // Фантастика
            int randomNumber1 = random.Next(100, 999);
            Console.WriteLine($"   Категория: {category1}, номер: {randomNumber1} -> Код: {library.GenerateBookCode(category1, randomNumber1)}");

            string category2 = "SCI"; // Наука
            int randomNumber2 = random.Next(100, 999);
            Console.WriteLine($"   Категория: {category2}, номер: {randomNumber2} -> Код: {library.GenerateBookCode(category2, randomNumber2)}");

            Console.WriteLine("\nТЕСТИРОВАНИЕ ЗАВЕРШЕНО");
            Console.ReadKey();
        }
    }
}







