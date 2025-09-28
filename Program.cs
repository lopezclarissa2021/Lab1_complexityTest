using System.Diagnostics;

namespace Lab1_ComplexityTest
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create test arrays
            int[] arr1 = new int[1000];
            int[] arr2 = new int[10000];
            int[] arr3 = new int[100000];

            // Fill arrays with values (all 1s for simplicity)
            FillArray(arr1);
            FillArray(arr2);
            FillArray(arr3);

            // Run and time each method
            TestMethod("O(1)", RunConstantScenario, arr1, arr2, arr3);
            TestMethod("O(n)", RunLinearScenario, arr1, arr2, arr3);
            TestMethod("O(n²)", RunQuadraticScenario, arr1, arr2, arr3);

            Console.WriteLine("Done. Press any key to exit.");
            Console.ReadKey();
        }

        static void FillArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
                arr[i] = 1;
        }

        // O(1)
        static int RunConstantScenario(int[] arr)
        {
            return arr[0];
        }

        // O(n)
        static int RunLinearScenario(int[] arr)
        {
            int sum = 0;
            foreach (var num in arr)
                sum += num;
            return sum;
        }

        // O(n²)
        static int RunQuadraticScenario(int[] arr)
        {
            int total = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length; j++)
                {
                    total += arr[i] * arr[j];
                }
            }
            return total;
        }

        static void TestMethod(string label, Func<int[], int> method, params int[][] arrays)
        {
            foreach (var arr in arrays)
            {
                var sw = Stopwatch.StartNew();
                var result = method(arr);
                sw.Stop();
                Console.WriteLine($"{label} with n={arr.Length}: {sw.ElapsedMilliseconds} ms (result={result})");
            }
            Console.WriteLine();
        }
    }
}
