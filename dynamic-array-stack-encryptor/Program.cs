// See https://aka.ms/new-console-template for more information
using System.Reflection;
using System.Runtime.CompilerServices;
using CasDotnetSdk.Symmetric;
using DynamicArrayStackEncryptor;


AESWrapper aes = new AESWrapper();
var key = aes.Aes256Key();
Stack stack = new Stack(key);

var first = new byte[] { 1, 2, 3 };
var second = new byte[] { 4, 5, 6 };
var third = new byte[] { 7, 8, 9 };
var fourth = new byte[] { 10, 11, 12 };
var fifth = new byte[] { 13, 14, 15 };

stack.Push(first);
stack.Push(second);
stack.Push(third);
stack.Push(fourth);
stack.Push(fifth);

Console.WriteLine(String.Format("Popped value: {0}", fifth.SequenceEqual(stack.Pop())));
Console.WriteLine(String.Format("Popped value: {0}", fourth.SequenceEqual(stack.Pop())));
Console.WriteLine(String.Format("Popped value: {0}", third.SequenceEqual(stack.Pop())));
Console.WriteLine(String.Format("Popped value: {0}", second.SequenceEqual(stack.Pop())));
Console.WriteLine(String.Format("Popped value: {0}", first.SequenceEqual(stack.Pop())));



Queue queue = new Queue(key);
queue.Enqueue(first);
queue.Enqueue(second);
Console.WriteLine(String.Format("Dequeued value: {0}", first.SequenceEqual(queue.Dequeue())));
Console.WriteLine(String.Format("Dequeued value: {0}", second.SequenceEqual(queue.Dequeue())));



Console.ReadLine();
