using Common;

namespace AdventOfCode2026
{
    public class Day01 : DayBase, IDay
    {
        private const int day = 1;
        List<int> data;
        public Day01(string? testdata = null) : base(Global.Year, day, testdata != null)
        {
            if (testdata != null)
            {
                data = testdata.SplitOnNewline().ToInt();
                return;
            }

            data = input.GetDataCached().SplitOnNewline().ToInt();
        }
        public void Run()
        {
            int result1 = MeasureExecutionTime(() => Problem1());
            WriteAnswer(1, "Result: {result}", result1);

            int result2 = MeasureExecutionTime(() => Problem2());
            WriteAnswer(2, "Result: {result}", result2);
        }
        public int Problem1()
        {
            List<(int, int)> groupedData = GroupAndCount(data);

            int result = 1;
            foreach (var item in groupedData.Take(3))
            {
                result *= item.Item1;
            }

            return result;
        }
        public int Problem2()
        {
            List<(int, int)> groupedData = GroupAndCountAsc(data);

            int result = 1;
            foreach (var item in groupedData.Take(3))
            {
                result *= item.Item1;
            }

            return result;
        }

        public List<(int,int)> GroupAndCount(List<int> data)
        {           
            var groupedData = data.GroupBy(x => x)
                                  .Select(g => (Value: g.Key, Count: g.Count()))
                                  .OrderByDescending(g => g.Count)
                                  .ToList();

            return groupedData.Select(g => (g.Value, g.Count)).ToList();
        }

        public List<(int, int)> GroupAndCountAsc(List<int> data)
        {           
            var groupedData = data.GroupBy(x => x)
                                  .Select(g => (Value: g.Key, Count: g.Count()))
                                  .OrderBy(g => g.Count)
                                  .ToList();

            return groupedData.Select(g => (g.Value, g.Count)).ToList();
        }
    }
}
