using System.Text;
using Matrices.Matrix;

public class SparseMatrix : Matrix
{
    private Dictionary<(int,int),float> dict = new Dictionary<(int,int), float>();

    public SparseMatrix(int rows, int cols) : base(rows, cols)
    {
    }

    public override string ToString()
    {
        StringBuilder s = new StringBuilder();
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                if (dict.ContainsKey((i, j)))
                {
                    s.Append(dict[(i, j)]);
                    s.Append(" ");
                }
                else
                {
                    s.Append("0 ");
                }
            }

            s.Append("\n");
        }
        return s.ToString();
    }

    public override float this[int row, int col]
    {
        get
        {
            if (dict.ContainsKey((row,col)))
            {
                return dict[(row, col)];
            }
            else
            {
                return 0;
            }
        }
        set
        {
            if (value.GetType() != typeof(float))
            {
                throw new ArgumentException("Value assigned to Matrix should be float");
            }
            if (dict.ContainsKey((row,col)))
            {
                dict[(row,col)] = value;
            }
            else
            {
                if (value == 0)
                {
                    return;
                }
                else
                {
                    dict.Add((row,col),value);
                }
            }
        }
    }

    public override void Identity()
    {
        foreach(var item in dict)
        {
            if (item.Key.Item1 == item.Key.Item2)
            {
                this[item.Key.Item1, item.Key.Item2] = 1;
            }
            else
            {
                this[item.Key.Item1, item.Key.Item2] = 0;
            }
        }

        for (int i = 0; i < Rows; i++)
        {
            if (!dict.ContainsKey((i, i)))
            {
                dict.Add((i,i),1);
            }
        }
    }

    public override Matrix Transpose()
    {
        SparseMatrix toRet = new SparseMatrix(Columns,Rows);
        foreach (var item in dict)
        {
            toRet[item.Key.Item2, item.Key.Item1] = item.Value;
        }

        return toRet;
    }

    public override float Norm()
    {
        double sum = 0;
        foreach ( var item in dict)
        {
            sum += item.Value * item.Value;
        }

        return (float)Math.Sqrt(sum);
    }
    protected override Matrix GetInstance(int rows, int cols)
    {
        return new SparseMatrix(rows, cols);
    }
}