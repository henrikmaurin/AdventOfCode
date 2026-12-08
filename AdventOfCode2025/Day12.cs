using Common;

using Google.OrTools.LinearSolver;

namespace AdventOfCode2025
{
    public class Day12 : DayBase, IDay
    {
        private const int day = 12;
        List<string> data;
        public Day12(string? testdata = null) : base(Global.Year, day, testdata != null)
        {
            if (testdata != null)
            {
                data = testdata.SplitOnNewline();
                return;
            }

            data = input.GetDataCached().SplitOnNewline(false);
        }
        public void Run()
        {
            long result1 = MeasureExecutionTime(() => Problem1());
            WriteAnswer(1, "Result: {result}", result1);

            long result2 = MeasureExecutionTime(() => Problem2());
            WriteAnswer(2, "Result: {result}", result2);
        }
        public long Problem1()
        {
            int[] area = new int[6];
                        
            List<string> gridData = new List<string>();

            int shapeno = 0;

            foreach (var row in data)
            {
                if (row.Trim() == "")
                {
                    continue;
                }
                if (row.EndsWith(":"))
                {
                    shapeno = int.Parse(row.Replace(":", "").Trim());
                           
                    continue;
                }
                if (row.Contains('#') || row.Contains('.'))
                {
                    area[shapeno]+= row.Replace(".","").Length;
                    continue;
                }
                gridData.Add(row);
            }

            int counter = 0;
            foreach (var gridRow in gridData)
            {              
                var parts = gridRow.Split(":");
                var sizePart = parts[0].Trim();
                var shapesPart = parts[1].Trim();
                var sizeParts = sizePart.Split("x");
                int gridRows = int.Parse(sizeParts[0]);
                int gridCols = int.Parse(sizeParts[1]);
                int[,] grid = new int[gridRows, gridCols];
                var shapeIndices = shapesPart.Split(" ").Select(s => int.Parse(s)).ToArray();

                //prune if total shape area > grid area
                int totalShapeArea = 0;
                for (int i = 0;i < shapeIndices.Length;i++)
                {
                    totalShapeArea += shapeIndices[i] * area[i];
                }

                if (totalShapeArea > gridRows * gridCols)
                {
                    continue;
                }
                counter++;
                
            }

            return counter;
        }

     

        


        public long Problem2()
        {
            return 0;
        }

     
    

    }
}
