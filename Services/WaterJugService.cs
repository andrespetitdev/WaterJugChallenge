using System;
using System.Collections.Generic;
using WaterJugAPI.Models;

namespace WaterJugAPI.Services
{
    public class WaterJugService
    {
        public WaterJugResponse Solve(int x, int y, int z)
        {
            if (x <= 0 || y <= 0 || z <= 0)
                throw new ArgumentException("Capacities must be positive integers.");

            if (z > Math.Max(x, y))
                throw new InvalidOperationException("Target Z cannot be larger than the largest jar.");

            if (z % Gcd(x, y) != 0)
                throw new InvalidOperationException($"It is not possible to measure exactly {z} gallons with the given jugs.");

            var steps = new List<Step>();

            var result = Pour(x, y, z);
            steps.AddRange(result);

            return new WaterJugResponse { Solution = steps };
        }

        private static List<Step> Pour(int fromCap, int toCap, int target)
        {
            int from = fromCap;
            int to = 0;

            var steps = new List<Step>();
            int stepNumber = 1;

            steps.Add(new Step
            {
                StepNumber = stepNumber++,
                BucketX = from,
                BucketY = to,
                Action = "Fill jug X"
            });

            while (from != target && to != target)
            {
                int temp = Math.Min(from, toCap - to);

                to += temp;
                from -= temp;

                steps.Add(new Step
                {
                    StepNumber = stepNumber++,
                    BucketX = from,
                    BucketY = to,
                    Action = "Transfer from X to Y"
                });

                if (from == target || to == target)
                    break;

                if (from == 0)
                {
                    from = fromCap;
                    steps.Add(new Step
                    {
                        StepNumber = stepNumber++,
                        BucketX = from,
                        BucketY = to,
                        Action = "Fill jar X"
                    });
                }

                if (to == toCap)
                {
                    to = 0;
                    steps.Add(new Step
                    {
                        StepNumber = stepNumber++,
                        BucketX = from,
                        BucketY = to,
                        Action = "Empty jar Y"
                    });
                }
            }

            steps.Add(new Step
            {
                StepNumber = stepNumber,
                BucketX = from,
                BucketY = to,
                Action = "Final state",
                Status = "Resolved"
            });

            return steps;
        }

        private static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
    }
}
