using System;
using System.Collections.Generic;

namespace DSAFinalProject.UI
{
    public class AdminNavigationStack<T>
    {
        private Stack<T> stack = new Stack<T>();

        public int Count => stack.Count;

        public void Push(T item)
        {
            stack.Push(item);
        }

        public T Pop()
        {
            return stack.Pop();
        }

        public T Peek()
        {
            return stack.Peek();
        }

        public void Clear()
        {
            stack.Clear();
        }
    }
}