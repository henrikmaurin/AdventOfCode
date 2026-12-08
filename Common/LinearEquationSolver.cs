using System.Numerics;

namespace Common
{
    public class LinearSolution
    {
        public bool HasUniqueSolution;
        public bool HasNoSolution;
        public bool HasInfiniteSolutions;

        public int[] UniqueSolution;              // if unique
        public int[] MinimalNonNegativeSolution;  // if available
        public int[] BaseSolution;                // x0
        public List<int[]> FreeVectors;           // direction vectors
    }

    public class LinearEquationSolver
    {
        public static LinearSolution Solve(int[,] A)
        {
            int n = A.GetLength(0);
            int m = A.GetLength(1) - 1; // variables
            int[,] mat = (int[,])A.Clone();

            int rank = 0;
            int[] pivotPos = new int[n];
            Array.Fill(pivotPos, -1);

            // ---------------------------
            //   Gaussian elimination
            // ---------------------------
            for (int col = 0, row = 0; col < m && row < n; col++)
            {
                int sel = row;
                while (sel < n && mat[sel, col] == 0)
                    sel++;

                if (sel == n)
                    continue;

                swapRows(mat, sel, row);
                pivotPos[row] = col;

                // Normalize pivot row
                int g = 0;
                for (int j = col; j <= m; j++)
                    g = Gcd(g, mat[row, j]);

                if (g > 1)
                    for (int j = col; j <= m; j++)
                        mat[row, j] /= g;

                for (int i = row + 1; i < n; i++)
                {
                    if (mat[i, col] != 0)
                    {
                        int a = mat[i, col];
                        int b = mat[row, col];

                        for (int j = col; j <= m; j++)
                            mat[i, j] = mat[i, j] * b - mat[row, j] * a;

                        // Normalize eliminated row
                        g = 0;
                        for (int j = col; j <= m; j++)
                            g = Gcd(g, mat[i, j]);

                        if (g > 1)
                            for (int j = col; j <= m; j++)
                                mat[i, j] /= g;
                    }
                }
                row++;
            }

            // Count rank
            for (int i = 0; i < n; i++)
            {
                bool allZero = true;
                for (int j = 0; j < m; j++)
                    if (mat[i, j] != 0) allZero = false;

                if (!allZero) rank++;
                else if (mat[i, m] != 0)
                {
                    return new LinearSolution { HasNoSolution = true };
                }
            }

            int freeVars = m - rank;

            if (freeVars == 0)
            {
                try
                {
                    int[] x = backSubstitute(mat, pivotPos, m);
                    return new LinearSolution
                    {
                        HasUniqueSolution = true,
                        UniqueSolution = x
                    };
                }
                catch (Exception)
                {
                    // fallback to fraction solver
                    return SolveWithFractions(A);
                }
            }

            // ---------------------------
            //   Build parametric solution
            // ---------------------------
            int[] baseSol = new int[m];
            List<int[]> freeVecs = new List<int[]>();

            // Solve once with free vars zero → base solution
            baseSol = getSolutionForFreeValues(mat, pivotPos, m, new int[freeVars]);

            // Construct free variable direction vectors
            for (int k = 0; k < freeVars; k++)
            {
                int[] freeVal = new int[freeVars];
                freeVal[k] = 1;
                freeVecs.Add(getSolutionForFreeValues(mat, pivotPos, m, freeVal));
            }

            // ---------------------------
            //   Find minimal non-negative solution
            // ---------------------------
            int[] minimal = FindMinimalNonNegative(baseSol, freeVecs);

            return new LinearSolution
            {
                HasInfiniteSolutions = true,
                BaseSolution = baseSol,
                FreeVectors = freeVecs,
                MinimalNonNegativeSolution = minimal
            };
        }

        // Back substitution for unique solution
        private static int[] backSubstitute(int[,] mat, int[] pivotPos, int m)
        {
            int n = mat.GetLength(0);
            int[] x = new int[m];

            for (int i = m - 1; i >= 0; i--)
            {
                int row = Array.IndexOf(pivotPos, i);
                if (row == -1) { x[i] = 0; continue; }

                int sum = mat[row, m];
                for (int j = i + 1; j < m; j++)
                    sum -= mat[row, j] * x[j];

                int div = mat[row, i];
                if (sum % div != 0)
                    throw new Exception("Non-integer solution.");
                x[i] = sum / div;
            }
            return x;
        }

        // Solve for specific choices of free parameters
        private static int[] getSolutionForFreeValues(int[,] mat, int[] pivotPos, int m, int[] freeVal)
        {
            int[] x = new int[m];
            int fv = 0;
            for (int j = 0; j < m; j++)
            {
                if (Array.IndexOf(pivotPos, j) == -1)
                    x[j] = freeVal[fv++];
            }
            int n = mat.GetLength(0);
            for (int i = n - 1; i >= 0; i--)
            {
                int col = pivotPos[i];
                if (col == -1) continue;

                int sum = mat[i, m];
                for (int j = col + 1; j < m; j++)
                    sum -= mat[i, j] * x[j];

                int div = mat[i, col];
                if (sum % div != 0)
                    throw new Exception("Non-integer in param solution.");
                x[col] = sum / div;
            }
            return x;
        }

