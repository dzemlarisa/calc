using System;
using System.Collections.Generic;
class Calculator{
    private double? memory = null;
    private double cur = 0;
    private bool newCalculation = true;
    public void Run(){
        Console.WriteLine("Калькулятор запущен. Введите выражение (например: 2 + 3) или 'exit' для выхода. Знаки действия +, -, *, /, %, 1/x, x^2, sqrt, m+, m-, mr (например: 4 1/x)");

        while (true){
            Console.Write("> ");
            string input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
                continue;
            if (input.ToLower() == "exit")
                break;
            ProcessInput(input);  
        }
    }
    private void ProcessInput(string input){
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return;
        if (double.TryParse(parts[0], out double number)){
            cur = number;
            newCalculation = false;
            if (parts.Length > 1){
                Operation(parts[1], parts.Length > 2 ? parts[2] : null);
            }
            else{
                Console.WriteLine($"= {cur}");
            }
        }
        else{
            Operation(parts[0], parts.Length > 1 ? parts[1] : null);
        }
    }
    private void Operation(string operation, string nextNum = null){
        switch (operation.ToLower()){
            case "+":
                if (GetNum(nextNum, out double add))
                    cur += add;
                break;

            case "-":
                if (GetNum(nextNum, out double sub))
                    cur -= sub;
                break;

            case "*":
                if (GetNum(nextNum, out double mul))
                    cur *= mul;
                break;

            case "/":
                if (GetNum(nextNum, out double div)){
                    if (div == 0){
                        Console.WriteLine("Ошибка: деление на ноль");
                        return;
                    }
                    cur /= div;
                }
                break;

            case "%":
                if (GetNum(nextNum, out double mod)){
                    if (mod == 0){
                        Console.WriteLine("Ошибка: деление на ноль");
                        return;
                    }
                    cur %= mod;
                }
                break;

            case "1/x":
                if (cur == 0){
                    Console.WriteLine("Ошибка: деление на ноль");
                    return;
                }
                cur = 1 / cur;
                break;

            case "x^2":
                cur *= cur;
                break;

            case "sqrt":
                if (cur < 0){
                    Console.WriteLine("Ошибка: корень из отрицательного числа");
                    return;
                }
                cur = Math.Sqrt(cur);
                break;

            case "m+":
                memory = (memory ?? 0) + cur;
                Console.WriteLine($"Значение {cur} добавлено в память. Текущая память: {memory}");
                return;

            case "m-":
                memory = (memory ?? 0) - cur;
                Console.WriteLine($"Значение {cur} вычтено из памяти. Текущая память: {memory}");
                return;

            case "mr":
                if (memory.HasValue){
                    cur = memory.Value;
                    Console.WriteLine($"Значение из памяти: {cur}");
                }
                else{
                    Console.WriteLine("Память пуста");
                }
                return;

            default:
                Console.WriteLine("Неизвестная операция");
                return;
        }

        Console.WriteLine($"= {cur}");
        newCalculation = false;
    }
    private bool GetNum(string nextNum, out double number){
        if (string.IsNullOrEmpty(nextNum)){
            Console.WriteLine("Ошибка: ожидается число после операции");
            number = 0;
            return false;
        }
        if (!double.TryParse(nextNum, out number)){
            Console.WriteLine("Ошибка: некорректное число");
            return false;
        }
        return true;
    }
}
class Program{
    static void Main(){
        Calculator calculator = new Calculator();
        calculator.Run();
    }
}