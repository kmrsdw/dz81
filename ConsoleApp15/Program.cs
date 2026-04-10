using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Задание 1
        Matrix m1 = new Matrix(2, 2);
        Matrix m2 = new Matrix(2, 2);

        m1.Input();
        m2.Input();

        Matrix sum = m1 + m2;
        Matrix sub = m1 - m2;
        Matrix mul = m1 * m2;
        Matrix mulNum = m1 * 2;

        sum.Print();
        sub.Print();
        mul.Print();
        mulNum.Print();

        Console.WriteLine(m1 == m2);

        // Задание 2
        BookList list = new BookList();

        list.Add("Book1");
        list.Add("Book2");

        list.Print();

        Console.WriteLine(list.Contains("Book1"));

        list.Remove("Book1");

        list.Print();
    }
}

// Задание 1
class Matrix
{
    private int[,] data;

    public int Rows { get; set; }
    public int Cols { get; set; }

    public Matrix(int r, int c)
    {
        Rows = r;
        Cols = c;
        data = new int[r, c];
    }

    public int this[int i, int j]
    {
        get { return data[i, j]; }
        set { data[i, j] = value; }
    }

    public void Input()
    {
        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Cols; j++)
                data[i, j] = int.Parse(Console.ReadLine());
    }

    public void Print()
    {
        Console.WriteLine();
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Cols; j++)
                Console.Write(data[i, j] + " ");
            Console.WriteLine();
        }
    }

    public int Max()
    {
        int max = data[0, 0];
        foreach (int x in data)
            if (x > max) max = x;
        return max;
    }

    public int Min()
    {
        int min = data[0, 0];
        foreach (int x in data)
            if (x < min) min = x;
        return min;
    }

    public static Matrix operator +(Matrix a, Matrix b)
    {
        Matrix res = new Matrix(a.Rows, a.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                res[i, j] = a[i, j] + b[i, j];
        return res;
    }

    public static Matrix operator -(Matrix a, Matrix b)
    {
        Matrix res = new Matrix(a.Rows, a.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                res[i, j] = a[i, j] - b[i, j];
        return res;
    }

    public static Matrix operator *(Matrix a, Matrix b)
    {
        Matrix res = new Matrix(a.Rows, b.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < b.Cols; j++)
                for (int k = 0; k < a.Cols; k++)
                    res[i, j] += a[i, k] * b[k, j];
        return res;
    }

    public static Matrix operator *(Matrix a, int num)
    {
        Matrix res = new Matrix(a.Rows, a.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                res[i, j] = a[i, j] * num;
        return res;
    }

    public static bool operator ==(Matrix a, Matrix b)
    {
        if (a.Rows != b.Rows || a.Cols != b.Cols) return false;

        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                if (a[i, j] != b[i, j]) return false;

        return true;
    }

    public static bool operator !=(Matrix a, Matrix b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        Matrix b = obj as Matrix;
        if (b == null) return false;
        return this == b;
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}

// Задание 2
class BookList
{
    private List<string> books = new List<string>();

    public string this[int index]
    {
        get { return books[index]; }
        set { books[index] = value; }
    }

    public void Add(string book)
    {
        books.Add(book);
    }

    public void Remove(string book)
    {
        books.Remove(book);
    }

    public bool Contains(string book)
    {
        return books.Contains(book);
    }

    public void Print()
    {
        Console.WriteLine("Список книг:");
        foreach (var b in books)
            Console.WriteLine(b);
    }

    public static BookList operator +(BookList list, string book)
    {
        list.Add(book);
        return list;
    }

    public static BookList operator -(BookList list, string book)
    {
        list.Remove(book);
        return list;
    }
}