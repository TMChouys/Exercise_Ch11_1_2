using System;

public class MyMath
{
    static public int Square(int value)//類別方法:計算平方
    {
        return value * value;
    }
    static public double Square(double value)
    {
        return value * value;
    }
    static public int Plus(int a, int b)//類別方法:參數相加
    {
        return a + b;
    }
    static public int Plus(int a, int b, int c)
    {
        return a + b + c;
    }
}

