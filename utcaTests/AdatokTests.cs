using Microsoft.VisualStudio.TestTools.UnitTesting;
using GLS_CLI_13A;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GLS_CLI_13A.Tests
{
    [TestClass()]
    public class ProgramTests
    {
        [TestMethod()]
        [DataRow(10, 100, 10)]
        [DataRow(16, 200, 8)]
        [DataRow(0, 0, 0)]
        public void AtlagTest(int liter, int tav, int elvart)
        {
            //o	10 liter / 100 km =>  10 o   16 liter / 200 km => 8 o   0 liter / 0 km => 0
            double actual = Program.Atlag(tav, liter);
            Assert.AreEqual(elvart, actual);
        }
    }
}