using System;
using System.Collections.Generic;

namespace DSAFinalProject.DataStructures
{
    public class CustomLinkedList<T>
    {
        public class Node
        {
            public T Data { get; set; }
            public Node Next { get; set; }

            public Node(T data)
            {
                Data = data;
                Next = null;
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

            Node current = head;
            for (int i = 0; i < index - 1; i++)
                current = current.Next;

            Node newNode = new Node(value);
            newNode.Next = current.Next;
            current.Next = newNode;
            count++;
        }

        public T RemoveFirst()
        {
            if (IsEmpty)
                return default(T);

            T value = head.Data;
            head = head.Next;

            if (head == null)
                tail = null;

            count--;
            return value;
        }

        public T RemoveLast()
        {
            if (IsEmpty)
                return default(T);

            T value = tail.Data;

            if (head == tail)
            {
                head = tail = null;
            }
            else
            {
                Node current = head;
                while (current.Next != tail)
                    current = current.Next;

                current.Next = null;
                tail = current;
            }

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

            Node current = head;
            for (int i = 0; i < index - 1; i++)
                current = current.Next;

            T value = current.Next.Data;
            current.Next = current.Next.Next;
            count--;

            return value;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
                return default(T);

            Node current = head;
            for (int i = 0; i < index; i++)
                current = current.Next;

            return current.Data;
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

            Node prev = null;
            Node current = head;
            Node next = null;

            tail = head;

            while (current != null)
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            }

            head = prev;
        }

        public T FindMiddle()
        {
            if (IsEmpty)
                return default(T);

            Node slow = head;
            Node fast = head;

            while (fast != null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;
            }

            return slow.Data;
        }

        public bool Set(int index, T value)
        {
            if (index < 0 || index >= count)
                return false;

            Node current = head;

            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }

            current.Data = value;
            return true;
        }
    }
}