using System.Numerics;
using Library.Lab4;

namespace Tests
{
    public class BooleanFunctionTests
    {
        [Fact]
        public void FromNumber_11_N3_Column()
        {
            var f = BooleanFunction.FromNumber(3, new BigInteger(11), new[] { "p", "q", "r" });
            Assert.Equal(new[] { true, true, false, true, false, false, false, false }, f.Values);
        }

        [Fact]
        public void GetTruthTable_FirstVariableIsMostSignificant()
        {
            var rows = BooleanFunction.FromNumber(3, 11, new[] { "p", "q", "r" }).GetTruthTable().ToList();
            Assert.Equal(8, rows.Count);
            Assert.Equal(new[] { false, false, true }, rows[1].Assignment);
            Assert.Equal(new[] { true, false, false }, rows[4].Assignment);
            Assert.True(rows[3].Value);
            Assert.False(rows[2].Value);
        }

        [Theory]
        [InlineData(0, false)]
        [InlineData(1, false)]
        [InlineData(2, false)]
        [InlineData(3, true)]
        public void GetValue_ValidIndex(int t, bool expected)
        {
            var f = BooleanFunction.FromNumber(2, new BigInteger(8), new[] { "p", "q" });
            Assert.Equal(expected, f.GetValue(t));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(4)]
        [InlineData(100)]
        public void GetValue_OutOfRange_Throws(int t)
        {
            var f = BooleanFunction.FromNumber(2, new BigInteger(8));
            Assert.Throws<ArgumentOutOfRangeException>(() => f.GetValue(t));
        }

        [Fact]
        public void ToDNF_Preset11_ExactString()
        {
            var f = BooleanFunction.FromNumber(3, new BigInteger(11), new[] { "p", "q", "r" });
            Assert.Equal("(¬p ∧ ¬q ∧ ¬r) ∨ (¬p ∧ ¬q ∧ r) ∨ (¬p ∧ q ∧ r)", f.ToDNF());
        }

        [Fact]
        public void ToCNF_Preset11_ExactString()
        {
            var f = BooleanFunction.FromNumber(3, new BigInteger(11), new[] { "p", "q", "r" });
            Assert.Equal("(p ∨ ¬q ∨ r) ∧ (¬p ∨ q ∨ r) ∧ (¬p ∨ q ∨ ¬r) ∧ (¬p ∨ ¬q ∨ r) ∧ (¬p ∨ ¬q ∨ ¬r)", f.ToCNF());
        }

        [Fact]
        public void Costs_Preset11()
        {
            var f = BooleanFunction.FromNumber(3, new BigInteger(11), new[] { "p", "q", "r" });
            Assert.Equal((9, 3), f.GetDNFCost());
            Assert.Equal((15, 5), f.GetCNFCost());
        }

        [Theory]
        [InlineData(0, "0", "0")]
        [InlineData(255, "1", "1")]
        public void ConstantFunctions_CollapseToLiteral(int num, string dnf, string cnf)
        {
            var f = BooleanFunction.FromNumber(3, new BigInteger(num), new[] { "p", "q", "r" });
            Assert.Equal(dnf, f.ToDNF());
            Assert.Equal(cnf, f.ToCNF());
        }

        [Fact]
        public void ToDNFHuman_Preset11_ExactString()
        {
            var f = BooleanFunction.FromNumber(3, new BigInteger(11), new[] { "p", "q", "r" });
            Assert.Equal("(не p и не q и не r) или (не p и не q и r) или (не p и q и r)", f.ToDNFHuman());
        }

        [Fact]
        public void ToCNFHuman_Preset11_ExactString()
        {
            var f = BooleanFunction.FromNumber(3, new BigInteger(11), new[] { "p", "q", "r" });
            Assert.Equal("(p или не q или r) и (не p или q или r) и (не p или q или не r) и (не p или не q или r) и (не p или не q или не r)", f.ToCNFHuman());
        }

        [Fact]
        public void ToHumanString_Constants_WorkCorrectly()
        {
            var fFalse = BooleanFunction.FromNumber(3, new BigInteger(0), new[] { "p", "q", "r" });
            Assert.Equal("Функция тождественно ложна (всегда 0)", fFalse.ToHumanString());

            var fTrue = BooleanFunction.FromNumber(3, new BigInteger(255), new[] { "p", "q", "r" });
            Assert.Equal("Функция тождественно истинна (всегда 1)", fTrue.ToHumanString());
        }

