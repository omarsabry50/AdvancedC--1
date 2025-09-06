using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    1.Given an array consists of numbers with size N and number of
            //queries, in each query you will be given an integer X, and you should
            //print how many numbers in array that is greater than X.



            //Console.WriteLine("Please enter the size of array: ");
            //int.TryParse(Console.ReadLine(), out int size);
            //Console.WriteLine("Please enter number of queries: ");
            //int.TryParse(Console.ReadLine(), out int numOfQueries);


            //int[] arr = new int[size];

            //for(int i =0;i<size;i++)
            //{
            //    int.TryParse(Console.ReadLine(),out int num);
            //    arr[i] = num;
            //}

            //for(int i = 0;i<numOfQueries;i++)
            //{
            //    int count = 0;
            //    int.TryParse(Console.ReadLine(), out int query);
            //    for (int j = 0; j < size; j++)
            //    {
            //        if(query < arr[j])
            //        {
            //            count++;

            //        }
            //    }
            //    Console.WriteLine(count);
            //}



            //2.Given a number N and an array of N numbers.Determine if it's 
            //palindrome or not.

            //Console.WriteLine("Please enter the size of array: ");
            //int.TryParse(Console.ReadLine(), out int size);



            //int[] arr = new int[size];
            //bool isPalindrome = true;

            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int num);
            //    arr[i] = num;
            //}


            //for(int i  =0;i<size;i++)
            //{
            //    if (arr[i] != arr[size - 1 - i])
            //    {
            //        isPalindrome = false;
            //    }
            //}

            //if(isPalindrome)
            //{
            //    Console.WriteLine("YES");
            //}
            //else
            //{
            //    Console.WriteLine("NO");
            //}


            //3.Given a Queue, implement a function to reverse the elements of a
            //queue using a stack.

            //void reverseQueue(Queue<int> q)
            //{
            //    Stack<int> stack = new Stack<int>();    


            //    while (q.Count > 0)
            //    {
            //        stack.Push(q.Dequeue());
            //    }
            //    while (stack.Count > 0)
            //    {
            //        q.Enqueue(stack.Pop());
            //    }


            //}

            //Queue<int> numbers = new Queue<int>();
            //numbers.Enqueue(1);
            //numbers.Enqueue(2);
            //numbers.Enqueue(3);

            //reverseQueue(numbers);

            //foreach (int num in numbers)
            //{
            //    Console.Write(num);
            //    Console.Write(" ");
            //}


            //4.Given a Stack, implement a function to check if a string of
            //parentheses is balanced using a stack.


            //bool checkBalanced(string text)
            //{
            //    Stack<char> balanced = new Stack<char>();
            //    for(int i = 0;i<text.Length;i++)
            //    {
            //        if (text[i] == '[' || text[i] == '(' || text[i] == '{')
            //        {
            //            balanced.Push(text[i]);

            //        }
            //        else if (text[i] == ']' || text[i] == ')' || text[i] == '}')
            //        {
            //            if (balanced.Count == 0)
            //            {

            //                return false;
            //            }
            //            if ((text[i] == ']' && balanced.Pop() != '[')
            //                || (text[i] == ')' && balanced.Pop() != '(')
            //                || (text[i] == '}' && balanced.Pop() != '{'))

            //            {
            //                return false;
            //            }
            //        }
            //    }
            //    if (balanced.Count != 0)
            //    {
            //        return false;
            //    }
            //    else
            //    {
            //        return true;
            //    }

            //}



            //5.Given an array, implement a function to remove duplicate elements
            //from an array.


            //string x = Console.ReadLine();

            //if(checkBalanced(x))
            //{
            //              Console.WriteLine("Balanced");
            //}
            //else 
            //{

            //              Console.WriteLine("Not Balanced");
            //}

            //5.Given an array, implement a function to remove duplicate elements
            //from an array.



            // Console.WriteLine("Please enter the size of array: ");
            // int.TryParse(Console.ReadLine(), out int size);



            // int[] arr = new int[size];
            // int[] copied = new int[size];

            // for (int i = 0; i < size; i++)
            // {
            //     int.TryParse(Console.ReadLine(), out int num);
            //     arr[i] = num;
            // }

            // Array.Sort(arr);

            // int p = 0;
            // for(int i = 0;i < size - 1;i++)
            // {
            //     if (arr[i] != arr[i+1])
            //     {
            //         copied[p] =  arr[i];
            //         p++;
            //     }

            // }

            // copied[p] = arr[size - 1];


            // for(int i = 0 ; i < copied.Length;i++)
            // {
            //     arr[i] = copied[i];
            // }

            //foreach(int num in arr)
            //{
            //     Console.Write($"{num} ");


            //}



            //6.Given an array list , implement a function to remove all odd numbers
            //from it.



            //Console.WriteLine("Please enter the size of array: ");
            //int.TryParse(Console.ReadLine(), out int size);

            //ArrayList list = new ArrayList();
            //for(int i = 0;i < size;i++)
            //{
            //    if(int.TryParse(Console.ReadLine(), out int num))
            //    {

            //    list.Add(num);
            //    }
            //}


            //for(int i = list.Count - 1;i >= 0;i--)
            //{
            //    if ((int)list[i] % 2 != 0)
            //    {
            //        list.RemoveAt(i);
            //    }
            //}
            //foreach (int num in list)
            //{
            //    Console.Write(num);
            //    Console.Write(" ");
            //}


            //7.Implement a queue that can hold different data types. 
            //And insert the following data:
            //    queue.Enqueue(1)
            //    queue.Enqueue(“Apple”)
            //    queue.Enqueue(5.28)

            //Queue<object> queue = new Queue<object>();

            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);


            //foreach (var x in queue)
            //{
            //    Console.WriteLine(x);
            //}



            //8.Create a function that pushes a series of integers onto a stack.Then, 
            //search for a target integer in the stack.If the target is found, print a
            //message indicating that the target was found how many elements were
            //checked before finding the target(“Target was found successfully and
            //the count = 5”).If the target is not found, print a message indicating that
            //the target was not found(“Target was not found”).
            //Note : take the target as input from the user



            //int checkTargetElement(Stack<int> stack , int targetNo)
            //{
            //    int count = 0;
            //    while(stack.Count != 0)
            //    {
            //        if(stack.Pop() != targetNo)
            //        {
            //            count++;
            //        }
            //        else
            //        {
            //            return count;
            //        }

            //    }

            //    return -1;

            //}

            //Stack<int> stack = new Stack<int>();    

            //stack.Push(1);  
            //stack.Push(2);
            //stack.Push(3);
            //stack.Push(4);
            //stack.Push(5);

            //int.TryParse(Console.ReadLine(), out int num);

            //int count = checkTargetElement(stack, num);
            //if (count >= 0)
            //{
            //    Console.WriteLine($"Target was found successfully and the count = {count}");  

            //}
            //else
            //{
            //    Console.WriteLine("Target was not found");
            //}


            //9.Given two arrays, find their intersection. Each element in the result
            //should appear as many times as it shows in both arrays.



            //Console.WriteLine("Please enter the size of array: ");
            //int.TryParse(Console.ReadLine(), out int size);
            //int.TryParse(Console.ReadLine(), out int size2);

            //int[] arr = new int[size];
            //int[] arr2 = new int[size2];

            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int num);
            //    arr[i] = num;
            //}
            //for (int i = 0; i < size2; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int num);
            //    arr2[i] = num;
            //}

            //int[] arr3 = new int[Math.Min(size,size2)];
            //int p = 0;
            //for (int i = 0; i < size; i++)
            //{
            //    for(int j = 0; j < size2; j++)
            //    {
            //        if (arr[i] == arr2[j])
            //        {
            //            arr3[p] = arr[i];
            //            p++;
            //            arr2[j] = int.MinValue;
            //            break;
            //        }

            //    }

            //}

            //int[] arr4 = new int[p];

            //for (int i = 0; i < p; i++)
            //{
            //    arr4[i] = arr3[i];   
            //}
            //foreach (int num in arr4)
            //{
            //  Console.Write($"{num} ");

            //}



            //10.Given an ArrayList of integers and a target sum, find if there is a
            //contiguous sub list that sums up to the target.


            //ArrayList arr = new ArrayList();
            //ArrayList result = new ArrayList();

            //Console.WriteLine("Please enter the size of array: ");
            //int.TryParse(Console.ReadLine(), out int size);

            //Console.WriteLine("Please enter a the target number: ");
            //int.TryParse(Console.ReadLine(), out int target);


            //Console.WriteLine("Please enter elements: ");

            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int num);
            //    arr.Add(num);
            //}

            //int sum = 0, start = -1, end = -1;
            //bool isFound = false;
            //for (int i = 0; i < 5; i++) 
            //{

            //    sum = 0;
            //    for (int j = i; j < 5; j++)
            //    {

            //        sum += (int)arr[j];
            //        if (sum > target)
            //        {
            //            break;
            //        }
            //        else if (sum == target)
            //        {
            //            start = i;
            //            end = j;
            //            isFound = true;
            //            break;
            //        }
            //    }
            //    if(isFound)
            //    {
            //        break;
            //    }



            //}
            //for (int i = start; i <= end; i++)
            //{
            //    result.Add(arr[i]);

            //}

            //foreach (int num in result)
            //{
            //      Console.Write($"{num} ");

            //}



            //11.Given a queue reverse first K elements of a queue, keeping the
            //remaining elements in the same order


            //Queue<int> queue = new Queue<int>();
            //Queue<int> queue2 = new Queue<int>();
            //Stack stack = new Stack();
            //Console.WriteLine("Please enter size of queue: ");
            //int.TryParse(Console.ReadLine(), out int size);
            //Console.WriteLine("Please enter the numbers: ");
            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int num);
            //    queue.Enqueue(num);

            //}
            //Console.WriteLine("Please enter the number of elements to reversed: ");
            //int.TryParse(Console.ReadLine(), out int k);

            //for(int i = 1; i <= k; i++)
            //{
            //    stack.Push(queue.Dequeue());
            //}
            //for (int i = 1; i <= k; i++)
            //{
          
            //    queue.Enqueue((int)stack.Pop());
            //}

            
            //int queueCount = queue.Count;

            //for (int i = 1; i <= queueCount - k; i++)
            //{

            //    queue2.Enqueue(queue.Dequeue());
            //}

            //for (int i = 1; i <= queueCount - k; i++)
            //{

            //    queue.Enqueue((int)queue2.Dequeue());
            //}


            //foreach (int num in queue)
            //{
            //    Console.Write($"{num} ");
            //}




        }
    }
}