        // Search for minimal non-negative integer solution
        private static int[] FindMinimalNonNegative(int[] baseSol, List<int[]> freeVecs)
        {
            int k = freeVecs.Count;
            int m = baseSol.Length;
            int[] best = null;
            int RANGE = 50;  // adjustable search radius

            int[] t = new int[k];

            for (int i = -RANGE; i <= RANGE; i++)
                for (int j = -RANGE; j <= RANGE; j++)
                    for (int p = -RANGE; p <= RANGE; p++)
                    {
                        int[] x = new int[m];
                        for (int idx = 0; idx < m; idx++)
                        {
                            int v = baseSol[idx];
                            if (k >= 1) v += i * freeVecs[0][idx];
                            if (k >= 2) v += j * freeVecs[1][idx];
                            if (k >= 3) v += p * freeVecs[2][idx];
                            x[idx] = v;
                        }

                        bool ok = true;
                        for (int idx = 0; idx < m; idx++)
                            if (x[idx] < 0) { ok = false; break; }

                        if (!ok) continue;

                        if (best == null || LexLess(x, best))
                            best = (int[])x.Clone();
                    }

            return best;
        }

        private static bool LexLess(int[] a, int[] b)
        {
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i])
                    return a[i] < b[i];
            return false;
        }

        private static void swapRows(int[,] m, int r1, int r2)
        {
            int cols = m.GetLength(1);
            for (int c = 0; c < cols; c++)
            {
                int t = m[r1, c];
                m[r1, c] = m[r2, c];
                m[r2, c] = t;
            }
        }

        private static int Gcd(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            if (a == 0) return b;
            if (b == 0) return a;

            while (b != 0)
            {
                int t = a % b;
                a = b;
                b = t;
            }
            return a;
        }

        private static LinearSolution SolveWithFractions(int[,] A)
        {
            int n = A.GetLength(0);
            int m = A.GetLength(1) - 1;

            Fraction[,] mat = new Fraction[n, m + 1];
            for (int i = 0; i < n; i++)
                for (int j = 0; j <= m; j++)
                    mat[i, j] = Fraction.FromInt(A[i, j]);

            int[] pivotPos = new int[n];
            Array.Fill(pivotPos, -1);

            // Gaussian elimination (fraction-safe)
            for (int col = 0, row = 0; col < m && row < n; col++)
            {
                int sel = row;
                while (sel < n && mat[sel, col].Num == 0)
                    sel++;

                if (sel == n)
                    continue;

                SwapRows(mat, sel, row);
                pivotPos[row] = col;

                Fraction pivot = mat[row, col];
                for (int j = col; j <= m; j++)
                    mat[row, j] /= pivot;

                for (int i = row + 1; i < n; i++)
                {
                    if (mat[i, col].Num != 0)
                    {
                        Fraction f = mat[i, col];
                        for (int j = col; j <= m; j++)
                            mat[i, j] -= mat[row, j] * f;
                    }
                }
                row++;
            }

            // Back substitution
            Fraction[] x = new Fraction[m];
            for (int i = m - 1; i >= 0; i--)
            {
                int row = Array.IndexOf(pivotPos, i);
                if (row == -1) { x[i] = Fraction.FromInt(0); continue; }

                Fraction sum = mat[row, m];
                for (int j = i + 1; j < m; j++)
                    sum -= mat[row, j] * x[j];

                x[i] = sum;
            }

            // Check if integer solution exists
            bool allInt = true;
            int[] xi = new int[m];
            for (int i = 0; i < m; i++)
            {
                if (!x[i].IsInteger)
                    allInt = false;
                else
                    xi[i] = (int)x[i].Num;
            }

            return new LinearSolution
            {
                HasUniqueSolution = true,
                UniqueSolution = allInt ? xi : null
            };
        }
        private static void SwapRows(Fraction[,] m, int r1, int r2)
        {
            int cols = m.GetLength(1);
            for (int c = 0; c < cols; c++)
            {
                Fraction t = m[r1, c];
                m[r1, c] = m[r2, c];
                m[r2, c] = t;
            }
        }
    }
    struct Fraction
    {
        public BigInteger Num;
        public BigInteger Den;

        public Fraction(BigInteger n, BigInteger d)
        {
            if (d == 0) throw new DivideByZeroException();
            if (d < 0) { n = -n; d = -d; }

            var g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(n), d);
            Num = n / g;
            Den = d / g;
        }

        public static Fraction FromInt(int x) => new Fraction(x, 1);

        public static Fraction operator +(Fraction a, Fraction b)
            => new Fraction(a.Num * b.Den + b.Num * a.Den, a.Den * b.Den);

        public static Fraction operator -(Fraction a, Fraction b)
            => new Fraction(a.Num * b.Den - b.Num * a.Den, a.Den * b.Den);

        public static Fraction operator *(Fraction a, Fraction b)
            => new Fraction(a.Num * b.Num, a.Den * b.Den);

        public static Fraction operator /(Fraction a, Fraction b)
            => new Fraction(a.Num * b.Den, a.Den * b.Num);

        public bool IsInteger => Den == 1;
    }
}
