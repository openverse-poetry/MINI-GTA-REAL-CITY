using UnityEngine;
namespace MiniGTA {
 public class CityGenerator : MonoBehaviour {
  public int blocks=4, seed=2026; public float blockSize=55, roadWidth=12;
  Material Make(Color c){ var s=Shader.Find("Universal Render Pipeline/Lit"); if(s==null)s=Shader.Find("Standard"); var m=new Material(s); m.color=c; return m; }
  void Cube(Transform root,string n,Vector3 size,Vector3 pos,Material mat){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(root,false);g.transform.localScale=size;g.transform.localPosition=pos;g.GetComponent<Renderer>().sharedMaterial=mat;}
  public void Generate(){
   var root=new GameObject("Generated City").transform; root.SetParent(transform,false);
   var road=Make(new Color(.12f,.13f,.15f)); var walk=Make(new Color(.5f,.5f,.48f));
   var palette=new[]{Make(new Color(.4f,.47f,.54f)),Make(new Color(.65f,.58f,.48f)),Make(new Color(.34f,.39f,.44f))};
   Random.InitState(seed); float ext=blocks*blockSize;
   for(int i=-blocks;i<=blocks;i++){float o=i*blockSize; Cube(root,"Road",new Vector3(roadWidth,.15f,ext*2+blockSize),new Vector3(o,-.1f,0),road); Cube(root,"Road",new Vector3(ext*2+blockSize,.15f,roadWidth),new Vector3(0,-.1f,o),road);
    foreach(int side in new[]{-1,1}){Cube(root,"Sidewalk",new Vector3(3,.25f,ext*2+blockSize),new Vector3(o+side*(roadWidth/2+1.5f),0,0),walk);Cube(root,"Sidewalk",new Vector3(ext*2+blockSize,.25f,3),new Vector3(0,0,o+side*(roadWidth/2+1.5f)),walk);}
   }
   for(int x=-blocks;x<blocks;x++)for(int z=-blocks;z<blocks;z++){Vector3 c=new Vector3((x+.5f)*blockSize,0,(z+.5f)*blockSize);for(int k=0;k<Random.Range(2,5);k++){float w=Random.Range(10,19),d=Random.Range(10,19),h=Random.Range(12,50);Vector3 p=c+new Vector3(Random.Range(-15,15),h/2,Random.Range(-15,15));Cube(root,"Building",new Vector3(w,h,d),p,palette[Random.Range(0,palette.Length)]);}}
  }
 }
}