        [Fact]
        public void ToDNFHuman_ConstantFalse_ReturnsEmptyString_CurrentBehavior()
        {
            var f = BooleanFunction.FromNumber(3, new BigInteger(0), new[] { "p", "q", "r" });
            Assert.Equal("", f.ToDNFHuman());
        }

        [Fact]
        public void ToDNFHuman_ConstantTrue_ReturnsFullExpansion_CurrentBehavior()
        {
            var f = BooleanFunction.FromNumber(3, new BigInteger(255), new[] { "p", "q", "r" });
            var s = f.ToDNFHuman();
            Assert.Contains("или", s);
            Assert.DoesNotContain("тождественно", s);
        }

        [Fact]
        public void EquivalenceResult_ToHumanString_Equivalent()
        {
            var left = FormulaEvaluator.EvaluateFormula("p|!p");
            var right = FormulaEvaluator.EvaluateFormula("p=p");
            var r = left.CheckEquivalence(right);

            Assert.Equal("Функции эквивалентны — их таблицы истинности совпадают на всех наборах значений. Контр-слова не существует.", r.ToHumanString(new[] { "p" }));
        }

        [Fact]
        public void EquivalenceResult_ToHumanString_NotEquivalent()
        {
            var left = FormulaEvaluator.EvaluateFormula("p|q", new[] { "p", "q" });
            var right = FormulaEvaluator.EvaluateFormula("p&q", new[] { "p", "q" });
            var r = left.CheckEquivalence(right);

            Assert.Equal("Функции не эквивалентны. Контр-слово (первый различающий набор): t = 1, p = 0 (ложь), q = 1 (истина). На этом наборе функции принимают разные значения.", r.ToHumanString(new[] { "p", "q" }));
        }

        [Fact]
        public void EquivalenceResult_ToHumanString_NullNames_ThrowsNullReference_CurrentBehavior()
        {
            var left = FormulaEvaluator.EvaluateFormula("p|q", new[] { "p", "q" });
            var right = FormulaEvaluator.EvaluateFormula("p&q", new[] { "p", "q" });
            var r = left.CheckEquivalence(right);

            Assert.Throws<NullReferenceException>(() => r.ToHumanString(null));
        }
    }
    public class FormulaEvaluatorTests
    {
        private static string Bits(BooleanFunction f) => new string(f.Values.Select(v => v ? '1' : '0').ToArray());

        [Theory]
        [InlineData("!p", "not p")]
        [InlineData("p&q", "p and q")]
        [InlineData("p|q", "p or q")]
        [InlineData("!p&q|!r", "not p and q or not r")]
        public void WordAliases_EqualSymbolic(string symbolic, string words)
        {
            var a = FormulaEvaluator.EvaluateFormula(symbolic);
            var b = FormulaEvaluator.EvaluateFormula(words);
            Assert.Equal(a.VariableNames, b.VariableNames);
            Assert.Equal(a.Values, b.Values);
        }

        [Theory]
        [InlineData("p&q|!r", "10101011")]
        [InlineData("p|q&r", "00011111")]
        [InlineData("p&q|r", "01010111")]
        [InlineData("p^q|r", "01111101")]
        [InlineData("p|q^r", "01101111")]
        [InlineData("p&q^r", "01010110")]
        [InlineData("p^q&r", "00011110")]
        [InlineData("p->q|r", "11110111")]
        [InlineData("p|q->r", "11010101")]
        [InlineData("p=q->r", "00101101")]
        [InlineData("p->q=r", "01011001")]
        [InlineData("p->q->r", "11111101")]
        [InlineData("p^q^r", "01101001")]
        public void Precedence_MatchesExpectedColumn(string formula, string expectedBits)
        {
            var f = FormulaEvaluator.EvaluateFormula(formula, new[] { "p", "q", "r" });
            Assert.Equal(expectedBits, Bits(f));
        }

        [Fact]
        public void Implication_IsRightAssociative()
        {
            var chain = FormulaEvaluator.EvaluateFormula("p->q->r", new[] { "p", "q", "r" });
            var grouped = FormulaEvaluator.EvaluateFormula("p->(q->r)", new[] { "p", "q", "r" });
            Assert.Equal(chain.Values, grouped.Values);
            Assert.True(chain.GetValue(2));
            var leftGrouped = FormulaEvaluator.EvaluateFormula("(p->q)->r", new[] { "p", "q", "r" });
            Assert.False(leftGrouped.GetValue(2));
        }

        [Fact]
        public void Variables_AreInFirstAppearanceOrder()
        {
            var f = FormulaEvaluator.EvaluateFormula("q->p");
            Assert.Equal(new[] { "q", "p" }, f.VariableNames);
            Assert.Equal(new[] { true, true, false, true }, f.Values);
        }

