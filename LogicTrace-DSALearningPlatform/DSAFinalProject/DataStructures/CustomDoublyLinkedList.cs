using System;
using System.Collections.Generic;

namespace DSAFinalProject.DataStructures
{
    public class CustomDoublyLinkedList<T> where T : IComparable<T>
    {
        public class Node
        {
            public T Data { get; set; }
            public Node Next { get; set; }
            public Node Previous { get; set; }

            public Node(T data)
            {
                Data = data;
                Next = null;
                Previous = null;
            }
        }

        private Node head;
        private Node tail;
        private int count;

        public int Count => count;
        public bool IsEmpty => head == null;
        public Node Head => head;
        public Node Tail => tail;

        public void AddFirst(T value)
        {
            Node newNode = new Node(value);

            if (IsEmpty)
            {
                head = tail = newNode;
            }
            else
            {
                newNode.Next = head;
                head.Previous = newNode;
                head = newNode;
            }
            count++;
        }

        public void AddLast(T value)
        {
            Node newNode = new Node(value);

            if (IsEmpty)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
            count++;
        }

        public void Insert(int index, T value)
        {
            if (index < 0 || index > count)
                return;

            if (index == 0)
            {
                AddFirst(value);
                return;
            }

            if (index == count)
            {
                AddLast(value);
                return;
            }

            Node current;
            if (index < count / 2)
            {
                current = head;
                for (int i = 0; i < index; i++)
                    current = current.Next;
            }
            else
            {
                current = tail;
                for (int i = count - 1; i > index; i--)
                    current = current.Previous;
            }

            Node newNode = new Node(value);
            newNode.Next = current;
            newNode.Previous = current.Previous;
            current.Previous.Next = newNode;
            current.Previous = newNode;
            count++;
        }

        public T RemoveFirst()
        {
            if (IsEmpty)
                return default(T);

            T value = head.Data;
            head = head.Next;

            if (head != null)
                head.Previous = null;
            else
                tail = null;

            count--;
            return value;
        }

        public T RemoveLast()
        {
            if (IsEmpty)
                return default(T);

            T value = tail.Data;
            tail = tail.Previous;

            if (tail != null)
                tail.Next = null;
            else
                head = null;

            count--;
            return value;
        }

        public T RemoveAt(int index)
        {
            if (index < 0 || index >= count)
                return default(T);

            if (index == 0)
                return RemoveFirst();

            if (index == count - 1)
                return RemoveLast();

            Node current;
            if (index < count / 2)
            {
                current = head;
                for (int i = 0; i < index; i++)
                    current = current.Next;
            }
            else
            {
                current = tail;
                for (int i = count - 1; i > index; i--)
                    current = current.Previous;
            }

            T value = current.Data;
            current.Previous.Next = current.Next;
            current.Next.Previous = current.Previous;
            count--;

            return value;
        }

        public void Clear()
        {
            head = tail = null;
            count = 0;
        }

        public T[] ToArray()
        {
            T[] array = new T[count];
            Node current = head;
            int index = 0;

            while (current != null)
            {
                array[index++] = current.Data;
                current = current.Next;
            }

            return array;
        }

        public void Reverse()
        {
            if (count <= 1)
                return;

            Node current = head;
            Node temp = null;

            while (current != null)
            {
                temp = current.Previous;
                current.Previous = current.Next;
                current.Next = temp;
                current = current.Previous;
            }

            temp = head;
            head = tail;
            tail = temp;
        }

        public int Search(T value)
        {
            Node current = head;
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

        public T FindMinimum()
        {
            if (IsEmpty)
                return default(T);

            T min = head.Data;
            Node current = head.Next;

            while (current != null)
            {
                if (current.Data.CompareTo(min) < 0)
                    min = current.Data;
                current = current.Next;
            }

            return min;
        }

        public T FindMaximum()
        {
            if (IsEmpty)
                return default(T);

            T max = head.Data;
            Node current = head.Next;

            while (current != null)
            {
                if (current.Data.CompareTo(max) > 0)
                    max = current.Data;
                current = current.Next;
            }

            return max;
        }

        public void SortAscending()
        {
            if (count <= 1)
                return;

            bool swapped;
            do
            {
                swapped = false;
                Node current = head;

                while (current != null && current.Next != null)
                {
                    if (current.Data.CompareTo(current.Next.Data) > 0)
                    {
                        T temp = current.Data;
                        current.Data = current.Next.Data;
                        current.Next.Data = temp;
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        public void InsertAtPosition(int position, T value)
        {
            Insert(position, value);
        }

        public T RemoveAtPosition(int position)
        {
            return RemoveAt(position);
        }
        public T GetValueAtPosition(int position)
        {
            if (position < 0 || position >= this.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(position), "Position is out of range");
            }

            var current = this.Head;
            int currentPosition = 0;

            while (current != null && currentPosition < position)
            {
                current = current.Next;
                currentPosition++;
            }

            if (current == null)
            {
                throw new ArgumentOutOfRangeException(nameof(position), "Position is out of range");
            }

            return current.Data;
        }
    }
}