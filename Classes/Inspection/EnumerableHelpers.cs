using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CheatMenu.Classes.Inspection;

public static class EnumerableHelpers
{
    public static bool SetElement(object collectionObj, int index, object newValue)
    {
        if (collectionObj == null) return false;

        Type type = collectionObj.GetType();

        // IList (List<T>, arrays)
        if (collectionObj is IList list)
        {
            if (index >= 0 && index < list.Count)
            {
                list[index] = newValue;
                return true;
            }
            return false;
        }

        // HashSet<T> or ICollection<T>
        Type elementType = GetEnumerableElementType(type);
        MethodInfo removeMethod = type.GetMethod("Remove") ??
                                  type.GetInterfaces()
                                      .Select(i => i.GetMethod("Remove"))
                                      .FirstOrDefault(m => m != null);
        MethodInfo addMethod = type.GetMethod("Add") ??
                               type.GetInterfaces()
                                   .Select(i => i.GetMethod("Add"))
                                   .FirstOrDefault(m => m != null);

        if (removeMethod != null && addMethod != null)
        {
            var enumerable = ((IEnumerable)collectionObj).Cast<object>().ToList();
            if (index < 0 || index >= enumerable.Count) return false;

            object oldElement = enumerable[index];
            removeMethod.Invoke(collectionObj, new[] { oldElement });
            addMethod.Invoke(collectionObj, new[] { newValue });
            return true;
        }

        // Cannot modify
        return false;
    }

    public static Type GetEnumerableElementType(Type type)
    {
        if (type.IsArray)
            return type.GetElementType();

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            return type.GetGenericArguments()[0];

        Type iface = type.GetInterfaces()
                         .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));

        return iface?.GetGenericArguments()[0];
    }
}
