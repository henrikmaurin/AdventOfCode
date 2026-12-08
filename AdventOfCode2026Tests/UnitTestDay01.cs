using AdventOfCode2026;
using Common;

namespace Tests
{
	[TestClass]
	public class UnitTestDay01
	{
		private Day01 day; 
		private string data;
        private int[] testdata;

        [TestInitialize]
        public void Init()
        {
            data = @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";
            testdata = data.SplitOnNewlineArray(false).ToInt();

            day = new Day01(data);
		}


		[TestMethod("Day 1, Part 1")]
		[TestCategory("Example data")]
		public void Part1()
		{
			int result = day.Problem1();

            Assert.AreEqual(186276, result);
		}

		[TestMethod("Day 1, Part 2")]
		[TestCategory("Example data")]
		public void Part2()
		{
            int result = day.Problem2();

            Assert.AreEqual(193050, result);
		}
	}
}
