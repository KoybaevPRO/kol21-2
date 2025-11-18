using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kollok21_2
{
    public class Schedule
    {
        public string Name { get; set; }
        public List<Lesson> Lessons { get; set; }

        public Schedule(string name)
        {
            Name = name;
            Lessons = new List<Lesson>();
        }

        public void Add(Lesson lesson)
        {
            Lessons.Add(lesson);
        }

        // Перегрузка метода Count для различных сценариев фильтрации
        public int Count(Func<WeekDays, bool> filter)
        {
            return Lessons.Count(lesson => filter(lesson.WeekDay));
        }

        public int Count(Func<string, bool> filter)
        {
            return Lessons.Count(lesson => filter(lesson.GroupNumber));
        }

        public int Count(Func<string, WeekDays, bool> filter)
        {
            return Lessons.Count(lesson => filter(lesson.GroupNumber, lesson.WeekDay));
        }

        public int Count(Func<string, int, bool> filter)
        {
            return Lessons.Count(lesson => filter(lesson.Label, lesson.WeekNumber));
        }

        public override string ToString()
        {
            if (Lessons.Count == 0)
            {
                return $"Расписание факультета '{Name}' пустое";
            }

            var result = $"Расписание факультета '{Name}':\n";
            for (int i = 0; i < Lessons.Count; i++)
            {
                result += $"{i + 1}. {Lessons[i]}\n";
            }
            return result;
        }
    }
}
