using UnityEngine;
namespace DualCore
{
    [DefaultExecutionOrder(200)]
    public class FactoryArt : MonoBehaviour
    {
        public enum Part { Wood, Iron, Beacon, Gem, Chip, Core, Glove, Ladder, Rope, Deck, Grate, Wall, Pipe, Exit, Gate, Plate, Spikes, Wheel, Rotor, Casing, Pump, Spring }
        readonly Sprite[] parts=new Sprite[22];
        readonly SpriteRenderer[] views=new SpriteRenderer[6];
        float[] borders={-2,34,52,85,104,138,178};
        Camera cam;

        static Sprite Cut(Texture2D t,int x,int y,int w,int h)
        {
            return Sprite.Create(t,new Rect(x,t.height-y-h,w,h),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
        }
        void Awake()
        {
            var t=Resources.Load<Texture2D>("Props");
            var steel=Resources.Load<Texture2D>("Steel");
            bool second=LevelBuilder.Second;
            var vista=Resources.Load<Texture2D>(second?"EnergyVista":"Vista");
            if(second)borders=new float[]{-2,34,83,186};
            parts[0]=Cut(t,44,30,359,366);
            parts[1]=Cut(t,442,29,372,366);
            parts[2]=Cut(t,936,12,200,391);
            parts[3]=Cut(t,72,426,296,390);
            parts[4]=Cut(t,440,437,370,363);
            parts[5]=Cut(t,846,432,380,374);
            parts[6]=Cut(t,65,829,309,406);
            parts[7]=Cut(t,468,858,319,316);
            parts[8]=Cut(t,1001,906,64,171);
            parts[9]=Cut(steel,0,3,1254,310);
            parts[10]=Cut(steel,0,318,1254,310);
            parts[11]=Cut(steel,0,631,1254,309);
            parts[12]=Cut(steel,0,944,1254,310);
            var machine=Resources.Load<Texture2D>("Mechanisms");
            parts[13]=Cut(machine,22,30,590,743);
            var shop=Resources.Load<Texture2D>("Workshop");
            parts[14]=Cut(shop,598,516,340,475);
            parts[15]=Cut(shop,30,690,448,92);
            parts[17]=Cut(shop,46,36,410,422);
            parts[18]=Cut(shop,544,23,438,442);
            parts[19]=Cut(shop,1046,16,460,456);
            parts[20]=Cut(shop,1038,549,487,386);
            parts[21]=Cut(shop,30,781,448,92);
            parts[16]=Cut(machine,640,868,608,289);
            for(int i=0;i<borders.Length-1;i++){
                var go=new GameObject("Panorama "+(i+1));
                go.transform.SetParent(transform,false);
                var scene=second?Cut(vista,3,i==0?3:i==1?373:745,1248,i==2?504:360):Cut(vista,3+887*(i%2),3+296*(i/2),880,288);
                views[i]=Art.AddSprite(go,scene,Color.white,-110+i);
            }
        }
        void LateUpdate()
        {
            if(!cam)cam=Camera.main;
            if(!cam)return;
            Vector3 eye=cam.transform.position;
            float h=cam.orthographicSize*2+2;
            float w=Mathf.Max(h*3.05f,cam.aspect*cam.orthographicSize*2+10);
            for(int i=0;i<borders.Length-1;i++){
                float a=i==0?1:Mathf.SmoothStep(0,1,Mathf.InverseLerp(borders[i]-3,borders[i]+3,eye.x));
                var view=views[i];
                view.enabled=a>0 && (i==borders.Length-2 || eye.x<borders[i+1]+3);
                if(!view.enabled)continue;
                float shift=Mathf.Clamp((eye.x-(borders[i]+borders[i+1])*.5f)*.24f,-4.8f,4.8f);
                if(i==5)shift=Mathf.Min((w-cam.aspect*cam.orthographicSize*2)/2-.1f,7.8f+shift*.48f);
                float dy=i==5?.85f:Mathf.Clamp((eye.y-12)*.065f,-.94f,.94f);
                view.transform.position=new Vector3(eye.x-shift,eye.y-dy,0);
                view.transform.localScale=new Vector3(w/view.sprite.bounds.size.x,h/view.sprite.bounds.size.y,1);
                view.color=new Color(.57f,.61f,.69f,a);
            }
        }
        public SpriteRenderer Place(Transform parent,Part part,float x,float y,float w,float h,int order)
        {
            var go=new GameObject(part.ToString());
            go.transform.SetParent(parent,false);
            go.transform.localPosition=new Vector3(x,y,0);
            var sprite=parts[(int)part];
            go.transform.localScale=new Vector3(w/sprite.bounds.size.x,h/sprite.bounds.size.y,1);
            return Art.AddSprite(go,sprite,Color.white,order);
        }
        public void Deck(Transform parent,float w,float h,bool grate=false)
        {
            float cap=Mathf.Min(h,.64f);
            int count=Mathf.Max(1,Mathf.RoundToInt(w/(grate?2.5f:3.6f)));
            float step=w/count;
            int rows=Mathf.CeilToInt((h-cap)/1.65f);
            for(int i=0;i<count;i++){
                float x=(i+.5f)*step-w/2;
                Place(parent,grate?Part.Grate:Part.Deck,x,(h-cap)/2,step+.006f,cap,1);
                for(int j=0;j<rows;j++){
                    float depth=(h-cap)/rows;
                    var sr=Place(parent,j%3==0?Part.Pipe:Part.Wall,x,h/2-cap-(j+.5f)*depth,step+.006f,depth+.01f,0);
                    sr.color=new Color(.65f,.68f,.75f);
                }
            }
        }
        void OnDestroy(){
            foreach(var s in parts)if(s)Destroy(s);
            foreach(var v in views)if(v && v.sprite)Destroy(v.sprite);
        }
    }
}
