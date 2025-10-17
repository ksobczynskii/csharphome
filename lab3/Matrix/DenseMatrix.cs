using Matrices.Matrix;
using System.Text;
public class DenseMatrix: Matrix
{
    private List<List<float>> elems = new List<List<float>>();

    public DenseMatrix(int rows, int columns) : base(rows, columns)
    {
        for (int i = 0; i < rows; i++)
        {
            List<float> l = new List<float>(columns);
            for (int j = 0; j < columns; j++)
            {
                l.Add(0);
            }
            elems.Add(l);
        }
    }
    
    public override float this[int row, int col]
    {
        get => elems[row][col];
        set
        {
            if (value.GetType() != typeof(float))
            {
                throw new ArgumentException("Value assigned to Matrix should be float");
            }
            elems[row][col] = value;
        }
    }

    public override string ToString()
    {
        StringBuilder s = new StringBuilder();
        foreach (List<float> list in elems)
        {
            foreach (float f in list)
            {
                s.Append(f.ToString());
                s.Append(" ");
            }

            s.Append("\n");
        }
        return s.ToString();
    }

    public override void Identity()
    {
        if (Rows != Columns)
        {
            throw new InvalidOperationException();
        }
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                if (i == j)
                {
                    elems[i][j] = 1;
                }
                else
                {
                    elems[i][j] = 0;
                }
            }
        }
    }

    public override Matrix Transpose()
    {
        DenseMatrix toRet = new DenseMatrix(Columns, Rows);
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Rows; j++)
            {
                toRet[j, i] = elems[i][j];
            }
        }
        return toRet;
    }

    public override float Norm()
    {
        float sum = 0;
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                sum += (elems[i][j] * elems[i][j]);
            }
        }

        return (float)Math.Sqrt(sum);
    }

    protected override Matrix GetInstance(int rows, int cols)
    {
        return new DenseMatrix(rows, cols);
    }
    
    
}