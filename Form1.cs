using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace lab8d
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       
        class Car
        {
            public string Brand { get; set; }  // Марка автомобіля
            public string Model { get; set; }  // Модель
            public int Year { get; set; }   // Рік випуску
              
            // Конструктор

            public Car(string brand, string model, int year)
            {
                this.Brand = brand;
                this.Model = model;
                this.Year = year;
            }

            // Текстове представлення автомобіля
            public override string ToString()
            {
                return $"Марка: {Brand}\nМодель: {Model}\nРік: {Year}\n";
            }
        }

        // =====================================================
        // КЛАС CarList — власна колекція автомобілів
        // Реалізує інтерфейс IEnumerable, щоб працював foreach
        // =====================================================
        class CarList : IEnumerable
        {
            Car[] cars; // Масив автомобілів

            // Створення колекції з певною кількістю місць

            public CarList(int count)
            {
                cars = new Car[count];
            }

            // ІНДЕКСАТОР — дозволяє звертатися до CarList як до масиву
            public Car this[int index]
            {
                get { return cars[index]; }
                set { cars[index] = value; }
            }

            // Реалізація інтерфейсу IEnumerable
            // Метод повертає елементи один за одним через yield return
            public IEnumerator GetEnumerator()
            {
                foreach (Car c in cars)
                    yield return c;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string output = "Машини:\n\n";

            // Створення колекції
            CarList list = new CarList(5);

            // Заповнюємо колекцію
            list[0] = new Car("Tesla", "Model S", 2022);
            list[1] = new Car("BMW", "X5", 2019);
            list[2] = new Car("Toyota", "Camry", 2020);
            list[3] = new Car("Audi", "A6", 2021);
            list[4] = new Car("Mercedes", "E-Class", 2023);

            // Перебір елементів через foreach (працює завдяки IEnumerable)
            foreach (Car car in list)
            {
                output += car.ToString() + "\n";

            }
            // Виводимо результат

            label1.Text = output;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
