using System;
using System.Collections.Generic;
class Calculator{
    private double? memory = null;
    private double current = 0;
    private bool isNewCalculation = true;
    public void Run(){
        Console.WriteLine("Калькулятор запущен. Введите выражение (например: 2 + 3) или 'exit' для выхода. Знаки действия +, -, *, /, %, 1/x, x^2, sqrt, m+, m-, mr (например: 4 1/x)");

        while (true){
            try{
                Console.Write("> ");
                string input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input))
                    continue;
                if (input.ToLower() == "exit")
                    break;
                ProcessInput(input);
            }
            catch (Exception ex){
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
    private void ProcessInput(string input){
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return;
        if (double.TryParse(parts[0], out double number)){
            current = number;
            isNewCalculation = false;
            if (parts.Length > 1){
                // Обрабатываем операцию после числа
                ProcessOperation(parts[1], parts.Length > 2 ? parts[2] : null);
            }
            else{
                Console.WriteLine($"= {current}");
            }
        }
        else{
            // Обрабатываем операцию с текущим значением
            ProcessOperation(parts[0], parts.Length > 1 ? parts[1] : null);
        }
    }

    private void ProcessOperation(string operation, string nextNumberStr = null){
        switch (operation.ToLower()){
            case "+":
                if (TryGetNextNumber(nextNumberStr, out double addNum))
                    current += addNum;
                break;

            case "-":
                if (TryGetNextNumber(nextNumberStr, out double subNum))
                    current -= subNum;
                break;

            case "*":
                if (TryGetNextNumber(nextNumberStr, out double mulNum))
                    current *= mulNum;
                break;

            case "/":
                if (TryGetNextNumber(nextNumberStr, out double divNum)){
                    if (divNum == 0){
                        Console.WriteLine("Ошибка: деление на ноль");
                        return;
                    }
                    current /= divNum;
                }
                break;

            case "%":
                if (TryGetNextNumber(nextNumberStr, out double modNum)){
                    if (modNum == 0){
                        Console.WriteLine("Ошибка: деление на ноль");
                        return;
                    }
                    current %= modNum;
                }
                break;

            case "1/x":
                if (current == 0){
                    Console.WriteLine("Ошибка: деление на ноль");
                    return;
                }
                current = 1 / current;
                break;

            case "x^2":
                current *= current;
                break;

            case "sqrt":
                if (current < 0){
                    Console.WriteLine("Ошибка: корень из отрицательного числа");
                    return;
                }
                current = Math.Sqrt(current);
                break;

            case "m+":
                memory = (memory ?? 0) + current;
                Console.WriteLine($"Значение {current} добавлено в память. Текущая память: {memory}");
                return;

            case "m-":
                memory = (memory ?? 0) - current;
                Console.WriteLine($"Значение {current} вычтено из памяти. Текущая память: {memory}");
                return;

            case "mr":
                if (memory.HasValue){
                    current = memory.Value;
                    Console.WriteLine($"Значение из памяти: {current}");
                }
                else{
                    Console.WriteLine("Память пуста");
                }
                return;

            default:
                Console.WriteLine("Неизвестная операция");
                return;
        }

        Console.WriteLine($"= {current}");
        isNewCalculation = false;
    }
    private bool TryGetNextNumber(string nextNumberStr, out double number){
        if (string.IsNullOrEmpty(nextNumberStr)){
            Console.WriteLine("Ошибка: ожидается число после операции");
            number = 0;
            return false;
        }
        if (!double.TryParse(nextNumberStr, out number)){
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