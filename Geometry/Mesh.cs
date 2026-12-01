using Lab9.Core;

namespace Lab9.Geometry;

public sealed record Face(int[] Indices, Vec3[] UV)
{
    public Vec3 Normal { get; private set; }

    public void CreateNormal(IReadOnlyList<Vec3> vertices)
    {
        Vec3 a = vertices[Indices[0]];
        Normal = new Vec3();
        for (int i = 1; i < Indices.Length - 1; i++)
        {
            Vec3 normal = Vec3.Cross(vertices[Indices[i]] - a, vertices[Indices[i + 1]] - a);
            if (normal.Length > 1e-12)
            {
                Normal = normal.Normalized();
                break;
            }
        }
    }

    // Принимает уже готовую обратную транспонированную матрицу.
    public void TransformNormal(Matrix4 matrix)
    {
        Normal = matrix.TransformDirection(Normal).Normalized();
    }
}

public sealed class Mesh
{
    public Vec3[] Vertices { get; }
    public Face[] Faces { get; }
    public Vec3[] Normals { get; }

    public Mesh(Vec3[] vertices, Face[] faces)
    {
        Vertices = vertices;
        Faces = faces;
        Normals = new Vec3[vertices.Length];

        foreach (Face face in faces)
        {
            int[] indices = face.Indices;
            face.CreateNormal(vertices);

            foreach (int index in indices)
                Normals[index] += face.Normal;
        }

        for (int i = 0; i < Normals.Length; i++)
            Normals[i] = Normals[i].Normalized();
    }

    public void Transform(Matrix4 matrix)
    {
        // Нормали преобразуются тем же способом, что и в лабораторной 8.
        Matrix4 normalMatrix = Matrix4.Inverse(Matrix4.Transpose(matrix));
        for (int i = 0; i < Vertices.Length; i++)
            Vertices[i] = matrix.Transform(Vertices[i]);

        foreach (Face face in Faces)
            face.TransformNormal(normalMatrix);

        // Дополнение лабораторной 9: преобразование сглаженных нормалей вершин.
        for (int i = 0; i < Normals.Length; i++)
            Normals[i] = normalMatrix.TransformDirection(Normals[i]).Normalized();
    }
}
