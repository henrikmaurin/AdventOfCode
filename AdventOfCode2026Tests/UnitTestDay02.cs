using AdventOfCode2026;
using Common;

namespace Tests
{
	[TestClass]
	public class UnitTestDay02
	{
		private Day02 day;
        private string data;
        private string[] testdata;

        [TestInitialize]
        public void Init()
        {
            data = @"";
            testdata = data.SplitOnNewlineArray(false);

            day = new Day02(data);
		}

		[TestMethod("Day 2, TravelFromTo")]
		[TestCategory("Example data")]
		public void TravelFromTo1()
		{
			string input = "obbvb";
            long result = day.ProcessTravel(input);
            Assert.AreEqual(16, result);
		}
        [TestMethod("Day 2, TravelFromTo")]
        [TestCategory("Example data")]
        public void TravelFromTo2()
        {
            string input = "roygbv";
            long result = day.ProcessTravel(input);
            Assert.AreEqual(11, result);
        }
        [TestMethod("Day 2, TravelFromTo")]
        [TestCategory("Example data")]
        public void TravelFromTo3()
        {
            string input = "vbgyor";
            long result = day.ProcessTravel(input);
            Assert.AreEqual(30, result);
        }
        [TestMethod("Day 2, TravelFromTo")]
        [TestCategory("Example data")]
        public void TravelFromTo4()
        {
            string input = "vvvvvv";
            long result = day.ProcessTravel(input);
            Assert.AreEqual(35, result);
        }


        [TestMethod("Day 2, Part 1")]
		[TestCategory("Example data")]
		public void Part1()
		{
            string input = "obbvb";
			Assert.AreEqual(1, 1);
		}

        [TestMethod("Day 2, RearrangeTravel")]
        [TestCategory("Example data")]
        public void RearrangeTravel1()
        {
            string input = "rybryb";
            Assert.AreEqual("rrbbyy", day.RearrangeTravel(input));
        }
        [TestMethod("Day 2, RearrangeTravel")]
        [TestCategory("Example data")]
        public void RearrangeTravel2()
        {
            string input = "vrvbvg";
            Assert.AreEqual("rvvvbg", day.RearrangeTravel(input));
        }
        [TestMethod("Day 2, RearrangeTravel")]
        [TestCategory("Example data")]
        public void RearrangeTravel3()
        {
            string input = "groovyyoyo";
            Assert.AreEqual(55, day.ProcessTravel(day.RearrangeTravel(input)));
        }
        public void RearrangeTravel4()
        {
            string input = "roygbvroygbvroygbv";
            Assert.AreEqual(103, day.ProcessTravel(day.RearrangeTravel(input)));
        }

        [TestMethod("Day 2, Part 2")]
		[TestCategory("Example data")]
		public void Part2()
		{

			Assert.AreEqual(2, 2);
		}
	}
}
