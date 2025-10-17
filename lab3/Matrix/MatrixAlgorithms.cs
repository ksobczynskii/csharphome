namespace Matrices.Matrix;

public class MatrixAlgorithms
{
    
    
    public static Matrix PseudoInverse(Matrix A)
    {
        int MAX_ITER = 1000;
        float eps = 1.0E-7f;
        Matrix I = new SparseMatrix(A.Rows, A.Columns);
        I.Identity();
        if (A.Rows != A.Columns)
        {
            throw new ArgumentException("Matrix not square");
        }

        float alpha = 1 / ((A.Norm()) * A.Norm());
        Matrix A1 = alpha * A.Transpose();
        int i = 1;
        Matrix A2 = A1 * 0;
        while (i <= MAX_ITER)
        {
            A2 = A1 + (A1 * (I - (A * A1)));
            if ((A2-A1).Norm() < eps)
            {
                break;
            }
            
            
            A1 = A2;
            i++;
        }
        return A2;
    }
}