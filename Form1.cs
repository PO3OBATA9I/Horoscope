using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Гороскоп
{
    public partial class Grafic : Form
    {
        public Grafic()
        {
            InitializeComponent();
        }

        // Твой код (вывод текущей даты при запуске)
        private void Grafic_Load(object sender, EventArgs e)
        {
            datenow.Text = DateTime.Now.ToString("d MMMM yyyy");
        }

        // Событие нажатия на кнопку "Рассчитать" (дважды кликни по кнопке в дизайнере, чтобы создать этот метод)
        private void btn_Calculate_Click(object sender, EventArgs e)
        {
            DateTime birthDate = dateTimePicker1.Value.Date;
            DateTime today = DateTime.Today;

            if (birthDate > today)
            {
                MessageBox.Show("Дата рождения не может быть в будущем!");
                return;
            }

            // --- 1. День недели ---
            string[] daysOfWeek = {"Воскресенье", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };
            string dayName = daysOfWeek[(int)birthDate.DayOfWeek];

            // --- 2. Високосность ---
            bool isLeap = DateTime.IsLeapYear(birthDate.Year);
            string leapText = isLeap ? "Високосный" : "Невисокосный";

            // --- 3. Сколько дней прожито ---
            TimeSpan livedTime = today - birthDate;
            int daysLived = livedTime.Days;

            // --- 4. Дней до или после Дня рождения ---
            DateTime thisYearBirthday = birthDate.AddYears(today.Year - birthDate.Year);
            string birthdayText;

            if (thisYearBirthday == today)
            {
                birthdayText = "С Днём Рождения! 🎉";
            }
            else if (thisYearBirthday > today)
            {
                int daysUntil = (thisYearBirthday - today).Days;
                birthdayText = $"До дня рождения осталось: {daysUntil} дн.";
            }
            else
            {
                DateTime nextBirthday = thisYearBirthday.AddYears(1);
                int daysUntil = (nextBirthday - today).Days;
                birthdayText = $"До следующего дня рождения: {daysUntil} дн.";
            }

            // --- 5. Полных лет ---
            int age = today.Year - birthDate.Year;
            if (today < birthDate.AddYears(age))
            {
                age--;
            }

            // --- 6. Знак зодиака ---
            string zodiacSign = GetZodiacSign(birthDate);
            string zodiacDescription = GetZodiacDescription(zodiacSign);
            
            SetZodiacImage(zodiacSign);

            // --- ВЫВОД РЕЗУЛЬТАТОВ В RichTextBox ---
            rtbInfo.Clear();
            rtbInfo.AppendText($"Дата рождения: {birthDate:dd.MM.yyyy}\r\n");
            rtbInfo.AppendText($"День недели: {dayName}\r\n");
            rtbInfo.AppendText($"Год: {leapText}\r\n");
            rtbInfo.AppendText($"Прожито дней: {daysLived}\r\n");
            rtbInfo.AppendText($"Полных лет: {age}\r\n");
            rtbInfo.AppendText($"{birthdayText}\r\n");

            rtbZodiac.Clear();
            rtbZodiac.AppendText($"Знак зодиака: {zodiacSign}\r\n");
            rtbZodiac.AppendText($"Описание: {zodiacDescription}\n");

            // --- НОВЫЙ БЛОК НУМЕРОЛОГИИ ---
            rtbZodiac.AppendText("=============================\n");
            rtbZodiac.AppendText("НУМЕРОЛОГИЧЕСКИЙ РАСЧЁТ\n");
            rtbZodiac.AppendText("=============================\n");

            // 1. Получаем число
            int lifePathNumber = GetNumerologyNumber(birthDate);

            // 2. Получаем описание
            string numerologyDesc = GetNumerologyDescription(lifePathNumber);

            SetNumerologyImage(lifePathNumber);

            // 3. Выводим на экран
            rtbZodiac.AppendText($"Ваше персональное число: {lifePathNumber}\n");
            rtbZodiac.AppendText($"Значение: {numerologyDesc}\n");
        }

        // --- ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ---

        private string GetZodiacSign(DateTime date)
        {
            int month = date.Month;
            int day = date.Day;

            if ((month == 3 && day >= 21) || (month == 4 && day <= 20)) return "Овен";
            if ((month == 4 && day >= 21) || (month == 5 && day <= 20)) return "Телец";
            if ((month == 5 && day >= 21) || (month == 6 && day <= 20)) return "Близнецы";
            if ((month == 6 && day >= 21) || (month == 7 && day <= 22)) return "Рак";
            if ((month == 7 && day >= 23) || (month == 8 && day <= 22)) return "Лев";
            if ((month == 8 && day >= 23) || (month == 9 && day <= 22)) return "Дева";
            if ((month == 9 && day >= 23) || (month == 10 && day <= 22)) return "Весы";
            if ((month == 10 && day >= 23) || (month == 11 && day <= 21)) return "Скорпион";
            if ((month == 11 && day >= 22) || (month == 12 && day <= 21)) return "Стрелец";
            if ((month == 12 && day >= 22) || (month == 1 && day <= 19)) return "Козерог";
            if ((month == 1 && day >= 20) || (month == 2 && day <= 18)) return "Водолей";
            return "Рыбы";
        }

        private string GetZodiacDescription(string sign)
        {
            switch (sign)
            {
                case "Овен": return "Энергичные, инициативные и смелые.";
                case "Телец": return "Надежные, терпеливые и практичные.";
                case "Близнецы": return "Общительные, любознательные и адаптивные.";
                case "Рак": return "Заботливые, эмоциональные и преданные.";
                case "Лев": return "Уверенные, щедрые и прирожденные лидеры.";
                case "Дева": return "Аналитичные, трудолюбивые и внимательные к деталям.";
                case "Весы": return "Дипломатичные, справедливые и общительные.";
                case "Скорпион": return "Страстные, решительные и загадочные.";
                case "Стрелец": return "Оптимистичные, свободолюбивые и любящие приключения.";
                case "Козерог": return "Целеустремленные, ответственные и дисциплинированные.";
                case "Водолей": return "Независимые, оригинальные и прогрессивные.";
                case "Рыбы": return "Чувствительные, творческие и интуитивные.";
                default: return "";
            }
        }

        private void SetZodiacImage(string sign)
        {
            switch (sign)
            {
                case "Овен": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Овен.jpg"); break;
                case "Козерог": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Козерог.jpg"); break;
                case "Водолей": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Водолей.jpg"); break;
                case "Рыбы": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Рыбы.jpg"); break;
                case "Весы": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Весы.jpg"); break;
                case "Лев": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Лев.jpg"); break;
                case "Скорпион": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Скорпион.jpg"); break;
                case "Дева": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Дева.jpg"); break;
                case "Близнецы": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Близнецы.jpg"); break;
                case "Телец": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Телец.jpg"); break;
                case "Рак": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Рак.jpg"); break;
                case "Стрелец": ZodiacImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\Стрелец.jpg"); break;
                default: ZodiacImage.Image = null; break;
            }
        }

        // Метод считает нумерологическое число (1-9)
        private int GetNumerologyNumber(DateTime date)
        {
            // Превращаем дату в строку без точек: "16022028"
            string dateString = date.ToString("ddMMyyyy");
            int sum = 0;

            // Складываем все цифры
            foreach (char c in dateString)
            {
                sum += int.Parse(c.ToString());
            }

            // Складываем цифры получившегося числа, пока не останется одна
            while (sum > 9)
            {
                int tempSum = 0;
                foreach (char c in sum.ToString())
                {
                    tempSum += int.Parse(c.ToString());
                }
                sum = tempSum;
            }
            return sum;
        }

        // Метод выдает описание для числа
        private string GetNumerologyDescription(int number)
        {
            switch (number)
            {
                case 1: return "Лидерство, независимость, инициативность.";
                case 2: return "Дипломатичность, умение работать в паре, мягкость.";
                case 3: return "Творчество, общительность, оптимизм.";
                case 4: return "Стабильность, трудолюбие, надежность.";
                case 5: return "Свобода, перемены, любознательность.";
                case 6: return "Забота, гармония, ответственность.";
                case 7: return "Аналитический склад ума, духовность, уединение.";
                case 8: return "Стремление к успеху, власть, материальные блага.";
                case 9: return "Гуманизм, мудрость, завершение цикла.";
                default: return "";
            }
        }
private void SetNumerologyImage(int number)
{
    switch (number)
    {
        case 1: NumerologyImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\1.png"); break;
        case 2: NumerologyImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\2.png"); break;
        case 3: NumerologyImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\3.png"); break;
        case 4: NumerologyImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\4.png"); break;
        case 5: NumerologyImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\5.png"); break;
        case 6: NumerologyImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\6.png"); break;
        case 7: NumerologyImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\7.png"); break;
        case 8: NumerologyImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\8.png"); break;
        case 9: NumerologyImage.Image = Image.FromFile(@"C:\Users\stud.R213-02\Documents\11ОП Урбанская\Гороскоп\Properties\Photos\9.png"); break;
    }
}
    }
}