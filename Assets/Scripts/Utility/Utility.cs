using UnityEngine;

public class Utility
{
    public static T[,] Clone2DArray<T>(T[,] original) where T : ScriptableObject
    {
        return (T[,])original.Clone();
    }
}
