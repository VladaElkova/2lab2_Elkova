using Microsoft.VisualStudio.TestTools.UnitTesting;
using lab2;
using System;

namespace PositiveRealNumberTests
{
    [TestClass]
    public class PositiveRealNumberTests
    {
        [TestMethod]
        public void DefaultConstructor_InitializesWithZeros()
        {
            var number = new PositiveRealNumber();
            Assert.AreEqual(0, number.IntegerPart);
            Assert.AreEqual(0.0, number.FractionalPart);
            Assert.AreEqual(0.0, number.FullNumber);
        }

        [TestMethod]
        public void ParameterizedConstructor_SetsValidValues()
        {
            var number = new PositiveRealNumber(5, 0.75);
            Assert.AreEqual(5, number.IntegerPart);
            Assert.AreEqual(0.75, number.FractionalPart);
            Assert.AreEqual(5.75, number.FullNumber);
        }

        [TestMethod]
        public void Init_ThrowsException_WhenIntegerPartIsNegative()
        {
            var number = new PositiveRealNumber();
            Assert.ThrowsException<ArgumentException>(() => number.Init(-1, 0.5));
        }

        [TestMethod]
        public void Init_ThrowsException_WhenFractionalPartIsOneOrMore()
        {
            var number = new PositiveRealNumber();
            Assert.ThrowsException<ArgumentException>(() => number.Init(3, 1.0));
        }

        [TestMethod]
        public void FullNumber_Property_ReturnsCorrectSum()
        {
            var number = new PositiveRealNumber(10, 0.333);
            Assert.AreEqual(10.333, number.FullNumber, 0.001);
        }

        [TestMethod]
        public void IntegerPart_Setter_ThrowsException_WhenNegative()
        {
            var number = new PositiveRealNumber(5, 0.25);
            Assert.ThrowsException<ArgumentException>(() => number.IntegerPart = -3);
        }

        [TestMethod]
        public void FractionalPart_Setter_ThrowsException_WhenValueIsOneOrMore()
        {
            var number = new PositiveRealNumber(2, 0.5);
            Assert.ThrowsException<ArgumentException>(() => number.FractionalPart = 1.2);
        }

        [TestMethod]
        public void RoundToNearestInteger_RoundsUp_WhenFractionalPartIsHalfOrMore()
        {
            var number = new PositiveRealNumber(7, 0.6);
            Assert.AreEqual(8, number.RoundToNearestInteger());
        }

        [TestMethod]
        public void RoundToNearestInteger_RoundsDown_WhenFractionalPartIsLessThanHalf()
        {
            var number = new PositiveRealNumber(7, 0.4);
            Assert.AreEqual(7, number.RoundToNearestInteger());
        }

        [TestMethod]
        public void Add_Method_CorrectlyAddsAndNormalizesNumbers()
        {
            var num1 = new PositiveRealNumber(3, 0.7);
            var num2 = new PositiveRealNumber(4, 0.4);
            var result = PositiveRealNumber.Add(num1, num2);

            Assert.AreEqual(8, result.IntegerPart);
            Assert.AreEqual(0.1, result.FractionalPart, 0.001);
            Assert.AreEqual(8.1, result.FullNumber, 0.001);
        }
    }
}