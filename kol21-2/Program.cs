using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kollok21_2
{
    class Program
    {
        static void Main()
        {
            Schedule schedule = new Schedule("Факультет информатики");

            for (int i = 0; i < 5; i++)
            {
                schedule.Add(new Lesson());
            }


            schedule.Add(new Lesson("Матанализ", 1, 0, WeekDays.Monday, "11"));
            schedule.Add(new Lesson("Алгебра", 2, 1, WeekDays.Tuesday, "12"));
            schedule.Add(new Lesson("Программирование", 3, 2, WeekDays.Wednesday, "13"));
            schedule.Add(new Lesson("Физика", 1, 0, WeekDays.Monday, "11"));

            // Вывод всего расписания
            Console.WriteLine(schedule.ToString());

            // Примеры использования метода Count
            Console.WriteLine("=== Примеры использования метода Count ===");

            // Количество учебных пар в указанный день недели
            Console.WriteLine($"Пар в понедельник: {schedule.Count(x => x == WeekDays.Monday)}");

            // Количество учебных пар для указанных групп
            Console.WriteLine($"Пар для групп 11 и 12: {schedule.Count(x => x == "11" || x == "12")}");

            // Количество учебных пар для заданной группы в заданный день недели
            Console.WriteLine($"Пар для группы 11 в субботу или воскресенье: {schedule.Count((x, y) => (x == "11" && (y == WeekDays.Saturday || y == WeekDays.Sunday)))}");

            // Количество учебных пар по заданному предмету на заданной неделе
            Console.WriteLine($"Пар по Матанализу на первой неделе: {schedule.Count((x, y) => x.Contains("Матанализ") && y == 1)}");

            // Дополнительные примеры
            Console.WriteLine($"Пар во вторник: {schedule.Count(x => x == WeekDays.Tuesday)}");
            Console.WriteLine($"Пар для группы 13: {schedule.Count(x => x == "13")}");
            Console.WriteLine($"Пар для группы 12 в среду: {schedule.Count((x, y) => x == "12" && y == WeekDays.Wednesday)}");
        }
    }
}
