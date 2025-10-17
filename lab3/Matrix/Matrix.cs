namespace Matrices.Matrix;
using System.Text;
public abstract class Matrix
{
    public int Rows { get; set; }
    public int Columns { get; set; }
    public Matrix(int rows=0, int columns=0)
    {
        Rows = rows;
        Columns = columns;
    }
    public abstract float this[int row, int col]
    {
        get;
        set;
    }

    public override string ToString()
    {
        StringBuilder s = new StringBuilder();

        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                s.Append(this[i, j].ToString());
                s.Append(" ");
            }
            s.Append("\n");
        }

        return s.ToString();
    }

    public abstract void Identity();
    public abstract Matrix Transpose();
    public abstract float Norm();

    protected abstract Matrix GetInstance(int rows, int cols);

    public static Matrix operator +(Matrix left, Matrix right)
    {
        
        if (left.Columns != right.Columns || left.Rows != right.Rows)
        {
            throw new ArgumentException("Wrong Matrix sizes");
        }

        Matrix m = left.GetInstance(left.Rows, left.Columns);
        for (int i = 0; i < left.Rows; i++)
        {
            for (int j = 0; j < left.Columns; j++)
            {
                m[i,j] = left[i, j] + right[i, j];
            }
        }
        return m;
    }
    
    public static Matrix operator -(Matrix left, Matrix right)
    {
        if (left.Columns != right.Columns || left.Rows != right.Rows)
        {
            throw new ArgumentException("Wrong Matrix sizes");
        }
        
        Matrix m = left.GetInstance(left.Rows, left.Columns);
        for (int i = 0; i < left.Rows; i++)
        {
            for (int j = 0; j < left.Columns; j++)
            {
                m[i,j] = left[i, j] - right[i, j];
            }
        }
        return m;
    }

    public static Matrix operator *(Matrix left, Matrix right)
    {
        if (left.Columns != right.Rows)
        {
            throw new ArgumentException("Wrong Matrix sizes");
        }

        Matrix m = left.GetInstance(left.Rows, right.Columns);
        for (int i = 0; i < left.Rows; i++)
        {
            for (int j = 0; j < right.Columns; j++)
            {
                float temp = 0;
                for (int k = 0; k < right.Rows; k++)
                {
                    temp = temp + (left[i, k] * right[k, j]);
                }

                m[i, j] = temp;
            }
        }

        return m;

    }

    public static Matrix operator *(Matrix left, float scalar)
    {
        Matrix m = left.GetInstance(left.Rows, left.Columns);
        for (int i = 0; i < left.Rows; i++)
        {
            for (int j = 0; j < left.Columns; j++)
            {
                m[i, j] = left[i, j] * scalar;
            }
        }
        return m;
    }
    
    public static Matrix operator *(float scalar, Matrix right)
    {
        Matrix m = right.GetInstance(right.Rows, right.Columns);
        for (int i = 0; i < right.Rows; i++)
        {
            for (int j = 0; j < right.Columns; j++)
            {
                m[i, j] = right[i, j] * scalar;
            }
        }
        return m;
    }

}