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
            Vec3 n = Vec3.Cross(vertices[Indices[i]] - a, vertices[Indices[i + 1]] - a);
            if (n.Length > 1e-12)
            {
                Normal = n.Normalized();
                break;
            }
        }
    }

    public void TransformNormal(Matrix4 matrix) { 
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
        Vec3[] points = Vertices.Select(matrix.Transform).ToArray();
        if (points.Any(p => !p.IsFinite || Math.Max(Math.Abs(p.X), Math.Max(Math.Abs(p.Y), Math.Abs(p.Z))) > 1e6))
            throw new ArgumentException("Слишком большие координаты модели (предел 10⁶).");
        for (int i = 0; i < points.Length; i++)
            Vertices[i] = points[i];

        //Обновить нормали при помощи матриц
        Matrix4 m = Matrix4.Inverse(Matrix4.Transpose(matrix));
        foreach (Face face in Faces) {            
            face.TransformNormal(m);
        }
    }

    // Дополнение 9-й лабораторной; Mesh.Transform выше перенесён из 8-й без изменений.
    public void TransformVertexNormals(Matrix4 matrix)
    {
        Matrix4 m = Matrix4.Inverse(Matrix4.Transpose(matrix));
        for (int i = 0; i < Normals.Length; i++)
            Normals[i] = m.TransformDirection(Normals[i]).Normalized();
    }
}
