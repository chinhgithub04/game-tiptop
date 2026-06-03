using System.Collections.Generic;
using UnityEngine;

public static class YieldCache
{
    private static readonly Dictionary<float, WaitForSeconds> _timeInterval = new Dictionary<float, WaitForSeconds>();

    public static readonly WaitForFixedUpdate WaitForFixedUpdate = new WaitForFixedUpdate();
    public static readonly WaitForEndOfFrame WaitForEndOfFrame = new WaitForEndOfFrame();

    public static WaitForSeconds WaitForSeconds(float seconds)
    {
        if (!_timeInterval.TryGetValue(seconds, out var wfs))
        {
            wfs = new WaitForSeconds(seconds);
            _timeInterval.Add(seconds, wfs);
        }
        return wfs;
    }
}
