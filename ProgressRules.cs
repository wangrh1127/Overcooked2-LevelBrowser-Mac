using System;
using System.Collections.Generic;

namespace LevelBrowser
{
    internal enum ProgressFilter { All, Uncleared, BelowMax }

    internal static class ProgressRules
    {
        internal static bool Match(ProgressFilter filter, bool completed, int stars, bool rated)
        {
            switch (filter)
            {
                case ProgressFilter.Uncleared: return !completed;
                case ProgressFilter.BelowMax: return rated && stars < 4;
                default: return true;
            }
        }

        // 0 = empty, 1 = gold, 2 = white.
        internal static int StarKind(int count,int index) => index>=count?0:index==3?2:1;

        // Never wrap, switch packs or infer a successor if a pack was replaced.
        internal static T Next<T>(List<T> levels,Predicate<T> current,Predicate<T> eligible) where T:class
        {
            int at=levels.FindIndex(current);
            if (at<0) return null;
            for (int i=at+1;i<levels.Count;i++) if (eligible(levels[i])) return levels[i];
            return null;
        }
    }
}
