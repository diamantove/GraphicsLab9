namespace Lab9.Core;

public sealed class Matrix4
{
    private readonly double[,] m;
    public double this[int row, int column] => m[row, column];

    public Matrix4(double[,] values)
    {
        if (values.GetLength(0) != 4 || values.GetLength(1) != 4)
            throw new ArgumentException("Нужна матрица 4 × 4.");

        m = (double[,])values.Clone();
    }

    public static Matrix4 operator *(Matrix4 a, Matrix4 b)
    {
        var result = new double[4, 4];
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 4; j++)
                for (int k = 0; k < 4; k++)
                    result[i, j] += a.m[i, k] * b.m[k, j];

        return new Matrix4(result);
    }

    public Vec3 Transform(Vec3 p) => new(
        m[0, 0] * p.X + m[0, 1] * p.Y + m[0, 2] * p.Z + m[0, 3],
        m[1, 0] * p.X + m[1, 1] * p.Y + m[1, 2] * p.Z + m[1, 3],
        m[2, 0] * p.X + m[2, 1] * p.Y + m[2, 2] * p.Z + m[2, 3]);

    public Vec3 TransformDirection(Vec3 v) => new(
        m[0, 0] * v.X + m[0, 1] * v.Y + m[0, 2] * v.Z,
        m[1, 0] * v.X + m[1, 1] * v.Y + m[1, 2] * v.Z,
        m[2, 0] * v.X + m[2, 1] * v.Y + m[2, 2] * v.Z);

    public static Matrix4 Transpose(Matrix4 matrix)
    {
        var result = new double[4, 4];
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 4; j++)
                result[i, j] = matrix[j, i];

        return new Matrix4(result);
    }

    // Как в лабораторной 8: метод Гаусса — Жордана с выбором ведущей строки.
    public static Matrix4 Inverse(Matrix4 matrix)
    {
        const int n = 4;
        const double epsilon = 1e-12;
        var a = new double[n, 2 * n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                a[i, j] = matrix[i, j];
            a[i, n + i] = 1;
        }

        for (int i = 0; i < n; i++)
        {
            int pivotRow = i;
            for (int j = i + 1; j < n; j++)
                if (Math.Abs(a[j, i]) > Math.Abs(a[pivotRow, i]))
                    pivotRow = j;

            if (Math.Abs(a[pivotRow, i]) < epsilon)
                throw new InvalidOperationException("Матрица необратима.");

            if (pivotRow != i)
                for (int j = 0; j < 2 * n; j++)
                    (a[i, j], a[pivotRow, j]) = (a[pivotRow, j], a[i, j]);

            double pivot = a[i, i];
            for (int j = 0; j < 2 * n; j++)
                a[i, j] /= pivot;

            for (int k = 0; k < n; k++)
            {
                if (k == i)
                    continue;

                double factor = a[k, i];
                for (int j = 0; j < 2 * n; j++)
                    a[k, j] -= factor * a[i, j];
            }
        }

        var result = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                result[i, j] = a[i, n + j];

        return new Matrix4(result);
    }

    public static Matrix4 Translation(double x, double y, double z) => new(new double[,]
    {
        { 1, 0, 0, x }, { 0, 1, 0, y }, { 0, 0, 1, z }, { 0, 0, 0, 1 }
    });

    public static Matrix4 Scaling(double x, double y, double z) => new(new double[,]
    {
        { x, 0, 0, 0 }, { 0, y, 0, 0 }, { 0, 0, z, 0 }, { 0, 0, 0, 1 }
    });

    public static Matrix4 Rotation(int axis, double degrees)
    {
        double angle = degrees * Math.PI / 180;
        double c = Math.Cos(angle);
        double s = Math.Sin(angle);
        return axis switch
        {
            0 => new(new double[,] { { 1, 0, 0, 0 }, { 0, c, -s, 0 }, { 0, s, c, 0 }, { 0, 0, 0, 1 } }),
            1 => new(new double[,] { { c, 0, s, 0 }, { 0, 1, 0, 0 }, { -s, 0, c, 0 }, { 0, 0, 0, 1 } }),
            2 => new(new double[,] { { c, -s, 0, 0 }, { s, c, 0, 0 }, { 0, 0, 1, 0 }, { 0, 0, 0, 1 } }),
            _ => throw new ArgumentException("Выберите ось X, Y или Z.")
        };
    }
}
