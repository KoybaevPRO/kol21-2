using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kollok21_2
{
    public class Lesson
    {
        private static int _alphabetCounter = 0;
        private static readonly Random _random = new Random();
        private static readonly List<Lesson> _generatedLessons = new List<Lesson>();

        public string Label { get; set; }
        public int Number { get; set; }
        public int WeekNumber { get; set; }
        public WeekDays WeekDay { get; set; }
        public string GroupNumber { get; set; }

        public Lesson()
        {
            do
            {
                Label = GetNextAlphabetLabel();
                Number = _random.Next(1, 7);
                WeekNumber = _random.Next(0, 3);
                WeekDay = (WeekDays)_random.Next(0, 7);
                GroupNumber = new[] { "11", "12", "13" }[_random.Next(0, 3)];
            }
            while (IsDuplicateLesson());

            _generatedLessons.Add(this);
        }

        public Lesson(string label, int number, int weekNumber, WeekDays weekDay, string groupNumber)
        {
            Label = label;
            Number = number;
            WeekNumber = weekNumber;
            WeekDay = weekDay;
            GroupNumber = groupNumber;
        }

        private string GetNextAlphabetLabel()
        {
            if (_alphabetCounter >= 26)
            {
                _alphabetCounter = 0;
            }

            char labelChar = (char)('A' + _alphabetCounter);
            _alphabetCounter++;
            return labelChar.ToString();
        }

        private bool IsDuplicateLesson()
        {
            return _generatedLessons.Any(lesson =>
                lesson.Number == Number &&
                lesson.WeekNumber == WeekNumber &&
                lesson.WeekDay == WeekDay &&
                lesson.GroupNumber == GroupNumber);
        }

        public override string ToString()
        {
            string weekInfo;
            switch (WeekNumber)
            {
                case 0:
                    weekInfo = "каждую неделю";
                    break;
                case 1:
                    weekInfo = "первая неделя";
                    break;
                case 2:
                    weekInfo = "вторая неделя";
                    break;
                default:
                    weekInfo = "неизвестная неделя";
                    break;
            }

            return $"{Label}, {Number} пара {WeekDay}, {GroupNumber} группа, {weekInfo}";
        }
    }
}
