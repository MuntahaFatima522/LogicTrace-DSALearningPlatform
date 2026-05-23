using System;
using System.Collections.Generic;

namespace DSAFinalProject.DataStructures
{
    public class CustomArray<T>
    {
        private T[] data;
        private int size;
        private int capacity;

        public int Count => size;
        public int Capacity => capacity;

        public CustomArray(int initialCapacity = 10)
        {
            capacity = initialCapacity;
            data = new T[capacity];
            size = 0;
        }

        public bool Add(T value)
        {
            if (size == capacity)
                Resize(capacity * 2);

            data[size] = value;
            size++;
            return true;
        }

        public bool Insert(int index, T value)
        {
            if (index < 0 || index > size)
                return false;

            if (size == capacity)
                Resize(capacity * 2);

            for (int i = size; i > index; i--)
                data[i] = data[i - 1];

            data[index] = value;
            size++;
            return true;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= size)
                return default(T);

            return data[index];
        }

        public bool Set(int index, T value)
        {
            if (index < 0 || index >= size)
                return false;

            data[index] = value;
            return true;
        }

        public T Remove(int index)
        {
            if (index < 0 || index >= size)
                return default(T);

            T removedValue = data[index];

            for (int i = index; i < size - 1; i++)
                data[i] = data[i + 1];

            size--;
            data[size] = default(T);

            if (size < capacity / 4 && capacity > 10)
                Resize(capacity / 2);

            return removedValue;
        }

        public int IndexOf(T value)
        {
            for (int i = 0; i < size; i++)
            {
                if (EqualityComparer<T>.Default.Equals(data[i], value))
                    return i;
            }
            return -1;
        }


        public void Clear()
        {
            for (int i = 0; i < size; i++)
                data[i] = default(T);
            size = 0;
        }

        public void Reverse()
        {
            for (int i = 0; i < size / 2; i++)
            {
                T temp = data[i];
                data[i] = data[size - 1 - i];
                data[size - 1 - i] = temp;
            }
        }

        public T[] ToArray()
        {
            T[] result = new T[size];
            Array.Copy(data, result, size);
            return result;
        }

        public void BubbleSort()
        {
            for (int i = 0; i < size - 1; i++)
            {
                for (int j = 0; j < size - i - 1; j++)
                {
                    if (Comparer<T>.Default.Compare(data[j], data[j + 1]) > 0)
                    {
                        T temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }
        }

        public void BubbleSortDescending()
        {
            for (int i = 0; i < size - 1; i++)
            {
                for (int j = 0; j < size - i - 1; j++)
                {
                    if (Comparer<T>.Default.Compare(data[j], data[j + 1]) < 0)
                    {
                        T temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }
        }

        public void SelectionSort()
        {
            for (int i = 0; i < size - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < size; j++)
                {
                    if (Comparer<T>.Default.Compare(data[j], data[minIndex]) < 0)
                        minIndex = j;
                }

                if (minIndex != i)
                {
                    T temp = data[i];
                    data[i] = data[minIndex];
                    data[minIndex] = temp;
                }
            }
        }

        public void InsertionSort()
        {
            for (int i = 1; i < size; i++)
            {
                T key = data[i];
                int j = i - 1;

                while (j >= 0 && Comparer<T>.Default.Compare(data[j], key) > 0)
                {
                    data[j + 1] = data[j];
                    j--;
                }
                data[j + 1] = key;
            }
        }

        public int LinearSearch(T value)
        {
            return IndexOf(value);
        }

        public int BinarySearch(T value)
        {
            T[] sortedArray = ToArray();
            Array.Sort(sortedArray);

            int left = 0;
            int right = sortedArray.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int comparison = Comparer<T>.Default.Compare(sortedArray[mid], value);

                if (comparison == 0)
                {
                    for (int i = 0; i < size; i++)
                    {
                        if (EqualityComparer<T>.Default.Equals(data[i], value))
                            return i;
                    }
                    return mid;
                }
                else if (comparison < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }

        public T FindMin()
        {
            if (size == 0)
                return default(T);

            T min = data[0];
            for (int i = 1; i < size; i++)
            {
                if (Comparer<T>.Default.Compare(data[i], min) < 0)
                    min = data[i];
            }
            return min;
        }

        public T FindMax()
        {
            if (size == 0)
                return default(T);

            T max = data[0];
            for (int i = 1; i < size; i++)
            {
                if (Comparer<T>.Default.Compare(data[i], max) > 0)
                    max = data[i];
            }
            return max;
        }

        public int FindMinIndex()
        {
            if (size == 0)
                return -1;

            int minIndex = 0;
            T min = data[0];
            for (int i = 1; i < size; i++)
            {
                if (Comparer<T>.Default.Compare(data[i], min) < 0)
                {
                    min = data[i];
                    minIndex = i;
                }
            }
            return minIndex;
        }

        public int FindMaxIndex()
        {
            if (size == 0)
                return -1;

            int maxIndex = 0;
            T max = data[0];
            for (int i = 1; i < size; i++)
            {
                if (Comparer<T>.Default.Compare(data[i], max) > 0)
                {
                    max = data[i];
                    maxIndex = i;
                }
            }
            return maxIndex;
        }



        private void Resize(int newCapacity)
        {
            T[] newData = new T[newCapacity];
            Array.Copy(data, newData, size);
            data = newData;
            capacity = newCapacity;
        }
        public bool ResizeArray(int newCapacity)
        {
            if (newCapacity <= 0)
                return false;

            if (newCapacity == capacity)
                return true;

            T[] newData = new T[newCapacity];

            int elementsToCopy = Math.Min(size, newCapacity);
            for (int i = 0; i < elementsToCopy; i++)
            {
                newData[i] = data[i];
            }

            data = newData;
            capacity = newCapacity;

            if (newCapacity < size)
                size = newCapacity;

            return true;
        }

      
    }
}