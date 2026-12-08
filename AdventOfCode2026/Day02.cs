using System.Text;

using Common;

namespace AdventOfCode2026
{
    public class Day02 : DayBase, IDay
    {
        private const int day = 2;
        string data;
        public Day02(string? testdata = null) : base(Global.Year, day, testdata != null)
        {
            if (testdata != null)
            {
                data = testdata.IsSingleLine();
                return;
            }

            data = input.GetDataCached().IsSingleLine();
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
            long result = ProcessTravel(data);

            return result;
        }
        public long Problem2()
        {
            long result = ProcessTravel(RearrangeTravel(data));

            return result;
        }

        Dictionary<string, int> distancies = new Dictionary<string, int>();

        public void InitDistancies()
        {
            distancies.Clear();
            const string travelorder = "roygbvroygbv";
            for (int i = 0; i < travelorder.Length - 1; i++)
            {
                for (int j = i + 1; j < travelorder.Length; j++)
                {
                    string from = travelorder[i].ToString();
                    string to = travelorder[j].ToString();
                    int distance = j - i;
                    string key = $"{from}{to}";
                    distancies[key] = distance;
                }
            }
        }


        public int TravelFromTo(string from, string to)
        {
            if (distancies.Count == 0)
            {
                InitDistancies();
            }

            string key = $"{from}{to}";
          
                return distancies[key];
            /*
            const string travelorder = "roygbvroygbv";
            int fromIndex = from == " " ? 0 : travelorder.IndexOf(from);
            int toIndex = travelorder.IndexOf(to, fromIndex + 1);

            int distance = toIndex - fromIndex;
            distancies[key] = distance;
            */
          
        }

        public long ProcessTravel(string travel, string start = "r")
        {
            long totalDistance = 0;
            string from = start;
            foreach (var item in travel)
            {               
                string to = item.ToString();
                int distance = TravelFromTo(from, to);
                totalDistance += distance;
                from = to;
            }
            return totalDistance;
        }

        public string RearrangeTravel(string travel, string start = "r")
        {           
            StringBuilder travelList = new StringBuilder();
           
            Dictionary<string, int> colorGroups = travel.GroupBy(c => c)
                .Select(g => new { Color = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToDictionary(g => g.Color.ToString(), g => g.Count);

            string currentColor = start;

            while (colorGroups.Values.Sum() > 0)
            {
                List<string> furtherstColors = GetFurtherstFrom(currentColor);
                while (furtherstColors.Count > 0)
                {
                    string nextColor = furtherstColors.FirstOrDefault(c => colorGroups.ContainsKey(c) && colorGroups[c] > 0);
                    if (nextColor != null)
                    {
                        travelList.Append(nextColor);
                        colorGroups[nextColor]--;
                        currentColor = nextColor;
                        break;
                    }
                    else
                    {
                        furtherstColors.RemoveAt(0);
                    }
                }
            }

            return travelList.ToString();
        }

        Dictionary<string, List<string>> furtherstCache = new Dictionary<string, List<string>>();

        public List<string> GetFurtherstFrom(string from)
        {
            if (furtherstCache.ContainsKey(from))
            {
                return furtherstCache[from];
            }

            const string travelorder = "roygbvroygbv";
            int fromPos = travelorder.IndexOf(from);
            List<string> furtherst = new List<string>();
            
            for (int i = 6; i > 0; i--)
            {
                int toPos = fromPos + i;
                if (toPos < travelorder.Length)
                {
                    furtherst.Add(travelorder[toPos].ToString());
                }
            }
            furtherstCache[from] = furtherst;
            return furtherst;
        }
     


    }
}
