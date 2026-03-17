using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarApp
{
    public class Car
    {
        // Публичные поля со значениями по умолчанию
        public string brand = "Unknown";
        public string model = "Unknown";
        public int year = 2000;

        // Пустой конструктор (без параметров)
        public Car()
        {
        }

        // Метод для получения информации об автомобиле
        public string GetCarInfo()
        {
            return $"Марка: {brand}, Модель: {model}, Год выпуска: {year}";
        }
    }
}
