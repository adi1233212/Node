using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp55
{
    internal class Node<T>
    {

        private T value;
        private Node<T> next;

        public Node(T value)
        {
            this.value = value;
            this.next = null;
        }

        public Node (T value, Node<T> next)
        {
            this.value = value;
            this.next = next;
        }

        public T GetValue()
        {

           return value;
        }
        public Node<T> GetNext()
        {
            return next;
        }
        
        public bool HasNext()
        {
            return next != null;
        }

        public void SetNext (Node<T> next)
        {
            this.next = next;
        }

        public void SetValue (T value)
        {
            this.value = value;
        }

        public override string ToString()
        {
            return value + "-->" + next;
        }

    }
}
