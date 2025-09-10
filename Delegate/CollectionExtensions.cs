using System;
using System.Collections.Generic;
using System.Linq;

public static class CollectionExtensions
{
    public static T GetMax<T>(this IEnumerable<T> collection, Func<T, float> convertToNumber) where T : class
    {
        if (collection == null)
            throw new ArgumentNullException(nameof(collection));

        if (convertToNumber == null)
            throw new ArgumentNullException(nameof(convertToNumber));

        if (!collection.Any())
            return null;

        T maxElement = null;
        float maxValue = float.MinValue;

        foreach (var item in collection)
        {
            float currentValue = convertToNumber(item);
            if (currentValue > maxValue)
            {
                maxValue = currentValue;
                maxElement = item;
            }
        }

        return maxElement;
    }
}