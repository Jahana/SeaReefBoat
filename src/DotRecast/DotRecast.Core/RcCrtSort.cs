using System.Collections.Generic;

namespace DotRecast.Core
{
    // XI: added by this project (not DotRecast, not zlib-licensed upstream code). The order recastnavigation's qsort
    // calls leave equal items in when the C++ server is built with MSVC: neither that qsort nor Array.Sort is stable, so
    // BV items on the same axis value, or holes with the same leftmost corner, come out where the C++ puts them only if
    // the same compares and swaps move them. The behaviour reproduced:
    //   - a range of 8 items or fewer: repeatedly swap the largest (the first of equal ones) to the end of the range;
    //   - a larger range: order its first, middle and last item, take the middle one as the pivot (which follows its
    //     item through later swaps), sweep a cursor up past items <= pivot and one down past items > pivot, swapping
    //     until they cross; then step the low side's end down past items equal to the pivot, and sort both sides, the
    //     smaller side first while the larger one waits.
    public static class RcCrtSort
    {
        private const int SmallRange = 8;

        public static void Sort<T>(T[] items, IComparer<T> comparer) => Sort(items, 0, items.Length, comparer);

        public static void Sort<T>(T[] items, int start, int count, IComparer<T> comparer)
        {
            if (count < 2)
                return;

            var waiting = new Stack<(int First, int Last)>();
            int first = start;
            int last = start + count - 1;
            while (true)
            {
                if (last - first + 1 <= SmallRange)
                {
                    LargestToEnd(items, first, last, comparer);
                }
                else
                {
                    var (lowEnd, highStart) = Partition(items, first, last, comparer);
                    bool lowSide = lowEnd > first;
                    bool highSide = highStart < last;
                    if (lowEnd - first >= last - highStart)
                    {
                        if (lowSide)
                            waiting.Push((first, lowEnd));
                        if (highSide)
                        {
                            first = highStart;
                            continue;
                        }
                    }
                    else
                    {
                        if (highSide)
                            waiting.Push((highStart, last));
                        if (lowSide)
                        {
                            last = lowEnd;
                            continue;
                        }
                    }
                }

                if (waiting.Count == 0)
                    return;
                (first, last) = waiting.Pop();
            }
        }

        // the split of first..last: the low side ends at the returned LowEnd, the high side starts at HighStart
        private static (int LowEnd, int HighStart) Partition<T>(T[] items, int first, int last, IComparer<T> comparer)
        {
            int pivot = first + (last - first + 1) / 2;
            if (comparer.Compare(items[first], items[pivot]) > 0)
                Swap(items, first, pivot);
            if (comparer.Compare(items[first], items[last]) > 0)
                Swap(items, first, last);
            if (comparer.Compare(items[pivot], items[last]) > 0)
                Swap(items, pivot, last);

            int up = first;
            int down = last;
            while (true)
            {
                if (up < pivot)
                {
                    up++;
                    while (up < pivot && comparer.Compare(items[up], items[pivot]) <= 0)
                        up++;
                }

                if (up >= pivot)
                {
                    up++;
                    while (up <= last && comparer.Compare(items[up], items[pivot]) <= 0)
                        up++;
                }

                down--;
                while (down > pivot && comparer.Compare(items[down], items[pivot]) > 0)
                    down--;

                if (down < up)
                    break;

                Swap(items, up, down);
                if (pivot == down)
                    pivot = up;
            }

            // the low side's end, stepped down past the items equal to the pivot
            down++;
            if (pivot < down)
            {
                down--;
                while (down > pivot && comparer.Compare(items[down], items[pivot]) == 0)
                    down--;
            }

            if (pivot >= down)
            {
                down--;
                while (down > first && comparer.Compare(items[down], items[pivot]) == 0)
                    down--;
            }

            return (down, up);
        }

        private static void LargestToEnd<T>(T[] items, int first, int last, IComparer<T> comparer)
        {
            for (; last > first; last--)
            {
                int largest = first;
                for (int i = first + 1; i <= last; i++)
                {
                    if (comparer.Compare(items[i], items[largest]) > 0)
                        largest = i;
                }

                Swap(items, largest, last);
            }
        }

        private static void Swap<T>(T[] items, int a, int b)
        {
            (items[a], items[b]) = (items[b], items[a]);
        }
    }
}
