using System;

class transpose
{
    public void Matrix()
    {
        Console.WriteLine("Enter matrix rows:");
        int rows = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter matrix columns:");
        int cols = int.Parse(Console.ReadLine());

        int[,] matrix = new int[rows, cols];

        Console.WriteLine("Enter matrix elements row by row (comma separated):");
        for (int i = 0; i < rows; i++)
        {
            int[] row = Array.ConvertAll(Console.ReadLine().Split(','), int.Parse);
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = row[j];
            }
        }

        Console.WriteLine("Transpose matrix:");
        for (int j = 0; j < cols; j++)
        {
            for (int i = 0; i < rows; i++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}