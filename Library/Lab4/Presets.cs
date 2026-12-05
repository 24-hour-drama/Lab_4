using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Library.Lab4
{
    /// <summary>
    /// Обязательные пресеты 
    /// </summary>
    public static class Presets
    {
        /// <summary>
        /// Пресет 1: n = 3, переменные p, q, r, номер 11
        /// </summary>
        public static BooleanFunction GetPreset1()
        {
            return BooleanFunction.FromNumber(3, new BigInteger(11), new[] { "p", "q", "r" });
        }

        /// <summary>
        /// Пресет 2: формула (p | q) -> r
        /// </summary>
        public static BooleanFunction GetPreset2()
        {
            return FormulaEvaluator.EvaluateFormula("(p | q) -> r", new[] { "p", "q", "r" });
        }

        /// <summary>
        /// Пресет 3: сравнение (p & q) | (p & !q) с p
        /// </summary>
        public static (BooleanFunction f1, BooleanFunction f2, EquivalenceResult result) GetPreset3()
        {
            var f1 = FormulaEvaluator.EvaluateFormula("(p & q) | (p & !q)", new[] { "p", "q" });

            // f2 = p, но с теми же переменными p, q
            bool[] f2Values = new bool[4];
            f2Values[0] = false; // p=0, q=0
            f2Values[1] = false; // p=0, q=1
            f2Values[2] = true;  // p=1, q=0
            f2Values[3] = true;  // p=1, q=1
            var f2 = new BooleanFunction(2, new[] { "p", "q" }, f2Values);

            var result = f1.CheckEquivalence(f2);
            return (f1, f2, result);
        }
    }
}
