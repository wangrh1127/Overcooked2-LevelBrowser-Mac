using System;
using HarmonyLib;
using UnityEngine;

namespace LevelBrowser
{
    public sealed partial class Browser
    {
        // DIYLevel saves from SetScoreData. Do not treat a menu return by itself
        // as a result: quit, picker cancellation and map handoffs also use Restore.
        string diyResultKey;

        [HarmonyPatch(typeof(CoopStarRatingUIController),"SetScoreData")]
        static class TrackDiyResult
        {
            [HarmonyPriority(Priority.Last)]
            static void Postfix()
            {
                var b=instance;
                if (!b||b.returnKey==null||b.round!=null||!Host) return;
                var session=GameUtils.GetGameSession();
                if (session&&session.DLC==15&&session.GameModeKind==GameModes.Kind.Campaign)
                    b.diyResultKey=b.returnKey;
            }
        }

        void OfferNext(string key)
        {
            bool finished=round!=null ? savedRound==round : key!=null&&diyResultKey==key;
            diyResultKey=null;
            if (!finished||!visible||!Host||Frozen||Target?.Key!=key) return;
            var current=Target;
            if (current.IsThroneGroup||EffectiveMode(current)!=GameModes.Kind.Campaign) return;
            Level next;
            if (current.IsDiy)
            {
                var set=current.DiySet;
                var item=ProgressRules.Next(set.Items,k=>k.Key==key,k=>k.Key!=key);
                if (item==null||!diyCatalog.Readable(LocalSlot(15))) return;
                next=Level.FromKitchen(set,item);
            }
            else
            {
                next=ProgressRules.Next(current.Pack.Levels,l=>l.Key==key,
                    l=>!l.IsThroneGroup&&CanLaunchOfficial(l));
                if (next==null) return;
            }
            Logger.LogInfo("[Next] "+key+" -> "+next.Key);
            panel.OfferNext(next);
        }

        sealed partial class NativePanel
        {
            GameObject nextPrompt;
            T17Button nextAction;
            T17Text nextCaption;
            string nextKey;
            void CreateNextPrompt(Transform board)
            {
                var dialog=CreatePrompt(board,"NextKitchenPrompt",Local("继续挑战","Keep cooking"),254,out nextPrompt,720);
                nextCaption=TextAt(dialog,32,76,656,54,30);
                var back=Option(dialog,"BackToGrid",Local("返回选关","Level select"),42,155,306,DismissPrompt);
                nextAction=Option(dialog,"NextKitchen",Local("下一关","Next level"),372,155,306,StartNext);
                LinkOptions(new[]{back,nextAction},true);
            }

            internal void OfferNext(Level next)
            {
                nextKey=next.Key;
                Label(nextCaption,(next.IsDiy?next.DiySet.Name:next.Pack.Name)+"   ·   "+next.Name);
                ShowPrompt(nextPrompt,nextAction);
            }

            void StartNext()
            {
                var key=nextKey;
                DismissPrompt();
                if (key==null||browser.GuestView||!Host||browser.Frozen) return;
                var level=browser.FindKitchen(key);
                if (level==null) return;
                if (level.IsDiy)
                {
                    if (!GoToKitchen(key)) return;
                }
                else
                {
                    if (!browser.CanLaunchOfficial(level)) return;
                    int pack=browser.packs.IndexOf(level.Pack);
                    if (pack<=0) return;
                    if (Diy||browser.group!=pack)
                    {
                        Official(pack);
                        Rebind();
                    }
                    int n=browser.rows.FindIndex(l=>l.Key==key);
                    if (n<0) return;
                    Select(n);
                    browser.KeepVisible();
                    Focus();
                }
                if (browser.Target?.Key!=key) return;
                browser.pollAfter=0;
                Confirm();
            }
        }
    }
}
