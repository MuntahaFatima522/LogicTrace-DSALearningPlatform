using System;
using System.Collections.Generic;

namespace DSAFinalProject.DataStructures
{
    public class CustomHeap<T> where T : IComparable<T>
    {
        private List<T> heap;
        private bool isMinHeap;

        public int Count => heap.Count;
        public bool IsEmpty => heap.Count == 0;

        public CustomHeap(bool minHeap = true)
        {
            heap = new List<T>();
            isMinHeap = minHeap;
        }

        public void Insert(T value)
        {
            heap.Add(value);
            HeapifyUp(heap.Count - 1);
        }

        public T Extract()
        {
            if (IsEmpty)
                return default(T);

            T root = heap[0];
            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);

            if (!IsEmpty)
                HeapifyDown(0);

            return root;
        }

        public T Peek()
        {
            if (IsEmpty)
                return default(T);

            return heap[0];
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;

                if (ShouldSwap(parentIndex, index))
                {
                    Swap(parentIndex, index);
                    index = parentIndex;
                }
                else
                {
                    break;
                }
            }
        }

        private void HeapifyDown(int index)
        {
            int lastIndex = heap.Count - 1;

            while (true)
            {
                int leftChild = 2 * index + 1;
                int rightChild = 2 * index + 2;
                int targetIndex = index;

                if (leftChild <= lastIndex && ShouldSwap(targetIndex, leftChild))
                    targetIndex = leftChild;

                if (rightChild <= lastIndex && ShouldSwap(targetIndex, rightChild))
                    targetIndex = rightChild;

                if (targetIndex != index)
                {
                    Swap(index, targetIndex);
                    index = targetIndex;
                }
                else
                {
                    break;
                }
            }
        }

        private bool ShouldSwap(int parentIndex, int childIndex)
        {
            int comparison = heap[parentIndex].CompareTo(heap[childIndex]);
            return isMinHeap ? comparison > 0 : comparison < 0;
        }

        private void Swap(int i, int j)
        {
            T temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }

        public void Clear()
        {
            heap.Clear();
        }

        public T[] ToArray()
        {
            return heap.ToArray();
        }

        public void BuildHeap(T[] array)
        {
            heap = new List<T>(array);

            for (int i = heap.Count / 2 - 1; i >= 0; i--)
                HeapifyDown(i);
        }
    }
}