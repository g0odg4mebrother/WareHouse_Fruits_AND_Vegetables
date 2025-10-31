using System;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace FruitsVegetablesApp
{
    class Program
    {
        static SqlConnection connection;
        static string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=FruitsVegetables;Trusted_Connection=True;";

        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== БАЗА ДАННЫХ 'ОВОЩИ И ФРУКТЫ' ===");
                Console.WriteLine("1 - Подключиться к базе данных");
                Console.WriteLine("2 - Отключиться от базы данных");
                Console.WriteLine("3 - Вся информация");
                Console.WriteLine("4 - Все названия");
                Console.WriteLine("5 - Все цвета");
                Console.WriteLine("6 - Статистика по калорийности");
                Console.WriteLine("7 - Количество овощей и фруктов");
                Console.WriteLine("8 - Фильтры по цвету и калорийности");
                Console.WriteLine("0 - Выход");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": Connect(); break;
                    case "2": Disconnect(); break;
                    case "3": ShowAllProducts(); break;
                    case "4": ShowAllNames(); break;
                    case "5": ShowAllColors(); break;
                    case "6": ShowCaloriesStats(); break;
                    case "7": ShowCounts(); break;
                    case "8": ShowFiltersMenu(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void Connect()
        {
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();
                Console.WriteLine("Успешное подключение к базе данных!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подключения: {ex.Message}");
            }
        }

        static void Disconnect()
        {
            connection?.Close();
            Console.WriteLine("Отключено от базы данных!");
        }

        static bool CheckConnection()
        {
            if (connection?.State != System.Data.ConnectionState.Open)
            {
                Console.WriteLine("Сначала подключитесь к базе данных!");
                return false;
            }
            return true;
        }

        static void ExecuteQuery(string query, Action<SqlDataReader> action)
        {
            if (!CheckConnection()) return;

            try
            {
                using (var cmd = new SqlCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    action(reader);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка выполнения запроса: {ex.Message}");
            }
        }

        // Задание 3: Основная функциональность
        static void ShowAllProducts()
        {
            Console.WriteLine("\n=== ВСЯ ИНФОРМАЦИЯ ===");
            ExecuteQuery("SELECT * FROM Products ORDER BY Type, Name", reader =>
            {
                Console.WriteLine("ID\tНазвание\t\tТип\t\tЦвет\t\tКалории");
                Console.WriteLine(new string('-', 70));
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]}\t{reader["Name"],-15}\t{reader["Type"],-10}\t{reader["Color"],-10}\t{reader["Calories"]} ккал");
                }
            });
        }

        static void ShowAllNames()
        {
            Console.WriteLine("\n=== ВСЕ НАЗВАНИЯ ===");
            ExecuteQuery("SELECT Name FROM Products ORDER BY Name", reader =>
            {
                int count = 0;
                while (reader.Read())
                {
                    Console.WriteLine($"• {reader["Name"]}");
                    count++;
                }
                Console.WriteLine($"\nВсего: {count} наименований");
            });
        }

        static void ShowAllColors()
        {
            Console.WriteLine("\n=== ВСЕ ЦВЕТА ===");
            ExecuteQuery("SELECT DISTINCT Color FROM Products ORDER BY Color", reader =>
            {
                int count = 0;
                while (reader.Read())
                {
                    Console.WriteLine($"• {reader["Color"]}");
                    count++;
                }
                Console.WriteLine($"\nВсего: {count} различных цветов");
            });
        }

        static void ShowCaloriesStats()
        {
            Console.WriteLine("\n=== СТАТИСТИКА ПО КАЛОРИЙНОСТИ ===");
            
            if (!CheckConnection()) return;

            try
            {
                var cmd = new SqlCommand("SELECT MAX(Calories) FROM Products", connection);
                Console.WriteLine($"Максимальная калорийность: {cmd.ExecuteScalar()} ккал");

                cmd.CommandText = "SELECT MIN(Calories) FROM Products";
                Console.WriteLine($"Минимальная калорийность: {cmd.ExecuteScalar()} ккал");

                cmd.CommandText = "SELECT AVG(Calories) FROM Products";
                Console.WriteLine($"Средняя калорийность: {Convert.ToDouble(cmd.ExecuteScalar()):F1} ккал");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        // Задание 4: Дополнительная функциональность
        static void ShowCounts()
        {
            Console.WriteLine("\n=== КОЛИЧЕСТВО ===");
            
            if (!CheckConnection()) return;

            try
            {
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Products WHERE Type = 'овощ'", connection);
                Console.WriteLine($"Количество овощей: {cmd.ExecuteScalar()}");

                cmd.CommandText = "SELECT COUNT(*) FROM Products WHERE Type = 'фрукт'";
                Console.WriteLine($"Количество фруктов: {cmd.ExecuteScalar()}");

                cmd.CommandText = "SELECT Color, COUNT(*) as Count FROM Products GROUP BY Color ORDER BY Count DESC";
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\nКоличество по цветам:");
                    while (reader.Read())
                    {
                        Console.WriteLine($"• {reader["Color"]}: {reader["Count"]} шт");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void ShowFiltersMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ФИЛЬТРЫ И ПОИСК ===");
                Console.WriteLine("1 - Количество продуктов заданного цвета");
                Console.WriteLine("2 - Продукты с калорийностью ниже указанной");
                Console.WriteLine("3 - Продукты с калорийностью выше указанной");
                Console.WriteLine("4 - Продукты с калорийностью в диапазоне");
                Console.WriteLine("5 - Желтые или красные продукты");
                Console.WriteLine("0 - Назад");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": ShowCountByColor(); break;
                    case "2": ShowProductsBelowCalories(); break;
                    case "3": ShowProductsAboveCalories(); break;
                    case "4": ShowProductsInCaloriesRange(); break;
                    case "5": ShowYellowRedProducts(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void ShowCountByColor()
        {
            Console.Write("Введите цвет: ");
            string color = Console.ReadLine();

            string query = "SELECT Type, COUNT(*) as Count FROM Products WHERE Color = @Color GROUP BY Type";
            
            if (!CheckConnection()) return;

            try
            {
                using (var cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Color", color);
                    using (var reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine($"\nКоличество продуктов цвета '{color}':");
                        bool hasResults = false;
                        while (reader.Read())
                        {
                            Console.WriteLine($"• {reader["Type"]}: {reader["Count"]} шт");
                            hasResults = true;
                        }
                        if (!hasResults)
                            Console.WriteLine("Продукты данного цвета не найдены.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void ShowProductsBelowCalories()
        {
            Console.Write("Введите максимальную калорийность: ");
            if (int.TryParse(Console.ReadLine(), out int maxCalories))
            {
                Console.WriteLine($"\nПродукты с калорийностью ниже {maxCalories} ккал:");
                ExecuteQuery($"SELECT Name, Type, Color, Calories FROM Products WHERE Calories < {maxCalories} ORDER BY Calories", reader =>
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"• {reader["Name"]} ({reader["Type"]}, {reader["Color"]}) - {reader["Calories"]} ккал");
                    }
                });
            }
            else
            {
                Console.WriteLine("Некорректное значение!");
            }
        }

        static void ShowProductsAboveCalories()
        {
            Console.Write("Введите минимальную калорийность: ");
            if (int.TryParse(Console.ReadLine(), out int minCalories))
            {
                Console.WriteLine($"\nПродукты с калорийностью выше {minCalories} ккал:");
                ExecuteQuery($"SELECT Name, Type, Color, Calories FROM Products WHERE Calories > {minCalories} ORDER BY Calories DESC", reader =>
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"• {reader["Name"]} ({reader["Type"]}, {reader["Color"]}) - {reader["Calories"]} ккал");
                    }
                });
            }
            else
            {
                Console.WriteLine("Некорректное значение!");
            }
        }

        static void ShowProductsInCaloriesRange()
        {
            Console.Write("Введите минимальную калорийность: ");
            if (!int.TryParse(Console.ReadLine(), out int minCalories))
            {
                Console.WriteLine("Некорректное значение!");
                return;
            }

            Console.Write("Введите максимальную калорийность: ");
            if (!int.TryParse(Console.ReadLine(), out int maxCalories))
            {
                Console.WriteLine("Некорректное значение!");
                return;
            }

            Console.WriteLine($"\nПродукты с калорийностью от {minCalories} до {maxCalories} ккал:");
            ExecuteQuery($"SELECT Name, Type, Color, Calories FROM Products WHERE Calories BETWEEN {minCalories} AND {maxCalories} ORDER BY Calories", reader =>
            {
                while (reader.Read())
                {
                    Console.WriteLine($"• {reader["Name"]} ({reader["Type"]}, {reader["Color"]}) - {reader["Calories"]} ккал");
                }
            });
        }

        static void ShowYellowRedProducts()
        {
            Console.WriteLine("\nЖелтые или красные продукты:");
            ExecuteQuery("SELECT Name, Type, Color, Calories FROM Products WHERE Color IN ('желтый', 'красный') ORDER BY Color, Name", reader =>
            {
                while (reader.Read())
                {
                    Console.WriteLine($"• {reader["Name"]} ({reader["Type"]}, {reader["Color"]}) - {reader["Calories"]} ккал");
                }
            });
        }
    }
}