        [Fact]
        public void ExplicitNames_MustMatchAppearanceOrder()
        {
            Assert.Throws<ArgumentException>(() => FormulaEvaluator.EvaluateFormula("q->p", new[] { "p", "q" }));
        }

        [Fact]
        public void Constants_ZeroVariables()
        {
            var fTrue = FormulaEvaluator.EvaluateFormula("true");
            Assert.Equal(0, fTrue.VariableCount);
            Assert.Equal(new[] { true }, fTrue.Values);

            var fFalse = FormulaEvaluator.EvaluateFormula("FALSE");
            Assert.Equal(0, fFalse.VariableCount);
            Assert.Equal(new[] { false }, fFalse.Values);
        }

        [Theory]
        [InlineData("0")]
        [InlineData("1")]
        [InlineData("1p")]
        public void NumericLiterals_NotSupported_ThrowsFormatException(string formula)
        {
            Assert.Throws<FormatException>(() => FormulaEvaluator.EvaluateFormula(formula));
        }



        [Theory]
        [InlineData("p&q", 2, "0001")]
        [InlineData("p|q", 2, "0111")]
        [InlineData("p^q", 2, "0110")]
        [InlineData("p=q", 2, "1001")]
        [InlineData("p->q", 2, "1101")] 
        public void EachOperator_Alone(string formula, int varCount, string expectedBits)
        {
            var f = FormulaEvaluator.EvaluateFormula(formula);
            Assert.Equal(varCount, f.VariableCount);
            Assert.Equal(expectedBits, Bits(f));
        }


        [Fact]
        public void Priority_Negation_StrongerThan_And()
        {
            var bare = FormulaEvaluator.EvaluateFormula("!p&q", new[] { "p", "q" });
            var grouped1 = FormulaEvaluator.EvaluateFormula("(!p)&q", new[] { "p", "q" });
            var grouped2 = FormulaEvaluator.EvaluateFormula("!(p&q)", new[] { "p", "q" });

            Assert.Equal(grouped1.Values, bare.Values);
            Assert.NotEqual(grouped2.Values, bare.Values);
        }

        [Fact]
        public void Priority_And_StrongerThan_Or()
        {
            var bare = FormulaEvaluator.EvaluateFormula("p&q|r", new[] { "p", "q", "r" });
            var grouped1 = FormulaEvaluator.EvaluateFormula("(p&q)|r", new[] { "p", "q", "r" });
            var grouped2 = FormulaEvaluator.EvaluateFormula("p&(q|r)", new[] { "p", "q", "r" });

            Assert.Equal(grouped1.Values, bare.Values);
            Assert.NotEqual(grouped2.Values, bare.Values);
        }

        [Fact]
        public void Priority_Xor_StrongerThan_Or()
        {
            var bare = FormulaEvaluator.EvaluateFormula("p^q|r", new[] { "p", "q", "r" });
            var grouped1 = FormulaEvaluator.EvaluateFormula("(p^q)|r", new[] { "p", "q", "r" });
            var grouped2 = FormulaEvaluator.EvaluateFormula("p^(q|r)", new[] { "p", "q", "r" });

            Assert.Equal(grouped1.Values, bare.Values);
            Assert.NotEqual(grouped2.Values, bare.Values);
        }

        [Fact]
        public void Priority_Or_StrongerThan_Implication()
        {
            var bare = FormulaEvaluator.EvaluateFormula("p|q->r", new[] { "p", "q", "r" });
            var grouped1 = FormulaEvaluator.EvaluateFormula("(p|q)->r", new[] { "p", "q", "r" });
            var grouped2 = FormulaEvaluator.EvaluateFormula("p|(q->r)", new[] { "p", "q", "r" });

            Assert.Equal(grouped1.Values, bare.Values);
            Assert.NotEqual(grouped2.Values, bare.Values);
        }

        [Fact]
        public void Priority_Implication_StrongerThan_Equivalence()
        {
            var bare = FormulaEvaluator.EvaluateFormula("p->q=r", new[] { "p", "q", "r" });
            var grouped1 = FormulaEvaluator.EvaluateFormula("(p->q)=r", new[] { "p", "q", "r" });
            var grouped2 = FormulaEvaluator.EvaluateFormula("p->(q=r)", new[] { "p", "q", "r" });

            Assert.Equal(grouped1.Values, bare.Values);
            Assert.NotEqual(grouped2.Values, bare.Values);
        }


