using System;
using System.Collections.Generic;

namespace DSAFinalProject.DataStructures
{
    public class CustomQueue<T>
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

        private Node front;
        private Node rear;
        private int count;
        private int capacity;

        public int Count => count;
        public int Capacity => capacity;
        public bool IsEmpty => front == null;
        public bool IsFull => count >= capacity;

        public CustomQueue() : this(int.MaxValue) { }

        public CustomQueue(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than 0");

            this.capacity = capacity;
            front = null;
            rear = null;
            count = 0;
        }

        public void Enqueue(T value)
        {
            if (IsFull)
                throw new InvalidOperationException("Queue is full");

            Node newNode = new Node(value);

            if (rear == null)
            {
                front = rear = newNode;
            }
            else
            {
                rear.Next = newNode;
                rear = newNode;
            }
            count++;
        }

        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty");

            T value = front.Data;
            front = front.Next;

            if (front == null)
                rear = null;

            count--;
            return value;
        }
        public T Peek()
        {
            if (IsEmpty)
                return default(T);

            return front.Data;
        }
        public T PeekFront()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty");

            return front.Data;
        }

        public T PeekRear()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty");

            return rear.Data;
        }

        public void Clear()
        {
            front = rear = null;
            count = 0;
        }

        public bool Contains(T value)
        {
            Node current = front;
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
            Node current = front;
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

            Node current = front;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }

            return current.Data;
        }


        public void SortAscending()
        {
            if (count < 2) return;

            T[] array = ToArray();
            Array.Sort(array);

            Clear();
            foreach (T item in array)
            {
                Enqueue(item);
            }
        }

        public void SortDescending()
        {
            if (count < 2) return;

            T[] array = ToArray();
            Array.Sort(array);
            Array.Reverse(array);

            Clear();
            foreach (T item in array)
            {
                Enqueue(item);
            }
        }

        public void Reverse()
        {
            if (count < 2) return;

            Stack<T> stack = new Stack<T>();
            Node current = front;

            while (current != null)
            {
                stack.Push(current.Data);
                current = current.Next;
            }

            Clear();
            foreach (T item in stack)
            {
                Enqueue(item);
            }
        }

        public T FindMin()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty");

            Node current = front;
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
                throw new InvalidOperationException("Queue is empty");

            Node current = front;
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