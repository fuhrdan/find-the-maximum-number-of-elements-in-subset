//*****************************************************************************
//** 3020. Find the Maximum Number of Elements in Subset            leetcode **
//*****************************************************************************

int cmpInt(const void* a, const void* b)
{
    int x = *(const int*)a;
    int y = *(const int*)b;

    return (x > y) - (x < y);
}

int getCount(int* values, int* counts, int size, long long target)
{
    int left = 0;
    int right = size - 1;

    while (left <= right)
    {
        int mid = left + (right - left) / 2;

        if ((long long)values[mid] == target)
        {
            return counts[mid];
        }
        else if ((long long)values[mid] < target)
        {
            left = mid + 1;
        }
        else
        {
            right = mid - 1;
        }
    }

    return 0;
}

int maximumLength(int* nums, int numsSize)
{
    qsort(nums, numsSize, sizeof(int), cmpInt);

    int* values = malloc(sizeof(int) * numsSize);
    int* counts = malloc(sizeof(int) * numsSize);

    int uniqueSize = 0;
    int i = 0;
    int retVal = 1;

    while (i < numsSize)
    {
        int value = nums[i];
        int count = 0;

        while (i < numsSize && nums[i] == value)
        {
            count++;
            i++;
        }

        values[uniqueSize] = value;
        counts[uniqueSize] = count;
        uniqueSize++;
    }

    for (i = 0; i < uniqueSize; i++)
    {
        if (values[i] == 1)
        {
            int oddOnes = counts[i];

            if (oddOnes % 2 == 0)
            {
                oddOnes--;
            }

            if (oddOnes > retVal)
            {
                retVal = oddOnes;
            }

            continue;
        }

        long long current = values[i];
        int pairsBeforeCenter = 0;

        while (current <= 1000000000LL)
        {
            int count = getCount(values, counts, uniqueSize, current);

            if (count == 0)
            {
                break;
            }

            int length = (pairsBeforeCenter * 2) + 1;

            if (length > retVal)
            {
                retVal = length;
            }

            if (count < 2)
            {
                break;
            }

            pairsBeforeCenter++;
            current = current * current;
        }
    }

    free(values);
    free(counts);

    return retVal;
}