using System;
using System.Collections.Generic;

namespace DSAFinalProject.DataStructures
{
    public class CustomStack<T>
    {
        private class Node
        {
            public T Data { get; set; }
            public Node Next { get; set; }

            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node top;
        private int count;

        public int Count => count;
        public bool IsEmpty => top == null;

        public void Push(T value)
        {
            Node newNode = new Node(value);
            newNode.Next = top;
            top = newNode;
            count++;
        }

        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty");

            T value = top.Data;
            top = top.Next;
            count--;
            return value;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty");

            return top.Data;
        }

        public void Clear()
        {
            top = null;
            count = 0;
        }

        public bool Contains(T value)
        {
            Node current = top;
            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Data, value))
                    return true;
                current = current.Next;
            }
            return false;
        }

        public T[] ToArray()
        {
            T[] array = new T[count];
            Node current = top;
            int index = 0;

            while (current != null)
            {
                array[index++] = current.Data;
                current = current.Next;
            }

            return array;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException();

            Node current = top;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }

            return current.Data;
        }

        public int IndexOf(T value)
        {
            Node current = top;
            int index = 0;

            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Data, value))
                    return index;
                current = current.Next;
                index++;
            }

            return -1;
        }

        public void SortAscending()
        {
            if (count < 2) return;

            T[] array = ToArray();
            Array.Sort(array);

            Clear();
            for (int i = array.Length - 1; i >= 0; i--)
            {
                Push(array[i]);
            }
        }

        public void SortDescending()
        {
            if (count < 2) return;

            T[] array = ToArray();
            Array.Sort(array);
            Array.Reverse(array);

            Clear();
            for (int i = array.Length - 1; i >= 0; i--)
            {
                Push(array[i]);
            }
        }

        public void Reverse()
        {
            if (count < 2) return;

            CustomStack<T> tempStack = new CustomStack<T>();
            Node current = top;

            while (current != null)
            {
                tempStack.Push(current.Data);
                current = current.Next;
            }

            top = tempStack.top;
        }

        public T FindMin()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty");

            Node current = top;
            T min = current.Data;
            current = current.Next;

            while (current != null)
            {
                if (Comparer<T>.Default.Compare(current.Data, min) < 0)
                    min = current.Data;
                current = current.Next;
            }

            return min;
        }

        public T FindMax()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty");

            Node current = top;
            T max = current.Data;
            current = current.Next;

            while (current != null)
            {
                if (Comparer<T>.Default.Compare(current.Data, max) > 0)
                    max = current.Data;
                current = current.Next;
            }

            return max;
        }
    }
}