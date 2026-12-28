// ЗАДАНИЕ 1.Проверка числа
        // ==================================================
        Console.WriteLine("=== Задание 1: Проверка числа ===");
int number = 10;

if (number > 0)
{
    Console.WriteLine("Число положительное");
}
else if (number < 0)
{
    Console.WriteLine("Число отрицательное");
}
else
{
    Console.WriteLine("Число равно 0");
}

Console.WriteLine(); // пустая строка для красоты


// ==================================================
// ЗАДАНИЕ 2. Проверка возраста
// ==================================================
Console.WriteLine("=== Задание 2: Проверка возраста ===");
Console.Write("Введите ваш возраст: ");
int h = int.Parse(Console.ReadLine());

if (h >= 18)
{
    Console.WriteLine("Вы совершеннолетний");
}
else
{
    Console.WriteLine("Вы несовершеннолетний");
}

Console.WriteLine();


// ==================================================
// ЗАДАНИЕ 3. Проверка чётности числа
// ==================================================
Console.WriteLine("=== Задание 3: Проверка чётности ===");
int num = 7;

if (num % 2 == 0)
{
    Console.WriteLine("Число чётное");
}
else
{
    Console.WriteLine("Число нечётное");
}

Console.WriteLine();


// ==================================================
// ЗАДАНИЕ 4. Логические операторы
// ==================================================
Console.WriteLine("=== Задание 4: Логические операторы ===");
int a = 5;
int b = -2;

// Оба числа положительные
if (a > 0 && b > 0)
{
    Console.WriteLine("Оба числа положительные");
}
// Хотя бы одно положительное
else if (a > 0 || b > 0)
{
    Console.WriteLine("Хотя бы 1 число положительное");
}

// Число a не положительное (т.е. <= 0)
if (a <= 0)
{
    Console.WriteLine("a не положительное");
}
else
{
    Console.WriteLine("a положительное");
}

Console.WriteLine();


// ==================================================
// ЗАДАНИЕ 5. Калькулятор оценок
// ==================================================
Console.WriteLine("=== Задание 5: Калькулятор оценок ===");
Console.Write("Введите оценку ученика (2-5): ");
int grade = int.Parse(Console.ReadLine());

if (grade < 3)
{
    Console.WriteLine("Неудовлетворительно");
}
else if (grade == 3)
{
    Console.WriteLine("Удовлетворительно");
}
else if (grade == 4)
{
    Console.WriteLine("Хорошо");
}
else if (grade == 5)
{
    Console.WriteLine("Отлично");
}
else
{
    Console.WriteLine("Некорректная оценка");
}

// Задержка окна
Console.WriteLine();
Console.WriteLine("Нажмите любую клавишу для выхода...");
Console.ReadKey();

    

