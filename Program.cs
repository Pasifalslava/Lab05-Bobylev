// --- Шаг 1: Несколько значений в одном case (пятница тоже выходной) ---
Console.WriteLine("=== Шаг 1 ===");
int dayNumber = 5;

switch (dayNumber)
{
    case 5 or 6 or 7:
        Console.WriteLine("Выходной");
        break;
    default:
        Console.WriteLine("Будний");
        break;
}

// --- Шаг 2: Диапазоны через and (новые границы баллов) ---
Console.WriteLine("\n=== Шаг 2 ===");
int score = 78;

switch (score)
{
    case >= 0 and < 40:
        Console.WriteLine("Неудовлетворительно");
        break;
    case >= 40 and < 60:
        Console.WriteLine("Удовлетворительно");
        break;
    case >= 60 and < 80:
        Console.WriteLine("Хорошо");
        break;
    case >= 80 and <= 100:
        Console.WriteLine("Отлично");
        break;
    default:
        Console.WriteLine("Некорректный балл");
        break;
}

// --- Шаг 3: switch expression (категория температуры) ---
Console.WriteLine("\n=== Шаг 3 ===");
int temperature = 22;

string tempResult = temperature switch
{
    >= 35 => "Очень жарко",
    >= 25 => "Жарко",
    >= 15 => "Комфортно",
    >= 0 => "Прохладно",
    _ => "Мороз"
};

Console.WriteLine($"Температура {temperature}°C -> {tempResult}");

// --- Шаг 4.1: not (отдельный доступ для teacher, остальным кроме admin — ограниченный) ---
Console.WriteLine("\n=== Шаг 4.1 (not) ===");
string role = "teacher";

string accessResult = role switch
{
    "admin" => "Полный доступ",
    "teacher" => "Доступ преподавателя",
    not "admin" => "Ограниченный доступ"
};

Console.WriteLine($"Роль '{role}': {accessResult}");

// --- Шаг 4.2: when (вход при age >= 18 и наличии билета) ---
Console.WriteLine("\n=== Шаг 4.2 (when) ===");
int age = 20;
bool hasTicket = false;

switch (age)
{
    case >= 18 when hasTicket:
        Console.WriteLine("Вход разрешён");
        break;
    case >= 18:
        Console.WriteLine("Нет билета");
        break;
    default:
        Console.WriteLine("Возраст не подходит");
        break;
}

// --- Шаг 5: goto case ---
Console.WriteLine("\n=== Шаг 5 (goto case) ===");
int level = 2;

switch (level)
{
    case 1:
        Console.WriteLine("Начальный уровень");
        break;
    case 2:
        Console.WriteLine("Средний уровень");
        goto case 1;
    case 3:
        Console.WriteLine("Продвинутый уровень");
        break;
}

// --- Самостоятельная задача А: Время года (switch expression) ---
Console.WriteLine("\n=== Самостоятельная задача А ===");
Console.Write("Введите номер месяца (1-12): ");
int month = int.Parse(Console.ReadLine()!);

string season = month switch
{
    12 or 1 or 2 => "Зима",
    3 or 4 or 5 => "Весна",
    6 or 7 or 8 => "Лето",
    9 or 10 or 11 => "Осень",
    _ => "Неверный месяц"
};
Console.WriteLine(season);

// --- Самостоятельная задача Б: Категория возраста (диапазоны) ---
Console.WriteLine("\n=== Самостоятельная задача Б ===");
Console.Write("Введите возраст: ");
int personAge = int.Parse(Console.ReadLine()!);

string ageCategory = personAge switch
{
    < 0 => "Ошибка",
    >= 0 and <= 6 => "Ребёнок",
    >= 7 and <= 17 => "Подросток",
    >= 18 and <= 64 => "Взрослый",
    >= 65 => "Пенсионер"
};
Console.WriteLine(ageCategory);
