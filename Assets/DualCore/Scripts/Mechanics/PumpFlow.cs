using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace DualCore
{
    // One dynamic mesh for the water layers, reflections, spray and air currents.
    public sealed class PumpFlow : MonoBehaviour
    {
        readonly List<Vector3> points=new List<Vector3>(5200);
        readonly List<Color32> colors=new List<Color32>(5200);
        readonly List<int> indices=new List<int>(15000);
        Mesh mesh;
        MeshRenderer view;
        Material currents;
        float t,water,impact=-10,hitX;
        bool wet,onDeck;
        void Awake()
        {
            var go=new GameObject("Pump currents");
            go.transform.SetParent(transform,false);
            mesh=new Mesh{name="Currents"};
            mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            view=go.AddComponent<MeshRenderer>();
            currents=new Material(Resources.Load<Shader>("PumpCurrents"));
            view.sharedMaterial=currents;
            view.sortingOrder=8;
        }
        void OnDestroy(){if(mesh)Destroy(mesh);if(currents)Destroy(currents);}
        void Pair(Vector2 a,Vector2 b,Color first,Color second,bool start)
        {
            int n=points.Count;
            points.Add(a);points.Add(b);
            colors.Add(first);colors.Add(second);
            if(start)return;
            indices.Add(n-2);indices.Add(n-1);indices.Add(n);
            indices.Add(n);indices.Add(n-1);indices.Add(n+1);
        }
        static Color Mist(float a)=>new Color(.66f,.96f,1,a);
        void Spark(float x,float y,float w,float h,Color c)
        {
            for(int j=-2;j<=2;j++){
                float r=1-Abs(j)*.5f;
                var center=new Vector2(x+j*w*.5f,y);
                Pair(center+Vector2.up*h*r,center-Vector2.up*h*r,c,c,j==-2);
            }
        }
        float Wave(float x)
        {
            float dist=Abs(x-hitX);
            float age=t-impact;
            float wake=Exp(-2*age-4*Abs(dist-age*3))*Sin(14*dist-age*35);
            return water+.042f*Sin(x*4+t*2.9f)+.025f*Sin(x*8-t*4.2f)
                +.012f*Sin(x*17+t*5)+.16f*wake;
        }
        void Pool(Vector2 p)
        {
            bool immersed=p.x>100 && p.x<108 && p.y-.48f<water;
            bool riding=Abs(p.x-104)<1.64f && Abs(p.y-water-1.05f)<.09f;
            if((immersed && !wet)||(riding && !onDeck)){
                SoundManager.Play("splash",immersed?.86f:.44f,riding?1.12f:.93f);
                impact=t;
                hitX=riding?(p.x<104?102.65f:105.35f):p.x;
            }
            wet=immersed;onDeck=riding;
            for(int layer=0;layer<3;layer++)
            for(int i=0;i<=144;i++){
                float x=100+i/18f,y=Wave(x);
                var top=new Vector2(x,y);
                if(layer==0)Pair(top,new Vector2(x,-1.55f),new Color(.02f,.66f,.82f,.57f),new Color(.012f,.08f,.23f,.91f),i==0);
                if(layer==1)Pair(top,top-Vector2.up*(.24f+.12f*Sin(x*7+t)),Mist(.42f),Mist(0),i==0);
                if(layer==2)Pair(top+Vector2.up*.016f,top-Vector2.up*(.025f+.012f*Sin(x*18-t*5)),Mist(.95f),Mist(.5f),i==0);
            }
            for(int i=0;i<110;i++){
                float k=Repeat(i*.618f,1),x=100.3f+7.4f*Repeat(i*.347f,1)+.14f*Sin(i+t*2);
                float y=Wave(x)-.07f-k*k*(water+1.42f);
                float shine=(.55f+.45f*Sin(t*4+i*7))*(1-k);
                Spark(x,y,.05f+.24f*shine,.018f,i%4==0?new Color(1,.71f,.39f,shine*.75f):Mist(shine*.7f));
            }
            for(int i=0;i<38;i++){
                float u=Repeat(i*.731f+t*(.17f+.03f*(i%6)),1);
                float x=100.18f+7.64f*Repeat(i*.413f,1)+.09f*Sin(t*4+i);
                float r=.015f+.03f*Repeat(i*.65f,1);
                Spark(x,Lerp(-1.48f,Wave(x),u),r,r*1.28f,Mist(.7f*Sin(PI*u)));
            }
            for(int i=0;i<26;i++){
                float age=t-impact,side=i%2==0?1:-1;
                float x=hitX+side*age*(.32f+i*.083f);
                float h=age*(1.7f+i%6*.62f-8*age);
                if(h>0 && x>100 && x<108)Spark(x,Wave(x)+h,.028f,.045f,Mist(.9f));
                float u=Repeat(i*.39f+t*.8f,1);
                x=104+side*(1.29f+u*.66f);
                Spark(x,Wave(x)+.047f*Sin(i+t*6),.095f,.043f,Mist(1-u));
            }
        }
        void Air(Vector2 p)
        {
            for(int i=0;i<40;i++){
                bool haze=i<12;
                float lane=Repeat(i*.618f,1)*2-1;
                float head=Repeat(t*(.45f+.08f*(i%5))+i*.372f,1.5f);
                for(int j=0;j<=18;j++){
                    float u=j/18f;
                    float v=haze?u:Clamp01(head-(1-u)*(.19f+.065f*(i%5)));
                    float y=4.47f+6.52f*v;
                    float x=113.5f+lane*(1.37f+.47f*v)+(.08f+v*.18f)*Sin(v*8-t*3+i)
                        +.08f*Sin(v*13+t*2);
                    float dx=x-p.x;
                    x+=dx*.63f*Exp(-dx*dx-(p.y-y)*(p.y-y));
                    float a=haze?.19f*Pow(1-v,.85f):.94f*Sin(u*PI)*(.55f+.45f*Sin(v*PI))*Clamp01((1-v)*7);
                    float w=haze?.27f+v*.26f:.018f+.026f*Sin(u*PI);
                    Pair(new Vector2(x-w,y),new Vector2(x+w,y),new Color(.32f,.96f,1,a),Mist(0),j==0);
                }
            }
            // The rim light and low wisps keep the vent readable against the reactor.
            for(int i=0;i<48;i++){
                float u=Repeat(t*(.68f+.05f*(i%6))+i*.372f,1);
                float x=112.1f+2.8f*Repeat(i*.618f,1)+.17f*Sin(u*6+i);
                float y=4.52f+u*(1.22f+.26f*(i%6));
                float w=.09f+u*.32f;
                for(int j=-5;j<=5;j++){
                    float d=j*.2f;
                    float a=(1-d*d)*.14f*(1-u);
                    float h=w*1.75f*(1-d*d);
                    var center=new Vector2(x+d*w,y);
                    Pair(center-Vector2.up*h,center,Mist(0),Mist(a),j==-5);
                }
            }
            for(int i=0;i<14;i++)
                Spark(112.03f+i*.226f,4.5f,.105f,.044f,Mist(.88f));
            for(int i=0;i<80;i++){
                float v=Repeat(i*.421f+t*(.52f+.087f*(i%6)),1);
                float x=113.5f+(Repeat(i*.618f,1)-.5f)*(2.96f+v)+.16f*Sin(t*6+i);
                Spark(x,4.5f+6.1f*v,.012f+i%4*.009f,.025f+i%5*.017f,Mist(.85f*(1-v)));
            }
        }
        public void Draw(Vector2 p,float height)
        {
            view.enabled=p.x>85 && p.x<131;
            if(!view.enabled)return;
            t=Time.time; water=height;
            points.Clear();colors.Clear();indices.Clear();
            Pool(p);
            Air(p);
            mesh.Clear();
            mesh.SetVertices(points);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices,0);
        }
    }
}