        [Fact]
        public void Associativity_Implication_Right()
        {
            var chain = FormulaEvaluator.EvaluateFormula("p->q->r", new[] { "p", "q", "r" });
            var right = FormulaEvaluator.EvaluateFormula("p->(q->r)", new[] { "p", "q", "r" });
            var left = FormulaEvaluator.EvaluateFormula("(p->q)->r", new[] { "p", "q", "r" });

            Assert.Equal(right.Values, chain.Values);
            Assert.NotEqual(left.Values, chain.Values);
        }

        [Fact]
        public void Associativity_Equivalence_Right()
        {
            var chain = FormulaEvaluator.EvaluateFormula("p=q=r", new[] { "p", "q", "r" });
            var right = FormulaEvaluator.EvaluateFormula("p=(q=r)", new[] { "p", "q", "r" });
            var left = FormulaEvaluator.EvaluateFormula("(p=q)=r", new[] { "p", "q", "r" });

            Assert.Equal(right.Values, chain.Values);
            Assert.Equal(left.Values, chain.Values);
        }

        [Fact]
        public void Associativity_Xor_Left()
        {
            var chain = FormulaEvaluator.EvaluateFormula("p^q^r", new[] { "p", "q", "r" });
            var left = FormulaEvaluator.EvaluateFormula("(p^q)^r", new[] { "p", "q", "r" });
            var right = FormulaEvaluator.EvaluateFormula("p^(q^r)", new[] { "p", "q", "r" });

            Assert.Equal(left.Values, chain.Values);
            Assert.Equal(right.Values, chain.Values);
        }

        [Theory]
        [InlineData("true")]
        [InlineData("TRUE")]
        [InlineData("True")]
        public void Constant_True_IsIndependentOfVariables(string formula)
        {
            var f = FormulaEvaluator.EvaluateFormula(formula);
            Assert.Equal(0, f.VariableCount);
            Assert.Single(f.Values);
            Assert.True(f.Values[0]);
        }

        [Theory]
        [InlineData("false")]
        [InlineData("FALSE")]
        [InlineData("False")]
        public void Constant_False_IsIndependentOfVariables(string formula)
        {
            var f = FormulaEvaluator.EvaluateFormula(formula);
            Assert.Equal(0, f.VariableCount);
            Assert.Single(f.Values);
            Assert.False(f.Values[0]);
        }

        [Theory]
        [InlineData("!p", "not p")]
        [InlineData("!p", "NOT p")]
        [InlineData("p&q", "p and q")]
        [InlineData("p&q", "p AND q")]
        [InlineData("p|q", "p or q")]
        [InlineData("p|q", "p OR q")]
        public void WordAliases_AreCaseInsensitive(string symbolic, string words)
        {
            var a = FormulaEvaluator.EvaluateFormula(symbolic);
            var b = FormulaEvaluator.EvaluateFormula(words);
            Assert.Equal(a.Values, b.Values);
        }

        [Fact]
        public void Variables_FirstAppearanceOrder()
        {
            var f = FormulaEvaluator.EvaluateFormula("q & p & r");
            Assert.Equal(new[] { "q", "p", "r" }, f.VariableNames);
        }

        [Fact]
        public void Variables_CaseSensitive()
        {
            var f = FormulaEvaluator.EvaluateFormula("p & P");
            Assert.Equal(2, f.VariableCount);
            Assert.Contains("p", f.VariableNames);
            Assert.Contains("P", f.VariableNames);
        }

        [Fact]
        public void Variables_RepeatedOnlyOnce()
        {
            var f = FormulaEvaluator.EvaluateFormula("p & p & p");
            Assert.Single(f.VariableNames);
            Assert.Equal("p", f.VariableNames[0]);
        }

        [Fact]
        public void Variables_WithDigits()
        {
            var f = FormulaEvaluator.EvaluateFormula("x1 & y2 & z_3");
            Assert.Equal(new[] { "x1", "y2", "z_3" }, f.VariableNames);
        }

        [Fact]
        public void NestedParentheses_Work()
        {
            var f = FormulaEvaluator.EvaluateFormula("(((p)))");
            Assert.Equal(new[] { false, true }, f.Values);
        }

        [Fact]
        public void MultipleLevelsOfGrouping()
        {
            var f1 = FormulaEvaluator.EvaluateFormula("(p | q) & !(p & q)");
            var f2 = FormulaEvaluator.EvaluateFormula("p ^ q");
            Assert.Equal(f1.Values, f2.Values);
        }
    }
}
