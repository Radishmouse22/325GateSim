using System.Collections.Generic;
using UnityEngine;

public static class SCurves
{
    /// <summary>
    /// Builds a right-angle "S" (Z-shaped) path between two points:
    /// horizontal to the midpoint, vertical to the end's Y, horizontal to the end.
    /// </summary>
    /// <param name="horizontalFirst">
    /// true: horizontal -> vertical -> horizontal (default).
    /// false: vertical -> horizontal -> vertical.
    /// </param>
    public static List<Vector3> CreateSCurve(Vector2 start, Vector2 end, bool horizontalFirst = true)
    {
        var points = new List<Vector3> { start };

        if (horizontalFirst)
        {
            float midX = (start.x + end.x) / 2f;
            points.Add(new Vector2(midX, start.y)); // go halfway horizontally
            points.Add(new Vector2(midX, end.y));   // go vertically to end's height
        }
        else
        {
            float midY = (start.y + end.y) / 2f;
            points.Add(new Vector2(start.x, midY)); // go halfway vertically
            points.Add(new Vector2(end.x, midY));   // go horizontally to end's X
        }

        points.Add(end);

        return points;
        // return RemoveDegenerateSegments(points);
    }

    // Drops duplicate points that appear when the points are aligned
    // (e.g. same X or same Y), so you don't get zero-length segments.
    private static List<Vector3> RemoveDegenerateSegments(List<Vector3> pts)
    {
        var result = new List<Vector3> { pts[0] };
        for (int i = 1; i < pts.Count; i++)
        {
            if (pts[i] != result[^1])
                result.Add(pts[i]);
        }
        return result;
    }
}