namespace LevelBrowser
{
    internal static class PaperMotion
    {
        // Stay inside the layout cell, including the outermost columns.
        internal const float Rest=.967f;
        internal static float Scale(float seconds)
        {
            if (seconds<=0) return Rest;
            if (seconds>=.24f) return .992f;
            bool rise=seconds<.105f;
            float t=rise?seconds/.105f:(seconds-.105f)/.135f;
            float ease=t*t*(3-2*t);
            return rise?Rest+(1-Rest)*ease:1-.008f*ease;
        }
    }
}
