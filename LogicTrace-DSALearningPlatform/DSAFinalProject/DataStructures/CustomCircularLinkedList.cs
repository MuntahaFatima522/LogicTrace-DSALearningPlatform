using System;
using System.Collections.Generic;
using System.Drawing;

namespace DSAFinalProject.DataStructures
{
    public class CustomCircularLinkedList<T>
    {
        public class Node
        {
            public T Data { get; set; }
            public Node Next { get; set; }
            public int Id { get; set; }
            public Point Position { get; set; }

            public Node(T data, int id)
            {
                Data = data;
                Next = null;
                Id = id;
                Position = Point.Empty;
            }
        }

        public Node Head { get; private set; }
        public Node Tail { get; private set; }
        public int Count { get; private set; }
        private List<Node> nodes;
        private int nextNodeId = 1;

        public CustomCircularLinkedList()
        {
            nodes = new List<Node>();
        }

        public List<Node> GetNodes()
        {
            var nodeList = new List<Node>();
            if (Head == null) return nodeList;

            var current = Head;
            do
            {
                nodeList.Add(current);
                current = current.Next;
            } while (current != Head && current != null);

            return nodeList;
        }

        public Node Add(T value)
        {
            Node newNode = new Node(value, nextNodeId++);

            if (Head == null)
            {
                Head = Tail = newNode;
                newNode.Next = newNode;
            }
            else
            {
                newNode.Next = Head;
                Tail.Next = newNode;
                Tail = newNode;
            }

            nodes.Add(newNode);
            Count++;
            return newNode;
        }

        public Node AddAtBeginning(T value)
        {
            Node newNode = new Node(value, nextNodeId++);

            if (Head == null)
            {
                Head = Tail = newNode;
                newNode.Next = newNode;
            }
            else
            {
                newNode.Next = Head;
                Head = newNode;
                Tail.Next = Head;
            }

            nodes.Insert(0, newNode);
            Count++;
            return newNode;
        }

        public Node AddAtEnd(T value)
        {
            return Add(value);
        }

        public Node InsertAtPosition(T value, int position)
        {
            if (position < 1) position = 1;
            if (position > Count + 1) position = Count + 1;

            if (position == 1)
                return AddAtBeginning(value);

            if (position == Count + 1)
                return AddAtEnd(value);

            Node newNode = new Node(value, nextNodeId++);
            Node current = Head;
            int currentPosition = 1;

            while (currentPosition < position - 1)
            {
                current = current.Next;
                currentPosition++;
            }

            newNode.Next = current.Next;
            current.Next = newNode;

            nodes.Insert(position - 1, newNode);
            Count++;
            return newNode;
        }

        public bool RemoveHead()
        {
            if (Head == null) return false;

            if (Head == Tail) 
            {
                Head = Tail = null;
                nodes.Clear();
            }
            else
            {
                Head = Head.Next;
                Tail.Next = Head;
                nodes.RemoveAt(0);
            }

            Count--;
            return true;
        }

        public bool RemoveTail()
        {
            if (Tail == null) return false;

            if (Head == Tail) 
            {
                Head = Tail = null;
                nodes.Clear();
            }
            else
            {
                Node current = Head;
                while (current.Next != Tail)
                {
                    current = current.Next;
                }
                current.Next = Head; 
                Tail = current;
                nodes.RemoveAt(nodes.Count - 1);
            }

            Count--;
            return true;
        }

        public bool RemoveAtPosition(int position)
        {
            if (position < 1 || position > Count) return false;

            if (position == 1)
                return RemoveHead();

            if (position == Count)
                return RemoveTail();

            Node current = Head;
            int currentPosition = 1;

            while (currentPosition < position - 1)
            {
                current = current.Next;
                currentPosition++;
            }

            current.Next = current.Next.Next;

            if (position - 1 < nodes.Count)
                nodes.RemoveAt(position - 1);

            Count--;
            return true;
        }

        
        public Node Search(T value)
        {
            if (Head == null) return null;

            Node current = Head;
            do
            {
                if (current.Data.Equals(value))
                    return current;
                current = current.Next;
            } while (current != Head);

            return null;
        }

        public int FindPosition(T value)
        {
            if (Head == null) return -1;

            Node current = Head;
            int position = 1;
            do
            {
                if (current.Data.Equals(value))
                    return position;
                current = current.Next;
                position++;
            } while (current != Head);

            return -1;
        }

        public void Reverse()
        {
            if (Count <= 1) return;

            Node prev = Tail;
            Node current = Head;
            Node next = null;

            do
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            } while (current != Head);

            Head = prev;
            Tail = current;

            nodes = GetNodes();
        }

        public void Clear()
        {
            Head = Tail = null;
            nodes.Clear();
            Count = 0;
            nextNodeId = 1;
        }

        
        public List<T> ToList()
        {
            List<T> result = new List<T>();
            if (Count == 0) return result;

            var current = Head;
            do
            {
                result.Add(current.Data);
                current = current.Next;
            } while (current != Head);

            return result;
        }

        public T GetHeadValue()
        {
            return Head != null ? Head.Data : default(T);
        }

        public T GetTailValue()
        {
            return Tail != null ? Tail.Data : default(T);
        }
     
    }
}