using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListCollection
{
    /*
     * Queue is a generic collection that follows the FIFO(first in first out)
     * principle similar to a line standing at a movie thrater which is first in
     * first served.
     * 
     * Operations:
     * Queue<T>:
     * Enequeue<T item>:Adds an item to the end of the queue.
     * Dequeue():Removes and returns the item at the front.
     * Peek():Returns the fron item without removing it.
     * Count():gets the number of items.
     * Clear():Removes all item.
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> queue = new Queue<string>();
            queue.Enqueue("C#");
            queue.Enqueue("With Collections");
            queue.Enqueue("Topics");

            Console.WriteLine("Queue items are");
            foreach (var item in queue) 
                {
                    Console.WriteLine(item);
                }
            Console.WriteLine("Front item is "+queue.Peek());
            Console.WriteLine("Removed element  is "+queue.Dequeue());
            Console.WriteLine("After removing elements are ");
            foreach(var item in queue)
            {
                Console.WriteLine(item); 
            }
            Console.WriteLine("Items left in Queue "+queue.Count());
        }
    }
}
