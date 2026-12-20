using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotHelperApp
{
    public class RobotHelper
    {
        // Поля
        private string name;
        private string helperType;
        private int batteryLevel;
        private string status;

        // Свойства
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string HelperType
        {
            get { return helperType; }
            set { helperType = value; }
        }

        public int BatteryLevel
        {
            get { return batteryLevel; }
            set
            {
                if (value > 100)
                    batteryLevel = 100;
                else if (value < 0)
                    batteryLevel = 0;
                else
                    batteryLevel = value;
            }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        // Конструктор по умолчанию
        public RobotHelper()
        {
            name = "Робби";
            helperType = "помощник по хозяйству";
            batteryLevel = 50;
            status = "Готов";
        }

        // Конструктор с параметрами
        public RobotHelper(string name, string type, int battery, string status)
        {
            this.name = name;
            this.helperType = type;
            this.BatteryLevel = battery;
            this.status = status;
        }

        // 1. Текущее состояние
        public string CurrentState()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("===== СОСТОЯНИЕ РОБОТА =====");
            sb.AppendLine($"Имя: {name}");
            sb.AppendLine($"Тип помощника: {helperType}");
            sb.AppendLine($"Уровень заряда: {batteryLevel}%");
            sb.AppendLine($"Статус готовности: {status}");
            sb.AppendLine("============================");
            return sb.ToString();
        }

        // 2. Зарядка
        public string Charge(int percent)
        {
            if (percent <= 0)
            {
                return "Ошибка: процент зарядки должен быть больше 0.";
            }

            int oldLevel = batteryLevel;
            int added = 0;

            // Используем while, чтобы не превысить 100%
            while (added < percent && batteryLevel < 100)
            {
                batteryLevel++;
                added++;
            }

            if (batteryLevel == 100 && added < percent)
            {
                return $"Зарядка завершена. Добавлено {added}% (достигнут максимум 100%).\nБыло: {oldLevel}% → Стало: {batteryLevel}%";
            }

            return $"Зарядка выполнена. Добавлено {added}%.\nБыло: {oldLevel}% → Стало: {batteryLevel}%";
        }

        // 3. Работа
        public string Work()
        {
            if (status == "Неисправен")
            {
                return "Робот неисправен! Сначала нужно выполнить ремонт.";
            }

            if (batteryLevel <= 0)
            {
                status = "Неисправен";
                return "Батарея полностью разряжена. Робот не может работать. Статус изменён на «Неисправен».";
            }

            int energyCost = 0;

            // Разный расход энергии в зависимости от типа
            switch (helperType.ToLower())
            {
                case "уборщик":
                    energyCost = 25;
                    break;
                case "охранник":
                    energyCost = 15;
                    break;
                case "помощник по хозяйству":
                    energyCost = 20;
                    break;
                default:
                    energyCost = 20;
                    break;
            }

            // Имитация работы
            string process = "Робот приступил к работе...\n";
            for (int i = 1; i <= 3; i++)
            {
                process += $"Этап {i} выполнен...\n";
            }

            batteryLevel -= energyCost;

            if (batteryLevel < 0)
                batteryLevel = 0;

            if (batteryLevel < 15)
            {
                status = "Неисправен";
                process += $"Работа завершена. Расход энергии: {energyCost}%.\nЗаряд критически низкий ({batteryLevel}%). Статус: Неисправен.";
            }
            else
            {
                process += $"Работа успешно завершена. Расход энергии: {energyCost}%.\nТекущий заряд: {batteryLevel}%.";
            }

            return process;
        }

        // 4. Ремонт
        public string Repair()
        {
            if (status == "Готов")
            {
                return "Робот уже в исправном состоянии. Ремонт не требуется.";
            }

            // Небольшой расход заряда при ремонте
            int repairCost = 5;
            batteryLevel -= repairCost;
            if (batteryLevel < 0)
                batteryLevel = 0;

            status = "Готов";

            return $"Ремонт выполнен успешно.\nЗаряд батареи уменьшен на {repairCost}%.\nТекущий заряд: {batteryLevel}%.\nСтатус: Готов.";
        }

        // 5. Перезагрузка
        public string Reboot()
        {
            name = "Робби";
            helperType = "помощник по хозяйству";
            batteryLevel = 50;
            status = "Готов";

            return "Перезагрузка выполнена.\nВсе характеристики сброшены к исходным значениям.";
        }

        // 6. Диагностика
        public string Diagnostics()
        {
            StringBuilder result = new StringBuilder();
            result.AppendLine("===== ДИАГНОСТИКА РОБОТА =====");

            // Проверка заряда с помощью do-while (просто для демонстрации)
            int check = 0;
            do
            {
                check++;
            } while (check < 1);

            if (batteryLevel >= 70)
            {
                result.AppendLine("• Батарея: отличное состояние.");
            }
            else if (batteryLevel >= 30)
            {
                result.AppendLine("• Батарея: нормальный уровень. Рекомендуется подзарядка в ближайшее время.");
            }
            else if (batteryLevel > 0)
            {
                result.AppendLine("• Батарея: низкий уровень! Срочно требуется зарядка.");
            }
            else
            {
                result.AppendLine("• Батарея: полностью разряжена. Работа невозможна.");
            }

            if (status == "Готов")
            {
                result.AppendLine("• Статус: робот полностью готов к работе.");
            }
            else
            {
                result.AppendLine("• Статус: обнаружена неисправность. Требуется ремонт.");
            }

            // Рекомендации в зависимости от типа
            result.AppendLine("\nРекомендации по обслуживанию:");
            if (helperType.ToLower() == "уборщик")
            {
                result.AppendLine("- Проверьте чистоту датчиков и щёток.");
                result.AppendLine("- Рекомендуется полная зарядка после 3–4 циклов уборки.");
            }
            else if (helperType.ToLower() == "охранник")
            {
                result.AppendLine("- Проверьте работу камер и датчиков движения.");
                result.AppendLine("- Рекомендуется проверка связи с базой.");
            }
            else
            {
                result.AppendLine("- Проверьте работоспособность основных модулей.");
                result.AppendLine("- Рекомендуется профилактический осмотр раз в неделю.");
            }

            if (batteryLevel < 20 || status == "Неисправен")
            {
                result.AppendLine("\nВНИМАНИЕ: рекомендуется срочный ремонт и зарядка!");
            }
            else
            {
                result.AppendLine("\nОбщее состояние: удовлетворительное.");
            }

            result.AppendLine("==============================");
            return result.ToString();
        }
    }
}
