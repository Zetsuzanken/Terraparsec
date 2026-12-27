using System.Collections.Generic;
using UnityEngine;

// Single owner of pausing: the game stays paused while anything holds a pause.
public static class GameState
{
    private static readonly HashSet<string> holders = new();

    public static bool IsBlocked => holders.Count > 0;

    public static void Block(string holder)
    {
        _ = holders.Add(holder);
        Time.timeScale = 0;
    }

    public static void Release(string holder)
    {
        _ = holders.Remove(holder);
        Time.timeScale = IsBlocked ? 0 : 1;
    }

    public static void Reset()
    {
        holders.Clear();
        Time.timeScale = 1;
    }
}
