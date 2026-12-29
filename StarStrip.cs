using UnityEngine;
using UnityEngine.UI;

namespace LevelBrowser
{
    public sealed partial class Browser
    {
        sealed partial class NativePanel
        {
            // Borrow the game's live sprites once per panel. Never modify the
            // shared textures, load a scene or retain references after closing.
            readonly Sprite[] starArt=new Sprite[3];
            void BindStarArt()
            {
                foreach (var sprite in Resources.FindObjectsOfTypeAll<Sprite>())
                {
                    if (!sprite) continue;
                    switch (sprite.name)
                    {
                        case "UI_ResultsScreen_EmptyStar_01": starArt[0]=sprite; break;
                        case "UI_LoadingScreen_Star_01": starArt[1]=sprite; break;
                        case "UI_LoadingScreen_Star_Platinum_01": starArt[2]=sprite; break;
                        default: continue;
                    }
                    if (starArt[0] && starArt[1] && starArt[2]) break;
                }
                browser.Logger.LogInfo("[Stars] Native sprites: empty="+(bool)starArt[0]+
                    " gold="+(bool)starArt[1]+" platinum="+(bool)starArt[2]);
            }

            sealed class StarStrip
            {
                readonly PanelGraphic plate;
                readonly Sprite[] art;
                readonly Image[] icons;
                readonly PanelGraphic[] fallback;
                internal int Rating { get; private set; }=-1;

                internal StarStrip(Sprite[] sprites,Transform parent,float centerX,float centerY,float scale)
                {
                    art=sprites;
                    bool native=art[0] && art[1] && art[2];
                    plate=Box(parent,"Stars",centerX-62,centerY-18,124,36,16,
                        native?Rgb(0x265e7e,198):Rgb(0x102f47),Rgb(0x103552,232));
                    plate.transform.localScale=new Vector3(scale,scale,1);
                    if (native) icons=new Image[4];
                    else fallback=new PanelGraphic[4];
                    for (int i=0;i<4;i++)
                    {
                        float x=19.25f+i*28.5f;
                        if (native)
                        {
                            var go=new GameObject("Star",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
                            go.layer=parent.gameObject.layer;
                            go.transform.SetParent(plate.transform,false);
                            Place(go.transform,x-16,2,32,32);
                            var image=icons[i]=go.GetComponent<Image>();
                            image.raycastTarget=false;
                            image.preserveAspect=true;
                        }
                        else
                            fallback[i]=Box(plate.transform,"Star",x-13,5,26,26,0,Ice,null,PanelGraphic.Shape.Star);
                    }
                    Show(0,true);
                }

                internal void Center(float x,float y,float scale)
                {
                    Place(plate.transform,x-62,y-18,124,36);
                    plate.transform.localScale=new Vector3(scale,scale,1);
                }

                internal void Show(int count,bool keepEmpty=false)
                {
                    bool visible=keepEmpty||count>0;
                    if (plate.gameObject.activeSelf!=visible) plate.gameObject.SetActive(visible);
                    if (Rating==count) return;
                    Rating=count;
                    for (int i=0;i<4;i++)
                    {
                        int kind=ProgressRules.StarKind(count,i);
                        if (icons!=null)
                        {
                            // The results screen's pale empty slot has less transparent
                            // padding. Match the visible sizes and tint only the UI copy.
                            var image=icons[i];
                            image.sprite=art[kind];
                            image.color=kind==0?Rgb(0x8bb5db,158):Color.white;
                            float size=kind==0?26f:kind==1?36f:38f;
                            image.rectTransform.sizeDelta=new Vector2(size,size);
                        }
                        else if (kind==2) fallback[i].Fill(Color.white,Color.white);
                        else if (kind==1) fallback[i].Fill(Rgb(0xffed6a),Rgb(0xffb119));
                        else fallback[i].Fill(Rgb(0x44617a),Rgb(0x38526b));
                    }
                }
            }
        }
    }
}
