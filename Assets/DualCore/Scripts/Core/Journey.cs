using UnityEngine;

namespace DualCore
{
    // Zero time means no clear yet. Gem slots follow map spawn order, then the five quest rewards.
    public static class Journey
    {
        public static int Quality {get;private set;}
        public static float Shake {get;private set;}
        static string Prefix(bool second)=>second?"DualCore.v1.Energy.":"DualCore.v1.Factory.";
        internal static void Forget(bool second){
            var prefix=Prefix(second);
            PlayerPrefs.DeleteKey(prefix+"cs");
            PlayerPrefs.DeleteKey(prefix+"stars");
            PlayerPrefs.DeleteKey(prefix+"gems");
        }
        public static int Total(bool second)=>second?10:18;
        public static int Best(bool second)=>Mathf.Max(0,PlayerPrefs.GetInt(Prefix(second)+"cs"));
        public static int Stars(bool second)=>Mathf.Clamp(PlayerPrefs.GetInt(Prefix(second)+"stars"),0,3);
        public static int Found(bool second){
            int mask=PlayerPrefs.GetInt(Prefix(second)+"gems"),count=0;
            for(int i=0;i<Total(second);i++)count+=(mask>>i)&1;
            return count;
        }
        public static string Stamp(int cs)=>cs<=0?"--:--.--":$"{cs/6000:00}:{cs/100%60:00}.{cs%100:00}";
        public static void Remember(bool second,int slot,int amount=1){
            var key=Prefix(second)+"gems";
            int old=PlayerPrefs.GetInt(key);
            int next=old|(((1<<amount)-1)<<slot);
            if(old==next)return;
            PlayerPrefs.SetInt(key,next);
            PlayerPrefs.Save();
        }
        public static bool Clear(bool second,int time,int stars){
            int best=Best(second);
            bool faster=best==0 || time<best;
            if(faster)PlayerPrefs.SetInt(Prefix(second)+"cs",time);
            if(stars>Stars(second))PlayerPrefs.SetInt(Prefix(second)+"stars",stars);
            PlayerPrefs.Save();
            return faster;
        }
        public static void Read(){
            Quality=Mathf.Clamp(PlayerPrefs.GetInt("DualCore.Detail",2),0,2);
            Shake=Mathf.Clamp01(PlayerPrefs.GetFloat("DualCore.Shake",1));
        }
        public static void Detail(int q){
            Quality=Mathf.Clamp(q,0,2);
            PlayerPrefs.SetInt("DualCore.Detail",Quality);
        }
        public static void Vibration(float value){
            Shake=Mathf.Clamp01(value);
            PlayerPrefs.SetFloat("DualCore.Shake",Shake);
        }
    }
}
