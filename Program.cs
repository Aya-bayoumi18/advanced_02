using System;
using System.Collections;

namespace Advanced_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Console.Write("enter size of array : ");
            //bool flag = int.TryParse(Console.ReadLine(), out int size);
            //int[] number = new int[size];

            //if (number?.Length > 0)
            //{
            //    for (int i = 0; i < number.Length; i++)
            //    {
            //        Console.Write($"please enter value of array {i + 1} : ");
            //        int.TryParse(Console.ReadLine(), out number[i]);
            //    }
            //}
            //Console.Clear();

            //Console.Write("enter number of querries : ");
            //bool flag2 = int.TryParse(Console.ReadLine(), out int query);
            //int[] Query = new int[query];

            //if (Query?.Length > 0)
            //{
            //    for (int i = 0; i < Query.Length; i++)
            //    {
            //        Console.Write($"please enter value of Query { i + 1 } : ");
            //        int.TryParse(Console.ReadLine(), out Query[i]);
            //    }
            //}
            //Console.Clear();

            //foreach(int item in Query)
            //{
            //    int result = CountGreaterThan(number, item);
            //    Console.WriteLine(result);
            //} 
            #endregion

            #region Q2
            //Console.Write("enter size of array : ");
            //bool flag = int.TryParse(Console.ReadLine(), out int size);
            //int[] number = new int[size];

            //if (number?.Length > 0)
            //{
            //    for (int i = 0; i < number.Length; i++)
            //    {
            //        Console.Write($"please enter value of array {i + 1} : ");
            //        int.TryParse(Console.ReadLine(), out number[i]);
            //    }
            //}

            //bool Palindrome = true;
            //for (int i = 0; i < size / 2; i++)
            //{
            //    if (number[i] != number[size - 1 - i])
            //    {
            //        Palindrome = false;
            //        break;
            //    }
            //}

            //Console.WriteLine(Palindrome ? "YES" : "No"); 
            #endregion

            #region Q3
            //Queue<int> q = new Queue<int>();
            //q.Enqueue(2);
            //q.Enqueue(3);
            //q.Enqueue(4);

            //foreach (int i in q)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine();


            //Stack<int> reversed = ReverseStack(q);
            //foreach (int i in reversed)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Q4
            // msh fahem fekrt el so2al
            #endregion

            #region Q5
            //int[] number = { 1, 2, 3, 3, 3, 4, 5, 4, 6 };

            //foreach (int i in number)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine();

            //List<int> list = new List<int>(RemoveDuplicateNumber(number));
            //foreach (int i in list)
            //{
            //    Console.WriteLine(i);
            //} 
            #endregion

            #region Q6
            //ArrayList list = new ArrayList();
            //list.AddRange( new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 });

            //foreach (int i in list)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine();

            //ArrayList EvenList = new ArrayList (RemoveOddNumber(list));
            //foreach (int i in EvenList)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Q7
            //Queue queue = new Queue();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);

            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region Q8
            //Stack<int> stack = new Stack<int>();
            //stack.Push(42);
            //stack.Push(43);

            //Console.WriteLine(FindTheTarget(stack , 43)); 
            #endregion

            #region Q9
            //ArrayList arr1 = new ArrayList() { 1, 2, 3, 4, 4 };
            //ArrayList arr2 = new ArrayList() { 10, 4, 4 };

            //FindIntersection(arr1, arr2); 
            #endregion

            #region Q10

            //ArrayList arr = new ArrayList() { 1, 2, 3, 7, 5 };
            //int target = 12;

            //var result = ContiguousSubList(arr, target);

            //if (result != null)
            //{
            //    Console.Write("Sublist found: [");
            //    for (int i = 0; i < result.Count; i++)
            //    {
            //        Console.Write(result[i]);
            //        if (i < result.Count - 1) Console.Write(",");
            //    }
            //    Console.WriteLine("]");
            //}
            //else
            //{
            //    Console.WriteLine("No sublist found.");
            //} 
            #endregion

            #region Q11
            Queue<int> ints = new Queue<int>();
            ints.Enqueue(1);
            ints.Enqueue(2);
            ints.Enqueue(3);
            int k = 2;
            foreach (int x in ints)
                Console.Write(x + " ");
            Console.WriteLine();

            Queue<int> s = ReverseFirstElement(ints, k);
            foreach (int x in s)
                Console.Write(x + " "); 
            #endregion




        }


        static int CountGreaterThan(int[] Arr , int x)
        {
            int count = 0 ;
            foreach(int i in Arr)
            {
                if(i > x)
                    count++;
            }
            return count;
        }

        static Stack<int> ReverseStack(Queue<int> Arr)
        {
            Stack<int> ints = new Stack<int>();
            int n = Arr.Count;

            for (int i = 0; i <n; i++)
            {

                ints.Push(Arr.Dequeue());

            }
            return ints;

        }

        static int[] RemoveDuplicateNumber(int[] Arr )
        {
            List<int> list = new List<int>();

           for(int i = 0; i < Arr.Length; i++)
           {
                bool exist = false;
                for (int j = 0; j < list.Count; j++)
                {
                    if (list[j] == Arr[i])
                    {
                        exist = true;
                        break;
                    }

                }
                if (!exist)
                {
                    list.Add(Arr[i]);
                }

            }
           return list.ToArray();
           

        }

        static ArrayList RemoveOddNumber(ArrayList list)
        {
            ArrayList Even = new ArrayList();
            for(int i =0; i < list.Count; i++)
            {
                if((int)list[i] % 2 == 0)
                {
                    Even.Add(list[i]);
                }
            }  
            return Even;
        }

        static int FindTheTarget(Stack<int> stack , int target)
        {
            int count = 0;
            foreach (int i in stack) 
            {
                if (i == target)
                {
                    Console.Write($"Target was found successfully and the count = ");
                   return count;
                }
                count++;
            }
                Console.WriteLine("Target was not found");
            return -1;
        }

        static ArrayList FindIntersection(ArrayList arr1 , ArrayList arr2)
        {
            ArrayList result = new ArrayList();

            for (int i = 0; i < arr1.Count; i++)
            {
                for (int j = 0; j < arr2.Count; j++)
                {
                    if ((int)arr1[i] == (int)arr2[j])
                    {
                        result.Add(arr1[i]);;
                        break;
                    }
                }
            }

            Console.Write("[");
            for (int i = 0; i < result.Count; i++)
            {
                Console.Write(result[i]);
                if (i < result.Count - 1) Console.Write(",");
            }
            Console.WriteLine("]");

            return result;
        }

        static ArrayList ContiguousSubList(ArrayList arr, int X)
        {
            for (int i = 0; i < arr.Count; i++)
            {
                int sum = 0;
                ArrayList result = new ArrayList();

                for (int j = i; j < arr.Count; j++)
                {
                    sum += (int)arr[j];
                    result.Add(arr[j]);
                    if (sum == X)
                    {
                        return result;
                    }
                }
            }
            return null;
        } 

        static Queue<int> ReverseFirstElement(Queue<int> q , int K)
        {
            Stack<int> stack = new Stack<int>();

            for (int i = 0; i < K; i++)
            {
                stack.Push(q.Dequeue());
            }

            while (stack.Count > 0)
            {
                q.Enqueue(stack.Pop());
            }

            int remaining = q.Count - K;
            for (int i = 0; i < remaining; i++)
            {
                q.Enqueue(q.Dequeue());
            }

            return q;
        }
    }
}
