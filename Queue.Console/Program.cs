using QueuesArray;

var queue = new QueuesUsingArray<int>(5);
try
{
    queue.Enqueue(10);
    queue.Enqueue(20);
    queue.Enqueue(30);
    queue.Enqueue(5);
    queue.Enqueue(45);
    queue.Enqueue(55);
    Console.WriteLine(queue.Dequeue());
    Console.WriteLine(queue.Dequeue());
    Console.WriteLine(queue.Dequeue());
    Console.WriteLine(queue.Dequeue());
    Console.WriteLine(queue.Dequeue());
    Console.WriteLine(queue.Dequeue());
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}