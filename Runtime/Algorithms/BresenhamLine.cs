using System;
using System.Collections.Generic;
using UnityEngine;

// AI-Generated.

/// <summary>
/// Universal Bresenham line traversal for grid-based algorithms
/// (line-of-sight, pixel line rendering, tile previews, etc.).
/// </summary>
public static class BresenhamLine
{
    /// <summary>
    /// Called for every cell on the line.
    /// Return false to stop traversal early.
    /// </summary>
    public delegate bool CellVisitor(int x, int y);

    /// <summary>
    /// Traverses every cell on the line between two grid cells, inclusive.
    /// </summary>
    public static void Traverse(int x0, int y0, int x1, int y1, CellVisitor visitor)
    {
        if (visitor == null)
        {
            throw new ArgumentNullException(nameof(visitor));
        }

        int deltaX = Mathf.Abs(x1 - x0);
        int deltaY = Mathf.Abs(y1 - y0);
        int stepX = x0 < x1 ? 1 : -1;
        int stepY = y0 < y1 ? 1 : -1;
        int error = deltaX - deltaY;
        int x = x0;
        int y = y0;

        while (true)
        {
            if (!visitor(x, y))
            {
                return;
            }

            if (x == x1 && y == y1)
            {
                return;
            }

            int doubledError = error * 2;
            if (doubledError > -deltaY)
            {
                error -= deltaY;
                x += stepX;
            }
            if (doubledError < deltaX)
            {
                error += deltaX;
                y += stepY;
            }
        }
    }

    public static List<Vector2Int> GetCells(int x0, int y0, int x1, int y1)
    {
        var cells = new List<Vector2Int>();
        FillCells(x0, y0, x1, y1, cells);
        return cells;
    }

    public static void FillCells(int x0, int y0, int x1, int y1, List<Vector2Int> cells)
    {
        cells.Clear();
        Traverse(x0, y0, x1, y1, (x, y) =>
        {
            cells.Add(new Vector2Int(x, y));
            return true;
        });
    }

    public static void FillCells(int x0, int y0, int x1, int y1, List<Vector3Int> cells)
    {
        cells.Clear();
        Traverse(x0, y0, x1, y1, (x, y) =>
        {
            cells.Add(new Vector3Int(x, y, 0));
            return true;
        });
    }

    /// <summary>
    /// True if every cell strictly between start and end is free.
    /// The start cell is always skipped; the end cell can be included via <paramref name="checkEndCell"/>.
    /// </summary>
    public static bool IsPathClear(
        int x0, int y0, int x1, int y1,
        Func<int, int, bool> isObstacle,
        bool checkEndCell = false)
    {
        if (isObstacle == null)
        {
            throw new ArgumentNullException(nameof(isObstacle));
        }

        bool clear = true;
        Traverse(x0, y0, x1, y1, (x, y) =>
        {
            if (x == x0 && y == y0)
            {
                return true;
            }
            if (x == x1 && y == y1 && !checkEndCell)
            {
                return true;
            }
            if (isObstacle(x, y))
            {
                clear = false;
                return false;
            }
            return true;
        });
        return clear;
    }
}
