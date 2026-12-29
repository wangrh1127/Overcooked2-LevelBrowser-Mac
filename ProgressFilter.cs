using System;
using UnityEngine;
using UnityEngine.UI;

namespace LevelBrowser
{
    public sealed partial class Browser
    {
        ProgressFilter progressFilter;
        bool Filtering => !GuestView && progressFilter!=ProgressFilter.All;

        bool MatchesProgress(Level level)
        {
            if (!Filtering) return true;
            if (level.IsThroneGroup) return false;
            int slot=LocalSlot(level.StorageId);
            if (!Readable(level,slot)) return false;
            if (level.IsDiy) return MatchesDiy(level.Kitchen);
            var data=GetSlots(level.Pack).Saves[slot]?.GetLevelProgress(level.Index);
            return ProgressRules.Match(progressFilter,data?.Completed==true,data?.ScoreStars??0,
                !level.IsHorde && level.Scene.HasScoreBoundaries);
        }

        bool MatchesDiy(DiyLibrary.Kitchen item)
        {
            int slot=LocalSlot(15);
            if (!diyCatalog.Readable(slot)) return false;
            int stars=diyCatalog.Stars(item,slot);
            return ProgressRules.Match(progressFilter,stars>0,stars,true);
        }

        sealed partial class NativePanel
        {
            T17Button progressButton;
            T17Text progressTitle;
            GameObject progressPrompt;
            readonly T17Button[] progressOptions=new T17Button[3];
            static string Local(string zh,string en) => Words.IsChinese?zh:en;

            static string ProgressName(ProgressFilter filter)
            {
                switch (filter)
                {
                    case ProgressFilter.Uncleared: return Local("未通关","Uncleared");
                    case ProgressFilter.BelowMax: return Local("未满星","Below 4 stars");
                    default: return Local("全部关卡","All levels");
                }
            }

            void CreateProgressFilter(Transform board)
            {
                progressButton=Tab(board,"ProgressFilter","",1116,77,172,true,
                    ()=>browser.Filtering,()=>ShowPrompt(progressPrompt,progressOptions[(int)browser.progressFilter]));
                progressTitle=Require<T17Text>(progressButton.transform,"Title");
                var dialog=CreatePrompt(board,"ProgressPrompt",Local("按当前存档筛选","Current save progress"),360,out progressPrompt);
                for (int i=0;i<progressOptions.Length;i++)
                {
                    var filter=(ProgressFilter)i;
                    progressOptions[i]=Option(dialog,"Progress"+i,ProgressName(filter),42,87+76*i,536,
                        ()=>{ DismissPrompt(); ApplyProgress(filter); },()=>browser.progressFilter==filter);
                }
                LinkOptions(progressOptions,false);
                RefreshProgressFilter();
            }

            void RefreshProgressFilter()
            {
                bool available=!browser.GuestView;
                if (progressButton.gameObject.activeSelf!=available) progressButton.gameObject.SetActive(available);
                if (!available) return;
                Label(progressTitle,browser.Filtering?ProgressName(browser.progressFilter):Local("进度筛选","Progress"));
            }

            void ApplyProgress(ProgressFilter filter)
            {
                if (browser.GuestView) return;
                browser.progressFilter=filter;
                browser.pollAfter=0;
                browser.revision++;
                if (Diy)
                {
                    if (openedSet!=null) dirtyGrid=true;
                }
                else browser.SelectGroup(browser.group);
                RefreshProgressFilter();
            }
        }
    }
}
