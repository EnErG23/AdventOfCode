using AdventOfCode.Models;

namespace AdventOfCode.Y2026.Days
{
    public class Day02 : Day
    {
        public Day02(int year, int day, bool test) : base(year, day, test) { }        

        public override string RunPart1()
        {
            long result = 0;            
            List<char> waypoints = new() { 'r', 'o', 'y', 'g', 'b', 'v' };            

            foreach (var input in Inputs[0])
            {
                var stepToNextWaypoint = waypoints.IndexOf(input);

                if(stepToNextWaypoint == 0)
                    stepToNextWaypoint = 6;
                else
                {
                    for(int i = 0; i < stepToNextWaypoint; i++)
                    {
                        waypoints.Add(waypoints[0]);
                        waypoints.RemoveAt(0);
                    }
                }

                result += stepToNextWaypoint;
            }

            return result.ToString();
        }

        public override string RunPart2()
        {
            long result = 0;            
            List<char> waypoints = new() { 'r', 'o', 'y', 'g', 'b', 'v' };            

            foreach (var input in Inputs[0].OrderBy(i => i == 'r' ? 0 : i=='v' ? 1 : i=='b' ? 2 : i=='g' ? 3 : i=='y' ? 4 : 5))
            {
                var stepToNextWaypoint = waypoints.IndexOf(input);

                if(stepToNextWaypoint == 0)
                    stepToNextWaypoint = 6;
                else
                {
                    for(int i = 0; i < stepToNextWaypoint; i++)
                    {
                        waypoints.Add(waypoints[0]);
                        waypoints.RemoveAt(0);
                    }
                }
                
                result += stepToNextWaypoint;
            }

            return result.ToString();
        }
    }
}