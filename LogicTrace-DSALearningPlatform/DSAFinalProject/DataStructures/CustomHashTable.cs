using System;
using System.Collections.Generic;

namespace DSAFinalProject.DataStructures
{
    public class CustomHashTable<TKey, TValue>
    {
        private class HashNode
        {
            public TKey Key { get; set; }
            public TValue Value { get; set; }
            public HashNode Next { get; set; }

            public HashNode(TKey key, TValue value)
            {
                Key = key;
                Value = value;
                Next = null;
            }
        }

        private const int INITIAL_CAPACITY = 16;
        private const double LOAD_FACTOR_THRESHOLD = 0.75;

        private HashNode[] buckets;
        private int count;

        public int Count => count;

        public CustomHashTable()
        {
            buckets = new HashNode[INITIAL_CAPACITY];
            count = 0;
        }

        private int GetBucketIndex(TKey key)
        {
            int hashCode = key.GetHashCode() & 0x7FFFFFFF;
            return hashCode % buckets.Length;
        }

        public void Add(TKey key, TValue value)
        {
            if (key == null)
                return;

            int bucketIndex = GetBucketIndex(key);
            HashNode head = buckets[bucketIndex];

            while (head != null)
            {
                if (head.Key.Equals(key))
                    return;
                head = head.Next;
            }

            HashNode newNode = new HashNode(key, value);
            newNode.Next = buckets[bucketIndex];
            buckets[bucketIndex] = newNode;
            count++;

            if ((double)count / buckets.Length > LOAD_FACTOR_THRESHOLD)
                Resize();
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            value = default(TValue);

            if (key == null)
                return false;

            int bucketIndex = GetBucketIndex(key);
            HashNode head = buckets[bucketIndex];

            while (head != null)
            {
                if (head.Key.Equals(key))
                {
                    value = head.Value;
                    return true;
                }
                head = head.Next;
            }

            return false;
        }

        public bool Remove(TKey key)
        {
            if (key == null)
                return false;

            int bucketIndex = GetBucketIndex(key);
            HashNode head = buckets[bucketIndex];
            HashNode prev = null;

            while (head != null)
            {
                if (head.Key.Equals(key))
                {
                    if (prev != null)
                        prev.Next = head.Next;
                    else
                        buckets[bucketIndex] = head.Next;

                    count--;
                    return true;
                }
                prev = head;
                head = head.Next;
            }

            return false;
        }

        public bool ContainsKey(TKey key)
        {
            if (key == null)
                return false;

            int bucketIndex = GetBucketIndex(key);
            HashNode head = buckets[bucketIndex];

            while (head != null)
            {
                if (head.Key.Equals(key))
                    return true;
                head = head.Next;
            }

            return false;
        }

        public void Clear()
        {
            Array.Clear(buckets, 0, buckets.Length);
            count = 0;
        }

        private void Resize()
        {
            int newCapacity = buckets.Length * 2;
            HashNode[] newBuckets = new HashNode[newCapacity];

            foreach (HashNode head in buckets)
            {
                HashNode current = head;
                while (current != null)
                {
                    HashNode next = current.Next;
                    int newBucketIndex = current.Key.GetHashCode() & 0x7FFFFFFF % newCapacity;

                    current.Next = newBuckets[newBucketIndex];
                    newBuckets[newBucketIndex] = current;

                    current = next;
                }
            }

            buckets = newBuckets;
        }

        public List<TKey> GetKeys()
        {
            List<TKey> keys = new List<TKey>();

            foreach (HashNode head in buckets)
            {
                HashNode current = head;
                while (current != null)
                {
                    keys.Add(current.Key);
                    current = current.Next;
                }
            }

            return keys;
        }

        public List<TValue> GetValues()
        {
            List<TValue> values = new List<TValue>();

            foreach (HashNode head in buckets)
            {
                HashNode current = head;
                while (current != null)
                {
                    values.Add(current.Value);
                    current = current.Next;
                }
            }

            return values;
        }
    }
}