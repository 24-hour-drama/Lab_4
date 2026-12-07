using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Lab4
{
    /// <summary>
    /// Лексер, парсер (обратная польская запись) и вычислитель булевых формул
    /// </summary>
    public class FormulaEvaluator
    {
        /// <summary>
        /// Типы лексем, распознаваемых лексером
        /// </summary>
        private enum TokenType { Variable, Operator, LeftParen, RightParen }

        /// <summary>
        /// Одна лексема: её тип и строковое значение
        /// </summary>
        private class Token
        {
            public TokenType Type; // Тип лексемы
            public string Value; // Текст лексемы (имя переменной, символ оператора, скобка)

            /// <summary
            /// >Создаёт лексему с заданным типом и значением
            /// </summary>
            public Token(TokenType type, string value)
            {
                Type = type; Value = value;
            }
        }

        /// <summary>
        /// Вычисляет формулу на всех наборах значений переменных и возвращает булеву функцию
        /// </summary>
        public static BooleanFunction EvaluateFormula(string formula, string[] variableNames = null)
        {
            var tokens = Tokenize(formula); // Лексический анализ: превращаем строку в список лексем

            var rpn = ShuntingYard(tokens); // Сортировочная станция: получаем обратную польскую запись

            var variables = ExtractVariables(tokens); // Извлекаем множество переменных в порядке первого появления

            // Согласуем имена переменных с ожидаемыми (если они заданы снаружи)
            if (variableNames != null)
            {
                if (variableNames.Length != variables.Count || !variableNames.SequenceEqual(variables))
                    throw new ArgumentException("Указанные имена переменных не совпадают с переменными формулы.");
            }
            else
            {
                variableNames = variables.ToArray();
            }

            int n = variableNames.Length;
            int size = 1 << n; // 2^n наборов
            bool[] values = new bool[size]; // столбец значений функции

            // Прогон по всем наборам и вычисление формулы через ОПЗ
            for (int t = 0; t < size; t++)
            {
                var dict = new Dictionary<string, bool>();
                for (int i = 0; i < n; i++)
                {
                    // Раскладываем t на биты, x1 — старший
                    bool bit = (t & (1 << (n - 1 - i))) != 0;
                    dict[variableNames[i]] = bit;
                }

                values[t] = EvaluateRPN(rpn, dict);
            }

            return new BooleanFunction(n, variableNames, values);
        }

        /// <summary>
        /// Разбивает входную строку на последовательность лексем
        /// </summary>
        private static List<Token> Tokenize(string input)
        {
            var tokens = new List<Token>();
            int i = 0;

            while (i < input.Length)
            {
                char c = input[i];

                // Пропускаем пробельные символы
                if (char.IsWhiteSpace(c)) { i++; continue; }

                // Скобки
                if (c == '(') { tokens.Add(new Token(TokenType.LeftParen, "(")); i++; continue; }
                if (c == ')') { tokens.Add(new Token(TokenType.RightParen, ")")); i++; continue; }

                // Однобуквенные операторы
                if (c == '!') { tokens.Add(new Token(TokenType.Operator, "!")); i++; continue; }
                if (c == '&') { tokens.Add(new Token(TokenType.Operator, "&")); i++; continue; }
                if (c == '|') { tokens.Add(new Token(TokenType.Operator, "|")); i++; continue; }
                if (c == '^') { tokens.Add(new Token(TokenType.Operator, "^")); i++; continue; }
                if (c == '=') { tokens.Add(new Token(TokenType.Operator, "=")); i++; continue; }

                // Двухбуквенный оператор импликации ->
                if (c == '-' && i + 1 < input.Length && input[i + 1] == '>')
                {
                    tokens.Add(new Token(TokenType.Operator, "->")); i += 2; continue;
                }

                // Идентификаторы: имена переменных или словесные алиасы операторов
                if (char.IsLetter(c) || c == '_')
                {
                    int start = i;
                    while (i < input.Length && (char.IsLetterOrDigit(input[i]) || input[i] == '_')) i++;
                    string word = input.Substring(start, i - start);
                    string lower = word.ToLowerInvariant();

                    // Словесные алиасы операторов и констант
                    if (lower == "not") tokens.Add(new Token(TokenType.Operator, "!"));
                    else if (lower == "and") tokens.Add(new Token(TokenType.Operator, "&"));
                    else if (lower == "or") tokens.Add(new Token(TokenType.Operator, "|"));
                    else if (lower == "true") tokens.Add(new Token(TokenType.Variable, "true"));
                    else if (lower == "false") tokens.Add(new Token(TokenType.Variable, "false"));
                    else tokens.Add(new Token(TokenType.Variable, word));

                    continue;
                }

                throw new FormatException($"Неожиданный символ '{c}' в позиции {i}.");
            }

            return tokens;
        }

        /// <summary>
        /// Извлекает имена переменных в порядке их первого появления
        /// </summary>
        private static List<string> ExtractVariables(List<Token> tokens)
        {
            var vars = new List<string>();
            foreach (var token in tokens)
            {
                if (token.Type == TokenType.Variable)
                {
                    // true/false — не переменные, пропускаем
                    if (token.Value == "true" || token.Value == "false") continue;
                    if (!vars.Contains(token.Value)) vars.Add(token.Value);
                }
            }
            return vars;
        }

        /// <summary>
        /// Возвращает приоритет оператора. Чем больше число — тем выше приоритет
        /// </summary>
        private static int GetPrecedence(string op) => op switch
        {
            "!" => 5,   // отрицание — самый высокий приоритет
            "&" => 4,   // конъюнкция
            "^" => 3,   // XOR
            "|" => 2,   // дизъюнкция
            "->" => 1,  // импликация
            "=" => 0,   // эквивалентность — самый низкий приоритет
            _ => -1
        };

        /// <summary>
        /// Проверяет, является ли оператор правоассоциативным
        /// </summary>
        private static bool IsRightAssociative(string op) => op == "!" || op == "->" || op == "=";

        /// <summary>
        /// Преобразует список лексем в обратную польскую запись (алгоритм сортировочной станции)
        /// </summary>
        private static List<string> ShuntingYard(List<Token> tokens)
        {
            var output = new List<string>(); // выходная очередь (ОПЗ)
            var stack = new Stack<string>(); // стек операторов

            foreach (var token in tokens)
            {
                switch (token.Type)
                {
                    case TokenType.Variable:
                        // Переменные и константы сразу попадают в выход
                        output.Add(token.Value);
                        break;

                    case TokenType.Operator:
                        // Перед помещением оператора в стек «выталкиваем» операторы с большим
                        // или равным приоритетом (для левоассоциативных — с равным тоже)
                        string op = token.Value;
                        while (stack.Count > 0 && stack.Peek() != "(")
                        {
                            string top = stack.Peek();
                            if (GetPrecedence(top) > GetPrecedence(op) ||
                                (GetPrecedence(top) == GetPrecedence(op) && !IsRightAssociative(op)))
                            {
                                output.Add(stack.Pop());
                            }
                            else break;
                        }
                        stack.Push(op);
                        break;

                    case TokenType.LeftParen:
                        // Открывающая скобка — маркер в стеке
                        stack.Push("(");
                        break;

                    case TokenType.RightParen:
                        // Закрывающая скобка: выталкиваем всё до парной "("
                        while (stack.Count > 0 && stack.Peek() != "(")
                            output.Add(stack.Pop());
                        if (stack.Count == 0) throw new FormatException("Несогласованные скобки.");
                        stack.Pop(); // снимаем "("
                        break;
                }
            }

            // В конце выталкиваем оставшиеся операторы
            while (stack.Count > 0)
            {
                string top = stack.Pop();
                if (top == "(") throw new FormatException("Несогласованные скобки.");
                output.Add(top);
            }

            return output;
        }

        /// <summary>
        /// Вычисляет выражение в обратной польской записи при заданных значениях переменных.
        /// </summary>
        private static bool EvaluateRPN(List<string> rpn, Dictionary<string, bool> variables)
        {
            var stack = new Stack<bool>();

            foreach (var token in rpn)
            {
                // Унарный оператор отрицания
                if (token == "!")
                {
                    bool a = stack.Pop();
                    stack.Push(!a);
                }
                // Бинарные операторы: сначала снимаем правый операнд, затем левый
                else if (token == "&")
                {
                    bool b = stack.Pop();
                    bool a = stack.Pop();
                    stack.Push(a && b);
                }
                else if (token == "|")
                {
                    bool b = stack.Pop();
                    bool a = stack.Pop();
                    stack.Push(a || b);
                }
                else if (token == "^")
                {
                    // XOR: A ⊕ B ≡ A ≠ B
                    bool b = stack.Pop();
                    bool a = stack.Pop();
                    stack.Push(a ^ b);
                }
                else if (token == "->")
                {
                    // A → B ≡ ¬A ∨ B
                    bool b = stack.Pop();
                    bool a = stack.Pop();
                    stack.Push(!a || b);
                }
                else if (token == "=")
                {
                    // A = B ≡ (A ∧ B) ∨ (¬A ∧ ¬B), что совпадает с a == b
                    bool b = stack.Pop();
                    bool a = stack.Pop();
                    stack.Push(a == b);
                }
                // Константы
                else if (token == "true") stack.Push(true);
                else if (token == "false") stack.Push(false);
                // Иначе — имя переменной
                else
                {
                    if (!variables.TryGetValue(token, out bool val))
                        throw new ArgumentException($"Переменная '{token}' не найдена.");
                    stack.Push(val);
                }
            }

            // После корректного выражения в стеке должен остаться ровно один результат
            if (stack.Count != 1) throw new FormatException("Некорректное выражение.");
            return stack.Pop();
        }
        
    }
}