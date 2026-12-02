// Задание 1.1
// for (int i = 10; i >= 1; i--) {
//     Console.WriteLine(i);
// }

// Задание 1.2
// for (int i = 2; i <= 50; i += 2) {
//     Console.WriteLine(i);
// }

// Задание 2
// int sum = 0;
// int count = 0;
// for (int i = 1; i <= 100; i++) {
//     if (i % 3 == 0) {
//         sum += i;
//     }
//     if (i % 7 == 0) {
//         count++;
//     }
// }
// Console.WriteLine($"Сумма чисел, кратных 3: {sum}");
// Console.WriteLine($"Количество чисел, кратных 7: {count}");

// Задание 3
// int number = Convert.ToInt32(Console.ReadLine());
// int positive = 0;
// int negative = 0;
// while (number != 0) {
//     if (number > 0) {
//         positive++;
//     }
//     if (number < 0) {
//         negative++;
//     }
//     number = Convert.ToInt32(Console.ReadLine());
// }
// Console.WriteLine($"Положительных чисел: {positive}");
// Console.WriteLine($"Отрицательных чисел: {negative}");

// Задание 4
// bool access = false;
// for (int i = 1; i <= 3; i++) {
//     Console.Write("Введите пароль: ");
//     string password = Console.ReadLine();
//     if (password == "qwerty") {
//         access = true;
//         break;
//     }
// }
// if (access) {
//     Console.WriteLine("Доступ разрешён");
// } else {
//     Console.WriteLine("Доступ заблокирован");
// }

// Задание 5
// Console.Write("Введите число от 1 до 9: ");
// int n = int.Parse(Console.ReadLine());
// for (int i = 1; i <= 10; i++) {
//     Console.WriteLine($"{n} x {i} = {n * i}");
// }

// Задание 6
// for (int i = 1; i <= 30; i++) {
//     if (i % 10 == 0 && i > 20) {
//         break;
//     }
//     if (i % 3 == 0) {
//         continue;
//     }
//     Console.WriteLine(i);
// }

// Итоговая задача
int secret = 42;
bool win = false;
for (int i = 1; i <= 5; i++) {
    Console.Write($"Попытка {i}. Введите число: ");
    int guess = int.Parse(Console.ReadLine());
    if (guess == secret) {
        Console.WriteLine($"Победа! Попыток: {i}");
        win = true;
        break;
    } else if (guess > secret) {
        Console.WriteLine("Меньше");
    } else {
        Console.WriteLine("Больше");
    }
}
if (!win) {
    Console.WriteLine($"Вы проиграли, число было {secret}");
}

// Дополнительное задание
// Console.Write("Введите целое положительное число: ");
// int n = int.Parse(Console.ReadLine());
// int sum = 0;
// int count = 0;
// while (n > 0) {
//     sum += n % 10;
//     count++;
//     n /= 10;
// }
// Console.WriteLine($"Сумма цифр: {sum}");
// Console.WriteLine($"Количество цифр: {count}");
