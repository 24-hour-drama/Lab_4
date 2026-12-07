using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Library.Lab4
{
    /// <summary>
    /// Булева функция, заданная таблицей истинности
    /// </summary>
    public class BooleanFunction
    {
        public int VariableCount { get; } // Количество переменных булевой функции n
        public string[] VariableNames { get; } // Имена переменных в порядке от старшего бита к младшему (x1, x2, ..., xn)
        public bool[] Values { get; } // Значения функции на всех наборах. Индекс массива соответствует номеру набора t

        /// <summary>
        /// Создаёт булеву функцию по готовой таблице истинности
        /// </summary>
        public BooleanFunction(int variableCount, string[] variableNames, bool[] values)
        {
            // Проверяем согласованность размеров: количество имён и длина таблицы
            if (variableNames.Length != variableCount)
                throw new ArgumentException("Число имён переменных должно совпадать с количеством переменных.");
            if (values.Length != (1 << variableCount))
                throw new ArgumentException("Длина массива значений должна быть 2^n.");

            VariableCount = variableCount;
            VariableNames = variableNames;
            Values = values;
        }

        /// <summary>
        /// Создаёт функцию по номеру num и количеству переменных n
        /// </summary>
        public static BooleanFunction FromNumber(int n, BigInteger num, string[] variableNames = null)
        {
            // Ограничиваем n, чтобы избежать переполнения 1 << n и слишком больших таблиц
            if (n < 0 || n > 10)
                throw new ArgumentOutOfRangeException(nameof(n), "n должно быть от 0 до 10.");

            // Если имена не заданы — генерируем x0, x1, ...
            variableNames ??= Enumerable.Range(0, n).Select(i => $"x{i}").ToArray();
            if (variableNames.Length != n)
                throw new ArgumentException("Число имён переменных должно быть n.");

            int size = 1 << n; // // 2^n — количество наборов
            bool[] values = new bool[size]; // // Таблица истинности

            for (int t = 0; t < size; t++)
            {
                // t-й бит числа num задаёт значение функции на наборе с номером t
                values[t] = !(num & (BigInteger.One << t)).IsZero;
            }
            return new BooleanFunction(n, variableNames, values);
        }

        /// <summary>
        /// Возвращает значение функции на наборе с указанным номером.
        /// </summary>
        public bool GetValue(int t)
        {
            if (t < 0 || t >= Values.Length) throw new ArgumentOutOfRangeException(nameof(t));
            return Values[t];
        }

        /// <summary>
        /// Возвращает все строки таблицы истинности: (индекс, набор, значение)
        /// </summary>
        public IEnumerable<(int Index, bool[] Assignment, bool Value)> GetTruthTable()
        {
            int size = 1 << VariableCount;
            for (int t = 0; t < size; t++)
            {
                bool[] assignment = new bool[VariableCount];

                // Раскладываем номер t на биты: x1 — старший, xn — младший
                for (int i = 0; i < VariableCount; i++)
                {
                    assignment[i] = (t & (1 << (VariableCount - 1 - i))) != 0;
                }

                yield return (t, assignment, Values[t]);
            }
        }

        /// <summary>
        /// Совершенная ДНФ в базисе {¬, ∧, ∨}
        /// </summary>
        public string ToDNF()
        {
            var terms = new List<string>(); // Список конъюнктов
            int size = 1 << VariableCount;

            for (int t = 0; t < size; t++)
            {
                // Учитываем только строки, где функция равна 1
                if (!Values[t]) continue;

                var literals = new List<string>();
                for (int i = 0; i < VariableCount; i++)
                {
                    bool bit = (t & (1 << (VariableCount - 1 - i))) != 0;
                    // При bit = true литерал — сама переменная, при false — её отрицание
                    literals.Add(bit ? VariableNames[i] : $"¬{VariableNames[i]}");
                }

                terms.Add("(" + string.Join(" ∧ ", literals) + ")");
            }

            // Особые случаи: пустая ДНФ (функция тождественно 0) и полная (тождественно 1)
            if (terms.Count == 0) return "0";
            if (terms.Count == size) return "1";

            return string.Join(" ∨ ", terms);
        }

        /// <summary>
        /// Совершенная КНФ в базисе {¬, ∧, ∨}
        /// </summary>
        public string ToCNF()
        {
            var clauses = new List<string>(); // Список дизъюнктов
            int size = 1 << VariableCount;

            for (int t = 0; t < size; t++)
            {
                // Учитываем только строки, где функция равна 0
                if (Values[t]) continue;

                var literals = new List<string>();
                for (int i = 0; i < VariableCount; i++)
                {
                    bool bit = (t & (1 << (VariableCount - 1 - i))) != 0;
                    // В КНФ переменная входит без отрицания при bit = false, с отрицанием при true
                    literals.Add(bit ? $"¬{VariableNames[i]}" : VariableNames[i]);
                }

                clauses.Add("(" + string.Join(" ∨ ", literals) + ")");
            }

            // Особые случаи: пустая КНФ (тождественно 1) и полная (тождественно 0)
            if (clauses.Count == 0) return "1";
            if (clauses.Count == size) return "0";

            return string.Join(" ∧ ", clauses);
        }

        /// <summary>
        /// Стоимость ДНФ: (число литералов, число конъюнктов)
        /// </summary>
        public (int Literals, int Terms) GetDNFCost()
        {
            int literals = 0;
            int terms = 0;
            int size = 1 << VariableCount;

            for (int t = 0; t < size; t++)
            {
                if (!Values[t]) continue;
                terms++;
                literals += VariableCount;
            }

            return (literals, terms);
        }

        /// <summary>
        /// Стоимость КНФ: (число литералов, число дизъюнктов)
        /// </summary>
        public (int Literals, int Clauses) GetCNFCost()
        {
            int literals = 0;
            int clauses = 0;
            int size = 1 << VariableCount;

            for (int t = 0; t < size; t++)
            {
                if (Values[t]) continue;
                clauses++;
                literals += VariableCount;
            }

            return (literals, clauses);
        }

        /// <summary>
        /// Проверка эквивалентности двух функций по таблицам истинности
        /// </summary>
        public EquivalenceResult CheckEquivalence(BooleanFunction other)
        {
            // Требуем одинаковую сигнатуру: иначе сравнивать таблицы некорректно
            if (VariableCount != other.VariableCount)
                throw new ArgumentException("Функции должны иметь одинаковое число переменных.");
            if (!VariableNames.SequenceEqual(other.VariableNames))
                throw new ArgumentException("Порядок и имена переменных должны совпадать.");

            int size = 1 << VariableCount;

            // Ищем первое (по возрастанию t) различие в столбцах истинности
            for (int t = 0; t < size; t++)
            {
                if (Values[t] != other.Values[t])
                {
                    // Восстанавливаем набор значений переменных, соответствующий t
                    bool[] assignment = new bool[VariableCount];
                    for (int i = 0; i < VariableCount; i++)
                    {
                        assignment[i] = (t & (1 << (VariableCount - 1 - i))) != 0;
                    }

                    return new EquivalenceResult(false, t, assignment);
                }
            }

            // Все строки совпали — функции эквивалентны
            return new EquivalenceResult(true, null, null);
        }
        /// <summary>
        /// Возвращает человекочитаемое строковое представление функции на русском языке.
        /// </summary>
        public string ToHumanString()
        {
            // Особые случаи
            if (Values.All(v => !v))
                return "Функция тождественно ложна (всегда 0)";
            if (Values.All(v => v))
                return "Функция тождественно истинна (всегда 1)";

            // Формируем ДНФ в читаемом виде
            var dnfHuman = ToDNFHuman();
            return $"Функция истинна, когда: {dnfHuman}";
        }

        /// <summary>
        /// Возвращает ДНФ в человекочитаемом виде.
        /// </summary>
        public string ToDNFHuman()
        {
            var terms = new List<string>();
            int size = 1 << VariableCount;

            for (int t = 0; t < size; t++)
            {
                if (!Values[t]) continue;

                var literals = new List<string>();
                for (int i = 0; i < VariableCount; i++)
                {
                    bool bit = (t & (1 << (VariableCount - 1 - i))) != 0;
                    // При bit = true — переменная, при false — её отрицание
                    literals.Add(bit ? VariableNames[i] : $"не {VariableNames[i]}");
                }

                // Конъюнкт: "p и не q и r"
                string term = string.Join(" и ", literals);
                terms.Add($"({term})");
            }

            // Дизъюнкция конъюнктов: "(p и q) или (не p и r)"
            return string.Join(" или ", terms);
        }

        /// <summary>
        /// Возвращает КНФ в человекочитаемом виде.
        /// </summary>
        public string ToCNFHuman()
        {
            // Особые случаи
            if (Values.All(v => v))
                return "Функция тождественно истинна (всегда 1)";
            if (Values.All(v => !v))
                return "Функция тождественно ложна (всегда 0)";

            var clauses = new List<string>();
            int size = 1 << VariableCount;

            for (int t = 0; t < size; t++)
            {
                if (Values[t]) continue;

                var literals = new List<string>();
                for (int i = 0; i < VariableCount; i++)
                {
                    bool bit = (t & (1 << (VariableCount - 1 - i))) != 0;
                    // В КНФ: при bit = true — отрицание, при false — переменная
                    literals.Add(bit ? $"не {VariableNames[i]}" : VariableNames[i]);
                }

                // Дизъюнкт: "p или не q или r"
                string clause = string.Join(" или ", literals);
                clauses.Add($"({clause})");
            }
            // Конъюнкция дизъюнктов: "(p или q) и (не p или не r)"
            return string.Join(" и ", clauses);
        }
    }

    /// <summary>
    /// Результат проверки эквивалентности
    /// </summary>
    public class EquivalenceResult
    {
        /// <summary>
        /// Признак эквивалентности: true, если таблицы совпали на всех наборах
        /// </summary>
        public bool AreEquivalent { get; }

        /// <summary>
        /// Номер первого различающего набора (контр-слова) или null, если функции эквивалентны
        /// </summary>
        public int? CounterexampleIndex { get; }

        /// <summary>
        /// Значения переменных на контр-слове (в порядке x1, ..., xn) или null при эквивалентности
        /// </summary>
        public bool[] CounterexampleAssignment { get; }

        /// <summary>
        /// Создаёт объект-результат сравнения
        /// </summary>
        public EquivalenceResult(bool areEquivalent, int? counterexampleIndex, bool[] counterexampleAssignment)
        {
            AreEquivalent = areEquivalent;
            CounterexampleIndex = counterexampleIndex;
            CounterexampleAssignment = counterexampleAssignment;
        }

        /// <summary>
        /// Возвращает человекочитаемое описание результата проверки эквивалентности.
        /// </summary>
        public string ToHumanString(string[] variableNames)
        {
            if (AreEquivalent)
            {
                return "Функции эквивалентны — их таблицы истинности совпадают на всех наборах значений. Контр-слова не существует.";
            }
            else
            {
                var assignment = CounterexampleAssignment;
                var parts = new List<string>();
                for (int i = 0; i < variableNames.Length; i++)
                {
                    parts.Add($"{variableNames[i]} = {(assignment[i] ? "1 (истина)" : "0 (ложь)")}");
                }
                string assignmentText = string.Join(", ", parts);
                return $"Функции не эквивалентны. Контр-слово (первый различающий набор): t = {CounterexampleIndex}, {assignmentText}. На этом наборе функции принимают разные значения.";
            }
        }


    }

}

