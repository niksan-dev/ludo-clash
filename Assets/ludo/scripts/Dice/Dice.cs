
using UnityEngine;

public static class Dice
{
    public static int Roll()
    {
        return Random.Range(1, 7);
    }
}