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
        public void Test1()
        {
            int x = 5;
            int y = 3;
            int expected = 15;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod()]
        public void Test2()
        {
            int x = 10;
            int y = 10;
            int expected = 100;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod()]
        public void Test3()
        {
            int x = 1;
            int y = 1;
            int expected = 1;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod()]
        public void Test4()
        {
            int x = 1;
            int y = 100;
            int expected = 100;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod()]
        public void Test5()
        {
            int x = 999;
            int y = 999;
            int expected = 998001;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod()]
        public void Test6()
        {
            int x = 8651;
            int y = 28;
            int expected = 242228;
            int actual = Logic.Multiply(x, y);
            Assert.AreEqual(expected, actual);
        }
    }
}