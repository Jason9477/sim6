using UnityEditor;
using UnityEngine;

// Fills in Inspector fields from builder code.
public static class Wire
{
    public static T Set<T>(T target, params (string field, object value)[] values) where T : Object
    {
        var data = new SerializedObject(target);
        foreach (var (field, value) in values)
        {
            var property = data.FindProperty(field);
            if (property == null)
            {
                throw new System.ArgumentException($"{target.GetType().Name} has no field called {field}");
            }
            if (value is System.Array items)
            {
                property.arraySize = items.Length;
                for (var i = 0; i < items.Length; i++)
                {
                    Put(property.GetArrayElementAtIndex(i), items.GetValue(i));
                }
            }
            else
            {
                Put(property, value);
            }
        }
        data.ApplyModifiedPropertiesWithoutUndo();
        return target;
    }

    static void Put(SerializedProperty property, object value)
    {
        switch (value)
        {
            case null: property.objectReferenceValue = null; break;
            case Object reference: property.objectReferenceValue = reference; break;
            case string words: property.stringValue = words; break;
            case bool flag: property.boolValue = flag; break;
            case int number: property.intValue = number; break;
            case float number: property.floatValue = number; break;
            case Vector3 vector: property.vector3Value = vector; break;
            case LayerMask mask: property.intValue = mask.value; break;
            default: throw new System.ArgumentException("Cannot store " + value.GetType().Name);
        }
    }
}
