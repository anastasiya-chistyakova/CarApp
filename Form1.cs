using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarApp
{
    public partial class Form1 : Form
    {
        // Список для хранения автомобилей
        private List<Car> cars = new List<Car>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnShowCars_Click(object sender, EventArgs e)
        {
            // Очищаем список перед добавлением новых элементов
            cars.Clear();
            listBoxCars.Items.Clear();

            // Создаем объекты Car с использованием инициализаторов объектов
            Car car1 = new Car
            {
                brand = "Toyota",
                model = "Camry",
                year = 2020
            };

            Car car2 = new Car
            {
                brand = "BMW",
                model = "X5",
                year = 2022
            };

            Car car3 = new Car
            {
                brand = "Lada",
                model = "Vesta"
                // year не указываем, поэтому останется значение по умолчанию 2000
            };

            // Добавляем автомобили в список
            cars.Add(car1);
            cars.Add(car2);
            cars.Add(car3);

            // Выводим информацию об автомобилях в ListBox
            foreach (Car car in cars)
            {
                listBoxCars.Items.Add(car.GetCarInfo());
            }
        }
    }
}