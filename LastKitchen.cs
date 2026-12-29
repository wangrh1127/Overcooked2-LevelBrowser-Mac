using System;
using BepInEx.Configuration;
using UnityEngine;

namespace LevelBrowser
{
    public sealed partial class Browser
    {
        ConfigEntry<string> lastKitchen;
        ConfigEntry<bool> rememberKitchen;
        string pendingLocation;

        void BindLocation()
        {
            rememberKitchen=Config.Bind("Browser","RememberKitchen",true,
                "Reopen the most recent kitchen in the main menu. Does not select a save or launch a game.");
            lastKitchen=Config.Bind("Browser","LastKitchen","",
                new ConfigDescription("Local menu position",null,ConfigSettings.HiddenTag));
        }

        void TrackLocation(Level level,bool favorite)
        {
            if (level==null || GuestView || !rememberKitchen.Value) return;
            pendingLocation=(favorite?"fav/":"")+level.Key;
        }

        void SaveLocation()
        {
            if (pendingLocation==null || lastKitchen==null || !rememberKitchen.Value) return;
            try
            {
                if (lastKitchen.Value!=pendingLocation) lastKitchen.Value=pendingLocation;
                pendingLocation=null;
            }
            catch (Exception e) { Logger.LogWarning("[Resume] "+e.Message); }
        }

        void OnApplicationQuit() { SaveLocation(); }

        // Resolve an ID in the current catalogue, never a stale array position.
        // Re-enter through the normal UI so lock checks and picker rules still apply.
        Level LastSelection(out bool favorite)
        {
            favorite=false;
            if (!rememberKitchen.Value || GuestView) return null;
            string key=pendingLocation??lastKitchen.Value;
            if (string.IsNullOrEmpty(key)) return null;
            bool fromPins=key.StartsWith("fav/",StringComparison.Ordinal);
            if (fromPins) key=key.Substring(4);
            try
            {
                var level=FindKitchen(key);
                if (level==null) return null;
                favorite=fromPins && pins.Contains(key) && level.CanFavorite;
                return level;
            }
            catch (Exception e) { Logger.LogWarning("[Resume] "+e.Message); return null; }
        }

        sealed partial class NativePanel
        {
            T17Button raised;
            string raisedKey;
            float raisedAt;
            bool noted;

            void AnimateSelection()
            {
                var current=CurrentCard;
                var level=browser.Target;
                if (headerFocused || !current || !current.gameObject.activeInHierarchy ||
                    Selected!=current.gameObject || level==null) current=null;
                string key=current?level.Key:null;
                if (raised!=current || key!=raisedKey)
                {
                    if (raised) raised.transform.localScale=Vector3.one*PaperMotion.Rest;
                    raised=current;
                    raisedKey=key;
                    raisedAt=Time.unscaledTime;
                    noted=false;
                }
                if (!current) return;
                float age=Time.unscaledTime-raisedAt;
                float scale=PaperMotion.Scale(age);
                if (current.transform.localScale.x!=scale) current.transform.localScale=Vector3.one*scale;
                if (!noted && age>=.45f && !browser.Frozen && !browser.GuestView && !browser.mapLaunching)
                {
                    noted=true;
                    browser.TrackLocation(level,!Diy&&browser.group==0&&!browser.TeamPage);
                }
            }
        }
    }
}
