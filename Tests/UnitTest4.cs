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
            var f = BooleanFunction.FromNumber(2, new BigInteger(8), new[] { "p", "q" }); // p & q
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
        public void Ctor_ValuesLengthMismatch_Throws()
        {
            Assert.Throws<ArgumentException>(() => new BooleanFunction(2, new[] { "p", "q" }, new bool[3]));
        }
    }
}