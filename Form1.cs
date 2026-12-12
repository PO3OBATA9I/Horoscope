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
                MessageBox.Show("Дата рождения не может быть в будущем!","Предупреждение",MessageBoxButtons.OK,MessageBoxIcon.Warning);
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

            // --- 1. ЗНАК ЗОДИАКА ---
            rtbZodiac.AppendText($"Знак зодиака: {zodiacSign}\r\n");
            rtbZodiac.AppendText($"Описание: {zodiacDescription}\r\n\r\n");

            // --- 2. НУМЕРОЛОГИЯ ---
            rtbZodiac.AppendText("=============================\r\n");
            rtbZodiac.AppendText("НУМЕРОЛОГИЧЕСКИЙ РАСЧЁТ\r\n");
            rtbZodiac.AppendText("=============================\r\n");

            int lifePathNumber = GetNumerologyNumber(birthDate);
            string numerologyDesc = GetNumerologyDescription(lifePathNumber);
            SetNumerologyImage(lifePathNumber);

            rtbZodiac.AppendText($"Ваше персональное число: {lifePathNumber}\r\n");
            rtbZodiac.AppendText($"Значение: {numerologyDesc}\r\n\r\n");

            // --- 3. ВОСТОЧНЫЙ ГОРОСКОП (животное + стихия) ---
            string chineseZodiac = GetChineseZodiac(birthDate.Year);
            SetChineseZodiacImage(chineseZodiac);

            string element = GetElement(birthDate.Year);
            SetElementImage(element);

            rtbZodiac.AppendText("=============================\r\n");
            rtbZodiac.AppendText("ВОСТОЧНЫЙ ГОРОСКОП\r\n");
            rtbZodiac.AppendText("=============================\r\n");
            rtbZodiac.AppendText($"Животное: {chineseZodiac}\r\n");
            rtbZodiac.AppendText($"Стихия: {element}\r\n");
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

        private string GetChineseZodiac(int year)
        {
            int index = (year - 4) % 12;
            if (index < 0) index += 12;

            switch (index)
            {
                case 0: return "Крыса";
                case 1: return "Бык";
                case 2: return "Тигр";
                case 3: return "Кролик";
                case 4: return "Дракон";
                case 5: return "Змея";
                case 6: return "Лошадь";
                case 7: return "Коза";
                case 8: return "Обезьяна";
                case 9: return "Петух";
                case 10: return "Собака";
                case 11: return "Свинья";
                default: return "";
            }
        }

        private void SetZodiacImage(string sign)
        {
            switch (sign)
            {
                case "Овен": ZodiacImage.Image = Properties.Resources.Овен; break;
                case "Козерог": ZodiacImage.Image = Properties.Resources.Козерог; break;
                case "Водолей": ZodiacImage.Image = Properties.Resources.Водолей; break;
                case "Рыбы": ZodiacImage.Image = Properties.Resources.Рыбы; break;
                case "Весы": ZodiacImage.Image = Properties.Resources.Весы; break;
                case "Лев": ZodiacImage.Image = Properties.Resources.Лев; break;
                case "Скорпион": ZodiacImage.Image = Properties.Resources.Скорпион; break;
                case "Дева": ZodiacImage.Image = Properties.Resources.Дева; break;
                case "Близнецы": ZodiacImage.Image = Properties.Resources.Близнецы; break;
                case "Телец": ZodiacImage.Image = Properties.Resources.Телец; break;
                case "Рак": ZodiacImage.Image = Properties.Resources.Рак; break;
                case "Стрелец": ZodiacImage.Image = Properties.Resources.Стрелец; break;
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
        private void SetChineseZodiacImage(string animal)
        {
            switch (animal)
            {
                case "Крыса": ChineseZodiacImage.Image = Properties.Resources.крыса; break;
                case "Бык": ChineseZodiacImage.Image = Properties.Resources.бык; break;
                case "Тигр": ChineseZodiacImage.Image = Properties.Resources.тигр; break;
                case "Кролик": ChineseZodiacImage.Image = Properties.Resources.кролик; break;
                case "Дракон": ChineseZodiacImage.Image = Properties.Resources.дракон; break;
                case "Змея": ChineseZodiacImage.Image = Properties.Resources.змея; break;
                case "Лошадь": ChineseZodiacImage.Image = Properties.Resources.лошадь; break;
                case "Коза": ChineseZodiacImage.Image = Properties.Resources.коза; break;
                case "Обезьяна": ChineseZodiacImage.Image = Properties.Resources.обезьяна; break;
                case "Петух": ChineseZodiacImage.Image = Properties.Resources.петух; break;
                case "Собака": ChineseZodiacImage.Image = Properties.Resources.собака; break;
                case "Свинья": ChineseZodiacImage.Image = Properties.Resources.свинья; break;
            }
        }

        private string GetElement(int year)
        {
            // Простое деление на 4 для стихий
            int index = year % 4;
            switch (index)
            {
                case 0: return "Ветер";
                case 1: return "Огонь";
                case 2: return "Вода";
                default: return "Земля";
            }
        }

        private void SetElementImage(string element)
        {
            switch (element)
            {
                case "Огонь": ElementImage.Image = Properties.Resources.огонь; break;
                case "Вода": ElementImage.Image = Properties.Resources.вода; break;
                case "Земля": ElementImage.Image = Properties.Resources.земля; break;
                case "Ветер": ElementImage.Image = Properties.Resources.ветер; break;
            }
        }

        private void SetNumerologyImage(int number)
{
    switch (number)
    {
        case 1: NumerologyImage.Image = Properties.Resources.one; break;
        case 2: NumerologyImage.Image = Properties.Resources.two; break;
        case 3: NumerologyImage.Image = Properties.Resources.three; break;
        case 4: NumerologyImage.Image = Properties.Resources.four; break;
        case 5: NumerologyImage.Image = Properties.Resources.five; break;
        case 6: NumerologyImage.Image = Properties.Resources.six; break;
        case 7: NumerologyImage.Image = Properties.Resources.seven; break;
        case 8: NumerologyImage.Image = Properties.Resources.eight; break;
        case 9: NumerologyImage.Image = Properties.Resources.nine; break;
            }
}

    }
}
