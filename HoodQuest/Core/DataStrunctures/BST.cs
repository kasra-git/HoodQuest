namespace HoodQuest.Core.DataStrunctures;

internal class BST<T> where T : IComparable<T>
{
    private class Node
    {
        public T Data { get; set; }
        public Node Left { get; set; }
        public Node Right { get; set; }
        public int Height { get; set; }

        public Node(T data)
        {
            Data = data;
            Height = 1;
        }
    }

    private Node _root;
    private int _count;

    public BST()
    {
        _root = null;
        _count = 0;
    }

    public void Insert(T data)
    {
        _root = Insert(_root, data);
    }

    private Node Insert(Node node, T data)
    {
        if (node == null)
        {
            _count++;
            return new Node(data);
        }

        int compareResult = data.CompareTo(node.Data);
        if (compareResult < 0)
            node.Left = Insert(node.Left, data);
        else if (compareResult > 0)
            node.Right = Insert(node.Right, data);
        else
            return node;

        return Balance(node);
    }

    public bool Delete(T data)
    {
        bool deleted = false;
        _root = Delete(_root, data, ref deleted);
        return deleted;
    }

    private Node Delete(Node node, T data, ref bool deleted)
    {
        if (node == null) return null;

        int compareResult = data.CompareTo(node.Data);

        if (compareResult < 0)
            node.Left = Delete(node.Left, data, ref deleted);
        else if (compareResult > 0)
            node.Right = Delete(node.Right, data, ref deleted);
        else
        {
            deleted = true;
            _count--;

            if (node.Left == null) return node.Right;
            if (node.Right == null) return node.Left;

            Node minNode = FindMin(node.Right);
            node.Data = minNode.Data;
            node.Right = Delete(node.Right, minNode.Data, ref deleted);
            deleted = true;
            _count++;
        }

        return Balance(node);
    }

    private Node FindMin(Node node)
    {
        while (node.Left != null)
            node = node.Left;
        return node;
    }

    private Node Balance(Node node)
    {
        if (node == null) return null;

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        int balance = GetBalance(node);

        // Left Left Case
        if (balance > 1 && GetBalance(node.Left) >= 0)
            return RotateRight(node);

        // Left Right Case
        if (balance > 1 && GetBalance(node.Left) < 0)
        {
            node.Left = RotateLeft(node.Left);
            return RotateRight(node);
        }

        // Right Right Case
        if (balance < -1 && GetBalance(node.Right) <= 0)
            return RotateLeft(node);

        // Right Left Case
        if (balance < -1 && GetBalance(node.Right) > 0)
        {
            node.Right = RotateRight(node.Right);
            return RotateLeft(node);
        }

        return node;
    }

    private int GetHeight(Node node) => node?.Height ?? 0;
    private int GetBalance(Node node) => node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);

    private Node RotateRight(Node y)
    {
        Node x = y.Left;
        Node T2 = x.Right;

        x.Right = y;
        y.Left = T2;

        y.Height = 1 + Math.Max(GetHeight(y.Left), GetHeight(y.Right));
        x.Height = 1 + Math.Max(GetHeight(x.Left), GetHeight(x.Right));

        return x;
    }

    private Node RotateLeft(Node x)
    {
        Node y = x.Right;
        Node T2 = y.Left;

        y.Left = x;
        x.Right = T2;

        x.Height = 1 + Math.Max(GetHeight(x.Left), GetHeight(x.Right));
        y.Height = 1 + Math.Max(GetHeight(y.Left), GetHeight(y.Right));

        return y;
    }

    public T Search(T data)
    {
        var node = Search(_root, data);
        return node != null ? node.Data : default;
    }

    private Node Search(Node node, T data)
    {
        if (node == null) return null;

        int compareResult = data.CompareTo(node.Data);
        if (compareResult == 0) return node;
        if (compareResult < 0) return Search(node.Left, data);
        return Search(node.Right, data);
    }

    public List<T> InorderTraversal()
    {
        var result = new List<T>();
        InorderTraversal(_root, result);
        return result;
    }

    private void InorderTraversal(Node node, List<T> result)
    {
        if (node == null) return;
        InorderTraversal(node.Left, result);
        result.Add(node.Data);
        InorderTraversal(node.Right, result);
    }

    public int Count => _count;
    public bool IsEmpty => _root == null;
}