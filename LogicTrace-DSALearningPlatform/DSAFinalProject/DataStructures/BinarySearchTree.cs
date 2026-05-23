using System;
using System.Collections.Generic;

namespace DSAFinalProject.DataStructures
{
    public class BinarySearchTree<T> where T : IComparable<T>
    {
        public class TreeNode
        {
            public T Data { get; set; }
            public TreeNode Left { get; set; }
            public TreeNode Right { get; set; }

            public TreeNode(T data)
            {
                Data = data;
                Left = Right = null;
            }
        }

        private TreeNode root;
        private int count;

        public int Count => count;
        public bool IsEmpty => root == null;
        public TreeNode Root => root;

        public void Insert(T value)
        {
            root = InsertRec(root, value);
            count++;
        }

        private TreeNode InsertRec(TreeNode node, T value)
        {
            if (node == null)
                return new TreeNode(value);

            if (value.CompareTo(node.Data) < 0)
                node.Left = InsertRec(node.Left, value);
            else if (value.CompareTo(node.Data) > 0)
                node.Right = InsertRec(node.Right, value);

            return node;
        }

        public bool Search(T value)
        {
            return SearchRec(root, value);
        }

        private bool SearchRec(TreeNode node, T value)
        {
            if (node == null)
                return false;

            if (value.CompareTo(node.Data) == 0)
                return true;

            if (value.CompareTo(node.Data) < 0)
                return SearchRec(node.Left, value);
            else
                return SearchRec(node.Right, value);
        }

        public void Delete(T value)
        {
            root = DeleteRec(root, value);
            count--;
        }

        private TreeNode DeleteRec(TreeNode node, T value)
        {
            if (node == null)
                return null;

            if (value.CompareTo(node.Data) < 0)
                node.Left = DeleteRec(node.Left, value);
            else if (value.CompareTo(node.Data) > 0)
                node.Right = DeleteRec(node.Right, value);
            else
            {
                if (node.Left == null)
                    return node.Right;
                else if (node.Right == null)
                    return node.Left;

                node.Data = MinValue(node.Right);
                node.Right = DeleteRec(node.Right, node.Data);
            }

            return node;
        }

        private T MinValue(TreeNode node)
        {
            T minValue = node.Data;
            while (node.Left != null)
            {
                minValue = node.Left.Data;
                node = node.Left;
            }
            return minValue;
        }


        public T FindMin()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Tree is empty");

            TreeNode current = root;
            while (current.Left != null)
                current = current.Left;

            return current.Data;
        }

        public T FindMax()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Tree is empty");

            TreeNode current = root;
            while (current.Right != null)
                current = current.Right;

            return current.Data;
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


        private bool IsValidBSTRec(TreeNode node, T min, T max, bool useMin, bool useMax)
        {
            if (node == null)
                return true;

            if ((useMin && node.Data.CompareTo(min) <= 0) ||
                (useMax && node.Data.CompareTo(max) >= 0))
                return false;

            return IsValidBSTRec(node.Left, min, node.Data, useMin, true) &&
                   IsValidBSTRec(node.Right, node.Data, max, true, useMax);
        }

        public int Height()
        {
            return HeightRec(root);
        }

        private int HeightRec(TreeNode node)
        {
            if (node == null)
                return 0;

            return 1 + Math.Max(HeightRec(node.Left), HeightRec(node.Right));
        }

        public bool IsBalanced()
        {
            return IsBalancedRec(root);
        }

        private bool IsBalancedRec(TreeNode node)
        {
            if (node == null)
                return true;

            int leftHeight = HeightRec(node.Left);
            int rightHeight = HeightRec(node.Right);

            return Math.Abs(leftHeight - rightHeight) <= 1 &&
                   IsBalancedRec(node.Left) &&
                   IsBalancedRec(node.Right);
        }

        public void Clear()
        {
            root = null;
            count = 0;
        }

       
    }
}