using System;
using System.Collections.Generic;

namespace DSAFinalProject.DataStructures
{
    public class BinaryTree<T>
    {
        public class TreeNode
        {
            public T Data { get; set; }
            public TreeNode Left { get; set; }
            public TreeNode Right { get; set; }
            public TreeNode Parent { get; set; }

            public TreeNode(T data)
            {
                Data = data;
                Left = Right = Parent = null;
            }
        }

        private TreeNode root;
        private int count;
        private Queue<TreeNode> insertionQueue;

        public int Count => count;
        public bool IsEmpty => root == null;
        public TreeNode Root => root;

        public BinaryTree()
        {
            root = null;
            count = 0;
            insertionQueue = new Queue<TreeNode>();
        }

        public void Insert(T value)
        {
            TreeNode newNode = new TreeNode(value);

            if (root == null)
            {
                root = newNode;
                insertionQueue.Enqueue(root);
                count++;
                return;
            }

            TreeNode frontNode = insertionQueue.Peek();

            if (frontNode.Left == null)
            {
                frontNode.Left = newNode;
                newNode.Parent = frontNode;
            }
            else if (frontNode.Right == null)
            {
                frontNode.Right = newNode;
                newNode.Parent = frontNode;
                insertionQueue.Dequeue();
            }

            insertionQueue.Enqueue(newNode);
            count++;
        }

        public bool Search(T value)
        {
            if (root == null) return false;

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                TreeNode current = queue.Dequeue();

                if (current.Data.Equals(value))
                    return true;

                if (current.Left != null)
                    queue.Enqueue(current.Left);
                if (current.Right != null)
                    queue.Enqueue(current.Right);
            }

            return false;
        }

        public void Delete(T value)
        {
            if (root == null) return;

            TreeNode nodeToDelete = null;
            TreeNode deepestNode = null;
            TreeNode parentOfDeepest = null;

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                TreeNode current = queue.Dequeue();

                if (current.Data.Equals(value))
                    nodeToDelete = current;

                if (current.Left != null)
                {
                    parentOfDeepest = current;
                    queue.Enqueue(current.Left);
                }
                if (current.Right != null)
                {
                    parentOfDeepest = current;
                    queue.Enqueue(current.Right);
                }

                deepestNode = current;
            }

            if (nodeToDelete == null) return;

            nodeToDelete.Data = deepestNode.Data;

            if (parentOfDeepest != null)
            {
                if (parentOfDeepest.Right == deepestNode)
                    parentOfDeepest.Right = null;
                else if (parentOfDeepest.Left == deepestNode)
                    parentOfDeepest.Left = null;
            }
            else
            {
                root = null; 
            }

            RebuildInsertionQueue();
            count--;
        }

        private void RebuildInsertionQueue()
        {
            insertionQueue.Clear();
            if (root == null) return;

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                TreeNode current = queue.Dequeue();

                // Only enqueue nodes that have at least one child empty
                if (current.Left == null || current.Right == null)
                    insertionQueue.Enqueue(current);

                if (current.Left != null)
                    queue.Enqueue(current.Left);
                if (current.Right != null)
                    queue.Enqueue(current.Right);
            }
        }

        public T FindMin()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Tree is empty");

            T min = root.Data;
            LevelOrderTraversal(value =>
            {
                if (Comparer<T>.Default.Compare(value, min) < 0)
                    min = value;
            });

            return min;
        }

        public T FindMax()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Tree is empty");

            T max = root.Data;
            LevelOrderTraversal(value =>
            {
                if (Comparer<T>.Default.Compare(value, max) > 0)
                    max = value;
            });

            return max;
        }

        public List<T> InOrderTraversal()
        {
            List<T> result = new List<T>();
            InOrderRec(root, result);
            return result;
        }

        private void InOrderRec(TreeNode node, List<T> result)
        {
            if (node != null)
            {
                InOrderRec(node.Left, result);
                result.Add(node.Data);
                InOrderRec(node.Right, result);
            }
        }

        public List<T> PreOrderTraversal()
        {
            List<T> result = new List<T>();
            PreOrderRec(root, result);
            return result;
        }

        private void PreOrderRec(TreeNode node, List<T> result)
        {
            if (node != null)
            {
                result.Add(node.Data);
                PreOrderRec(node.Left, result);
                PreOrderRec(node.Right, result);
            }
        }

        public List<T> PostOrderTraversal()
        {
            List<T> result = new List<T>();
            PostOrderRec(root, result);
            return result;
        }

        private void PostOrderRec(TreeNode node, List<T> result)
        {
            if (node != null)
            {
                PostOrderRec(node.Left, result);
                PostOrderRec(node.Right, result);
                result.Add(node.Data);
            }
        }

        public List<T> LevelOrderTraversal()
        {
            List<T> result = new List<T>();
            LevelOrderTraversal(value => result.Add(value));
            return result;
        }

        private void LevelOrderTraversal(Action<T> action)
        {
            if (root == null) return;

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                TreeNode current = queue.Dequeue();
                action(current.Data);

                if (current.Left != null)
                    queue.Enqueue(current.Left);
                if (current.Right != null)
                    queue.Enqueue(current.Right);
            }
        }

        public int Height()
        {
            return HeightRec(root);
        }

        private int HeightRec(TreeNode node)
        {
            if (node == null)
                return 0;

            int leftHeight = HeightRec(node.Left);
            int rightHeight = HeightRec(node.Right);

            return Math.Max(leftHeight, rightHeight) + 1;
        }

        public void Clear()
        {
            root = null;
            count = 0;
            insertionQueue.Clear();
        }

        public T[] ToArray()
        {
            return LevelOrderTraversal().ToArray();
        }

    }
}