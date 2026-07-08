using System;
using System.Collections.Generic;

public class Kata
{
  public static int[] DropWhile(int[] arr, Func<int, bool> pred)
  {
    List<int> resultList = new List<int>();
    bool dropping = true;
    for (int i = 0; i < arr.Length; i++)
    {
      if (pred(arr[i]) && dropping)
      {
        continue;
      }
      else
      {
        dropping = false;
        resultList.Add(arr[i]);
      }
    }
    return resultList.ToArray();
  }
}