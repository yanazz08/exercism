using System;

public class SpiralMatrix
{
    public static int[,] GetMatrix(int size)
    {
        int[,] matrix = new int[size, size];
        
        int top = 0;
        int bottom = size - 1;
        int left = 0;
        int right = size - 1;
        
        int num = 1;
        int total = size * size;

        while (num <= total)
        {
            // Рух вправо по верхньому рядку
            for (int i = left; i <= right && num <= total; i++)
            {
                matrix[top, i] = num++;
            }
            top++;

            // Рух вниз по правому стовпцю
            for (int i = top; i <= bottom && num <= total; i++)
            {
                matrix[i, right] = num++;
            }
            right--;

            // Рух вліво по нижньому рядку
            for (int i = right; i >= left && num <= total; i--)
            {
                matrix[bottom, i] = num++;
            }
            bottom--;

            // Рух вгору по лівому стовпцю
            for (int i = bottom; i >= top && num <= total; i--)
            {
                matrix[i, left] = num++;
            }
            left++;
        }

        return matrix;
    }
}