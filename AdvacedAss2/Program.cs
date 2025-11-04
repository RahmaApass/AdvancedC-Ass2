using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace AdvacedAss2
{
    internal class Program
    {
        public static bool Match(char opening, char closing)
        {
            if (opening == '(' && closing == ')')
                return true;
            if (opening == '{' && closing == '}')
                return true;
            if (opening == '[' && closing == ']')
                return true;
            return false;
        }
        
        static void Main(string[] args)
        {
            #region Q1
            //int[] arr = { 9, 2, 10, 5, 6, 7, 4, 1, 3, 8, 15 };
            //int size = arr.Length;
            //bool flag = false;
            //for (int i = 0; i < size - 1; i++)
            //{
            //    flag = false;
            //    for (int j = 0; j < size - i - 1; j++)
            //    {
            //        if (arr[j] > arr[j + 1])
            //        {
            //            int temp = arr[j];
            //            arr[j] = arr[j + 1];
            //            arr[j + 1] = temp;
            //            flag = true;
            //        }
            //    }
            //    if (flag == false)//if there is no swapping means array is sorted
            //        break;

            //}
            #endregion
            #region Q2
            //ArrayList arrList = new ArrayList(new int[] { 9, 2, 10, 5, 6, 7, 4, 1, 3, 8, 15 });
            // int temp;
            // for(int i=0;i<=arrList.Count/2; i++)
            // {
            //     temp = (int?)arrList[i]??0;
            //     arrList[i] = arrList[arrList.Count - 1 - i];
            //     arrList[arrList.Count - 1 - i] = temp;
            // }
            // foreach (int item in arrList)
            // {
            //     Console.Write(item + " ");
            // }
            #endregion
            #region Q3
            //int n, x;//size &querry
            //int.TryParse(Console.ReadLine(), out n);
            //int.TryParse(Console.ReadLine(), out x);
            //int[] arr = new int[n];
            //int[] postfix = new int[10000];
            //for (int i = 0; i < n; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr[i]);
            //    postfix[arr[i]-1]++ ;
            //}
            //for (int i =postfix.Length-2 ; i >=0 ; i--)
            //{
            //    postfix[i] += postfix[i + 1];
            //}
            //int q;
            //while ((x--)!=0) 
            //{
            //    int.TryParse(Console.ReadLine(), out q);
            //    Console.WriteLine(postfix[q]);
            //}
            #endregion
            #region Q4
            //int n;
            //int.TryParse(Console.ReadLine(), out n);
            //int[] arr = new int[n];
            //for (int i = 0; i < n; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr[i]);
            //}
            //bool flage = true;
            //for(int i=0;i<n/2;i++)
            //{
            //    if(arr[i] != arr[n - 1 - i])
            //    {
            //        flage = false;
            //        break;
            //    }
            //}
            //if (flage)
            //    Console.WriteLine("Palindrome");
            //else
            //    Console.WriteLine("Not Palindrome");
            #endregion
            #region Q5
            //Queue<int> queue = new();
            //queue.Enqueue(10);
            //queue.Enqueue(20);
            //queue.Enqueue(30);
            //Stack<int> stack = new();
            //while (queue.Count > 0)
            //{
            //    stack.Push(queue.Dequeue());
            //}
            //foreach (int item in stack)
            //{
            //    queue.Enqueue(item);
            //}
            //foreach (int item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q6
            //string s;
            //s = Console.ReadLine() ?? "";
            //Stack<char> stack = new();
            //foreach (char c in s)
            //{
            //    if (stack.Count > 0)
            //    {
            //        if (Match(stack.Peek(), c))
            //        {
            //            stack.Pop();
            //            continue;
            //        }
            //    }
            //    stack.Push(c);
            //}
            //if (stack.Count == 0)
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced");
            #endregion
            #region Q7
            //int[] arr = { 1, 2, 2, 4, 5, 10, 7, 1, 9, 10 };
            //Dictionary<int, int> freq = new Dictionary<int, int>();

            //foreach (int item in arr)
            //{
            //    if (freq.ContainsKey(item))
            //        freq[item]++;
            //    else
            //        freq[item] = 1;
            //}

            //for (int i = arr.Length - 1; i >= 0; i--)
            //{
            //    if (freq[arr[i]] > 1)
            //    {
            //        freq[arr[i]]--;  
            //        arr[i] = 0;       
            //    }
            //}

            //foreach (int item in arr)
            //{
            //    if (item != 0)
            //        Console.Write(item + " ");
            //}

            #endregion
            #region Q8
            //ArrayList arrList = new ArrayList(new int[] { 9, 2, 10, 5, 6, 7, 4, 1, 3, 8, 15 });
            //for (int i=0;i<arrList.Count;i++)
            //{
            //    if ((int?)arrList[i] % 2 != 0)
            //    {
            //     //   Console.Write(arrList[i] + " ");
            //        arrList.RemoveAt(i);
            //    }
            //}
            //foreach (int item in arrList)
            //{
            //    Console.Write(item + " ");
            //}
            #endregion
            #region Q9
            //Queue queue = new Queue();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);
            //while (queue.Count > 0)
            //{
            //    Console.WriteLine(queue.Dequeue());
            //}

            #endregion
            #region Q10
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //Stack<int> stack = new Stack<int>();
            //foreach (int item in arr)
            //{
            //    stack.Push(item);
            //}
            //Console.WriteLine("Enter Target");
            //int.TryParse(Console.ReadLine(), out int target);
            //int count = 0;
            //foreach (int item in stack)
            //{
            //    if (item == target)
            //    {
            //        Console.WriteLine($"Found at after {stack.Count-count-1} Elements");//as in stack is reversed
            //        break;
            //    }
            //    count++;
            //}
            //if(count == stack.Count)
            //    Console.WriteLine("Not Found");
            #endregion
            #region Q11
            //int n, m;
            //int.TryParse(Console.ReadLine(), out n);
            //int.TryParse(Console.ReadLine(), out m);
            //int[] arr1 = new int[n];
            //int[] arr2 = new int[m];
            //Dictionary<int, int> freq1 = new Dictionary<int, int>();
            //Dictionary<int, int> freq2 = new Dictionary<int, int>();
            //int max = int.MinValue;
            //for (int i = 0; i < n; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr1[i]);
            //    if(arr1[i] > max)
            //        max = arr1[i];
            //    if (freq1.ContainsKey(arr1[i])) freq1[arr1[i]]++; else freq1[arr1[i]] = 1;
            //}
            //for (int i = 0; i < m; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr2[i]);
            //    if (arr2[i] > max)
            //        max = arr2[i];
            //    if (freq2.ContainsKey(arr2[i])) freq2[arr2[i]]++; else freq2[arr2[i]] = 1;
            //}
            //for (int i = 0; i < max; i++)
            //{
            //    if (freq1.ContainsKey(i) && freq2.ContainsKey(i))
            //    {
            //        int common = Math.Min(freq1[i], freq2[i]);
            //        while (common-- > 0)
            //        {
            //            Console.Write(i + " ");
            //        }
            //    }
            //}
            #endregion
            #region Q12
            //int.TryParse(Console.ReadLine(), out int n);

            //ArrayList arrayList = new ArrayList(n);
            //for (int i = 0; i < n; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int value);
            //    arrayList.Add(value);
            //}
            //int.TryParse(Console.ReadLine(), out int target);
            //int l = 0, r = 0,sum=0;
            //while(l<n&&r<n)
            //{
            //    if (sum < target)
            //    {
            //        r++;
            //        sum += (int?)arrayList[r - 1] ?? 0;
            //    }
            //    else if(sum>target)
            //    {
            //        sum -= (int?)arrayList[l] ?? 0;
            //        l++;
            //    }
            //    else
            //    {

            //        break;
            //    }
            //}
            //for (int i = l; i < r; i++)
            //{
            //    Console.Write((int?)arrayList[i] + " ");
            //}
            #endregion
            #region Q13
            //Queue<int> queue = new Queue<int>();
            //int.TryParse(Console.ReadLine(), out int n);
            //for (int i = 0; i < n; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int value);
            //    queue.Enqueue(value);
            //}
            //int.TryParse(Console.ReadLine(), out int k);
            //Stack<int> stack = new Stack<int>();
            //for (int i = 0; i < k; i++)
            //{
            //    stack.Push(queue.Dequeue());
            //}
            //while (stack.Count > 0)
            //{
            //    queue.Enqueue(stack.Pop());
            //}
            //int size = queue.Count - k;
            //for (int i = 0; i < size; i++)
            //{
            //    queue.Enqueue(queue.Dequeue());
            //}
            //foreach (int item in queue)
            //{
            //    Console.Write(item + " ");
            //}

            #endregion
        }
    }
}
