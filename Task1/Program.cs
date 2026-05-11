using System;
using System.Text;

namespace SupportChainExample
{
    class SupportContext
    {
        public string Area { get; set; } = "";
        public string SubArea { get; set; } = "";
        public string Severity { get; set; } = "";
        public string Details { get; set; } = "";
    }

    abstract class SupportHandler
    {
        protected SupportHandler _next;

        public SupportHandler SetNext(SupportHandler next)
        {
            _next = next;
            return next;
        }

        public abstract bool Handle(SupportContext context);
    }

    class Level1Handler : SupportHandler
    {
        public override bool Handle(SupportContext context)
        {
            Console.WriteLine("Рівень 1: Вітаємо у службі підтримки. Оберіть тип проблеми:");
            Console.WriteLine("1 - Питання про оплату");
            Console.WriteLine("2 - Технічна проблема");
            Console.WriteLine("3 - Проблема з пристроєм");
            Console.WriteLine("4 - Інше");
            Console.Write("Ваш вибір: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("L1: Ми бачимо, що це питання про оплату. Надсилаємо інструкцію по оплаті на вашу пошту. Проблема вирішена.");
                    return true;
                case "2":
                    context.Area = "Technical";
                    return _next != null && _next.Handle(context);
                case "3":
                    context.Area = "Device";
                    return _next != null && _next.Handle(context);
                case "4":
                    context.Area = "Other";
                    return _next != null && _next.Handle(context);
                default:
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                    return false;
            }
        }
    }

    class Level2Handler : SupportHandler
    {
        public override bool Handle(SupportContext context)
        {
            Console.WriteLine("Рівень 2: Дякуємо. Дайте більше інформації.");
            if (context.Area == "Technical")
            {
                Console.WriteLine("1 - Проблема з інтернетом");
                Console.WriteLine("2 - Проблема з додатком");
                Console.Write("Ваш вибір: ");
                var c = Console.ReadLine();
                if (c == "1")
                {
                    Console.WriteLine("L2: Перевірте налаштування мережі та перезавантажте роутер. Якщо не допоможе — ми піднімемо заявку.");
                    return true;
                }
                else if (c == "2")
                {
                    context.SubArea = "App";
                    return _next != null && _next.Handle(context);
                }
                else
                {
                    Console.WriteLine("Невірний вибір на L2.");
                    return false;
                }
            }
            else if (context.Area == "Device")
            {
                Console.WriteLine("1 - Проблема з SIM");
                Console.WriteLine("2 - Проблема з акумулятором");
                Console.Write("Ваш вибір: ");
                var c = Console.ReadLine();
                if (c == "1")
                {
                    Console.WriteLine("L2: Спробуйте витягнути та вставити SIM, перевірте режим польоту. Якщо не допоможе — ескалація.");
                    return true;
                }
                else if (c == "2")
                {
                    context.SubArea = "Battery";
                    return _next != null && _next.Handle(context);
                }
                else
                {
                    Console.WriteLine("Невірний вибір на L2.");
                    return false;
                }
            }
            else 
            {
                Console.WriteLine("L2: Ми не змогли визначити підкатегорію. Передаємо далі.");
                return _next != null && _next.Handle(context);
            }
        }
    }

    class Level3Handler : SupportHandler
    {
        public override bool Handle(SupportContext context)
        {
            Console.WriteLine("Рівень 3: Потрібна додаткова інформація.");
            if (context.SubArea == "App")
            {
                Console.WriteLine("1 - Помилка при запуску");
                Console.WriteLine("2 - Функція не працює");
                Console.Write("Ваш вибір: ");
                var c = Console.ReadLine();
                if (c == "1")
                {
                    Console.WriteLine("L3: Очистіть кеш додатку або перевстановіть додаток. Якщо помилка лишається — ескалація.");
                    return true;
                }
                else if (c == "2")
                {
                    context.Severity = "High";
                    return _next != null && _next.Handle(context);
                }
                else
                {
                    Console.WriteLine("Невірний вибір на L3.");
                    return false;
                }
            }
            else if (context.SubArea == "Battery")
            {
                Console.WriteLine("1 - Швидко розряджається");
                Console.WriteLine("2 - Не заряджається");
                Console.Write("Ваш вибір: ");
                var c = Console.ReadLine();
                if (c == "1")
                {
                    Console.WriteLine("L3: Перевірте фоні додатки, зменшіть яскравість. Якщо не допоможе — ескалація.");
                    return true;
                }
                else if (c == "2")
                {
                    context.Severity = "Critical";
                    return _next != null && _next.Handle(context);
                }
                else
                {
                    Console.WriteLine("Невірний вибір на L3.");
                    return false;
                }
            }
            else
            {
                Console.WriteLine("L3: Немає додаткових даних. Передаємо далі.");
                return _next != null && _next.Handle(context);
            }
        }
    }

    class Level4Handler : SupportHandler
    {
        public override bool Handle(SupportContext context)
        {
            Console.WriteLine("Рівень 4: Ескалація до інженерної служби / оператора.");
            Console.WriteLine("L4: Ми створили заявку для детального розгляду. Наш оператор зв'яжеться з вами протягом 24 годин.");
            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var l1 = new Level1Handler();
            var l2 = new Level2Handler();
            var l3 = new Level3Handler();
            var l4 = new Level4Handler();

            l1.SetNext(l2).SetNext(l3).SetNext(l4);

            Console.WriteLine("=== Система підтримки користувачів (Chain of Responsibility) ===");
            bool exit = false;

            while (!exit)
            {
                var context = new SupportContext();
                Console.WriteLine();
                Console.WriteLine("Натисніть Q щоб вийти або Enter щоб продовжити...");
                var pre = Console.ReadLine();
                if (!string.IsNullOrEmpty(pre) && (pre.Equals("Q", StringComparison.OrdinalIgnoreCase)))
                {
                    exit = true;
                    break;
                }

                bool handled = l1.Handle(context);

                if (!handled)
                {
                    Console.WriteLine("На жодному рівні не знайдено рішення. Меню повторюється.");
                }
                else
                {
                    Console.WriteLine("Дякуємо! Якщо потрібна додаткова допомога — зверніться знову.");
                }

                Console.WriteLine("------------------------------------------------------------");
            }

            Console.WriteLine("Вихід із системи підтримки. Гарного дня!");
        }
    }
}
