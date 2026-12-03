using System;
class Stack
{

    char[] stck; // массив, содержащий стек
    int tos; // индекс вершины стека
             
    public Stack(int size)
    {
        stck = new char[size]; // распределить память для стека
        tos = 0;
    }
    // Поместить символы в стек.
    public void Push(char ch)
    {
        if (tos == stck.Length)
        {
            Console.WriteLine(" - STACK IS FULL");
            return;
        }
        stck[tos] = ch;
        tos++;
    }
    // Извлечь символ из стека.
    public char Pop()
    {
        if (tos == 0)
        {
            Console.WriteLine(" - STACK NULL");
            return (char)0;
        }
        tos--;
        return stck[tos];
    }
    // Возвратить значение true, если стек заполнен.
    public bool IsFull()
    {
        return tos == stck.Length;
    }
    // Возвратить значение true, если стек пуст.
    public bool IsEmpty()
    {
        return tos == 0;
    }
    // Возвратить общую емкость стека.
    public int Capacity()
    {
        return stck.Length;
    }
    // Возвратить количество объектов, находящихся в данный момент в стеке.
    public int GetNum()
    {
        return tos;
    }
}
class StackDemo
{
    static void Main()
    {
        Stack stack = new Stack(10);

        char ch;
        int i;
        // Поместить ряд символов в стек stk1.
        Console.WriteLine("Put Numbers 1-9 in STACK");
        for (i = 0; !stack.IsFull(); i++)
            stack.Push((char)('1' + i));
        if (stack.IsFull()) Console.WriteLine("STACK FULL");
        // Вывести содержимое стека stk1.
        Console.Write("STACK CONTENTS");
        while (!stack.IsEmpty())
        {
            ch = stack.Pop();
            Console.Write(ch);
        }
        Console.WriteLine();
        if (stack.IsEmpty()) Console.WriteLine("STACK NULL\n");
        
    }
}
