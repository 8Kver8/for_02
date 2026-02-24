using Microsoft.VisualStudio.TestTools.UnitTesting;
using SecondApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondApp.Tests
{
    [TestClass()]
    public class LogicTests
    {
        [TestMethod()]
        public void TestDigitByDigit()
        {
            int x = 5;
            int y = 3;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(15, actual);
        }

        [TestMethod()]
        public void TestNumberByNumber()
        {
            int x = 10;
            int y = 10;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(100, actual);
        }

        [TestMethod()]
        public void TestOneByOne()
        {
            int x = 1;
            int y = 1;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(1, actual);
        }

        [TestMethod()]
        public void TestDigitByNumber()
        {
            int x = 1;
            int y = 100;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(100, actual);
        }

        [TestMethod()]
        public void TestThreeDigitByThreeDigit()
        {
            int x = 999;
            int y = 999;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(998001, actual);
        }

        [TestMethod()]
        public void TestFourDigitByTwoDigit()
        {
            int x = 8651;
            int y = 28;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(242228, actual);
        }
    }
}