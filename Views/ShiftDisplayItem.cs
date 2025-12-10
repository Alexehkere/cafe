using System;
using Avalonia.Media;
using MyApp.Models;

namespace MyApp.Views
{
    public class ShiftDisplayItem
    {
        private readonly GlobalShift _shift;

        public ShiftDisplayItem(GlobalShift shift)
        {
            _shift = shift;
        }

        public GlobalShift Shift => _shift;

        public int Id => _shift.Id;
        public string Name => _shift.Name;
        public DateTime Date => _shift.Date;
        public int EmployeeCount => _shift.EmployeeIds.Count;

        public string Status
        {
            get
            {
                return EmployeeCount switch
                {
                    0 => "Нет сотрудников",
                    < 4 => $"Неполный штат ({EmployeeCount}/7)",
                    <= 7 => $"Укомплектована ({EmployeeCount}/7)",
                    _ => "Переполнена"
                };
            }
        }

        public IBrush StatusColor
        {
            get
            {
                return EmployeeCount switch
                {
                    0 => Brushes.Red,
                    < 4 => Brushes.Orange,
                    <= 7 => Brushes.LimeGreen,
                    _ => Brushes.Red
                };
            }
        }
    }
}