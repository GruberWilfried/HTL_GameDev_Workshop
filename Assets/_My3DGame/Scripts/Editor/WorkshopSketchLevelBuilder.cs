using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MalbersAnimations;
using MalbersAnimations.Scriptables;
using MalbersAnimations.Weapons;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public static class WorkshopSketchLevelBuilder
{
    private const string Source = "Assets/_My3DGame/Scenes/Level2.unity";
    private const string Target = "Assets/_My3DGame/Scenes/Level3 - Glider Descent.unity";
    private const string MeshPath = "Assets/_My3DGame/Scenes/Level3 - Glider Descent Geometry.asset";
    private const string NavPath = "Assets/_My3DGame/Scenes/Level3 - Glider Descent NavMesh.asset";
    private const string Marker = "Temp/GenerateWorkshopSketchLevel";
    private const string VerifyMarker = "Temp/OpenWorkshopSketchLevel";
    private const string Project = "Assets/_My3DGame/";
    private const string Malbers = "Assets/Malbers Animations/";
    private const float Scale = .0205f;
    private const float Deck = .48f;
    private const float Pit = -3.4f;
    private static Material floor, walls, dark, light, spike, grass;
    private static Mesh meshContainer;
    private static int meshIndex;

    [InitializeOnLoadMethod]
    private static void Schedule()
    {
        if (File.Exists(Marker))
            EditorApplication.delayCall += GenerateOnce;
        if (File.Exists(VerifyMarker))
            EditorApplication.delayCall += OpenGeneratedLevel;
    }

    private static void GenerateOnce()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += GenerateOnce;
            return;
        }
        if (!File.Exists(Marker)) return;
        File.Delete(Marker);
        Generate();
    }

    [MenuItem("Tools/Workshop/Generate LEGO Glider Descent Level")]
    public static void Generate()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Target))
        {
            Debug.LogWarning("Glider Descent scene already exists. The generator does not overwrite it.");
            return;
        }
        Scene previous = SceneManager.GetActiveScene();
        Scene scene = default;
        try
        {
            floor = Material("Workshop Floor");
            walls = Material("Workshop Walls");
            dark = Material("Workshop Dark Blue");
            light = Material("Workshop Light Blue");
            spike = Material("Workshop Spikes");
            grass = Material("green");
            if (!AssetDatabase.CopyAsset(Source, Target))
                throw new InvalidOperationException("Could not copy Level2.");
            scene = EditorSceneManager.OpenScene(Target, OpenSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "Workshop Room")
                    Object.DestroyImmediate(root);
            meshContainer = new Mesh { name = "Generated level geometry" };
            AssetDatabase.CreateAsset(meshContainer, MeshPath);
            meshIndex = 0;
            var level = Group("Glider Descent - LEGO layout", null);
            var first = Group("01 - Spawn and sword platform chamber", level);
            var arena = Group("02 - Melee chamber", level);
            var hall = Group("03 - Destroyable obstacle corridor", level);
            var bow = Group("04 - Bow and ranged platform chamber", level);
            var exit = Group("05 - Glider pickup corridor", level);
            var outside = Group("06 - Grassland glider descent", level);

            // Polygons follow the outline of the photographed LEGO sketch.
            var a = Poly(375,350, 650,350, 675,620, 740,740, 900,830, 1190,900, 1540,960, 1540,1080, 1540,1300, 1500,1460, 1250,1460, 980,1400, 720,1320, 500,1160, 365,990, 330,800, 325,680);
            Room(first, a, Pit, true, 7);
            Platform(first, "Start platform", 500,470, 240,260, dark);
            var marker = Group("Player Spawnpoint", first);
            marker.position = P(500,470,Deck+.08f);
            marker.rotation = Quaternion.LookRotation(Vector3.forward * -1 + Vector3.right * .2f);
            marker.gameObject.AddComponent<WorkshopSketchSpawn>();
            Platform(first,"Jump platform A1",555,740,135,135,light,-24);
            Platform(first,"Jump platform A2",690,900,140,140,light,37);
            Platform(first,"Jump platform A3",840,1040,135,135,light,-12);
            Platform(first,"Sword landing deck",1270,1150,480,250,dark,-8);
            Prefab("Sword pickup", Malbers+"Common/Prefabs/Weapons/Collectables/Sword Collectable.prefab", first, P(1160,1120,Deck+.12f));

            var b = Poly(1540,1080, 1650,1100, 1750,1180, 1790,1320, 1800,1450, 1910,1470, 2060,1510, 2080,2170, 1820,2140, 1600,2120, 1420,2080, 1420,1900, 1420,1600, 1630,1450, 1650,1350, 1540,1300);
            Room(arena,b,Deck,false,10,15);
            Obstacle(arena,"Destroyable obstacle 01 - sword gate",1560,1180, 2.15f,3.2f);
            Enemy(arena,"Melee enemy 01",1580,1675,Deck,false,null);
            Enemy(arena,"Melee enemy 02",1815,1625,Deck,false,null);
            Enemy(arena,"Melee enemy 03",1870,1880,Deck,false,null);

            var c = Poly(620,1480, 745,1478, 830,1510, 900,1580, 940,1700, 1000,1790, 1110,1840, 1270,1900, 1420,1900, 1420,2080, 1240,2100, 1100,2070, 970,2010, 870,1920, 840,1840, 830,1750, 770,1700, 700,1690, 620,1720);
            Room(hall,c,Deck,false,8,18);
            Obstacle(hall,"Destroyable obstacle 02",1410,2010,2.1f,2.6f);
            Obstacle(hall,"Destroyable obstacle 03",1040,1925,2.3f,2.7f);
            Obstacle(hall,"Destroyable obstacle 04",695,1585,2.2f,2.6f);

            var d = Poly(50,1425, 210,1360, 350,1290, 455,1310, 550,1370, 620,1480, 620,1720, 640,1920, 640,2210, 800,2250, 920,2320, 1010,2420, 1040,2540, 990,2675, 920,2760, 795,2820, 640,2820, 640,2920, 440,2910, 270,2910, 90,2880, 50,2300, 40,1800);
            Room(bow,d,Pit,true,5,18);
            Platform(bow,"Bow landing platform",400,1570,260,250,dark,-4);
            // A short solid threshold bridges the corridor to the bow landing.
            Platform(bow,"Bow chamber threshold",560,1595,140,155,dark);
            Prefab("Bow pickup",Project+"Prefabs/Setup/Bow Collectable.prefab",bow,P(400,1570,Deck+.12f));
            Platform(bow,"Jump platform B1",455,1860,135,135,light,5);
            Platform(bow,"Jump platform B2",295,1980,135,135,light,10);
            Platform(bow,"Jump platform B3",210,2190,135,135,light,-4);
            Platform(bow,"Long traversal deck",280,2600,135,600,dark);
            Platform(bow,"Exit threshold",350,2870,190,120,dark);
            var ranged1=Platform(bow,"Ranged platform 01",800,2430,235,240,dark,-4);
            var ranged2=Platform(bow,"Ranged platform 02",775,2670,235,235,dark,-4);
            Enemy(bow,"Ranged enemy 01",800,2430,Deck,true,ranged1.GetComponent<BoxCollider>());
            Enemy(bow,"Ranged enemy 02",775,2670,Deck,true,ranged2.GetComponent<BoxCollider>());

            var e = Poly(270,2910, 440,2910, 420,3110, 485,3160, 725,3170, 1100,3130, 1150,2680, 1550,2680, 1550,3400, 1350,3380, 1090,3340, 830,3320, 635,3300, 350,3330, 280,3260);
            Room(exit,e,Deck,false,0,7);
            Prefab("Glider pickup",Malbers+"Animal Controller/Human/States/PickUp Glider.prefab",exit,P(1320,3040,Deck+.12f));
            // Low, jumpable wall at the dotted line. Upper ledge and an 18 m drop to grass.
            Wall(exit,"Jumpable glider wall",P(1550,2680,Deck),P(1550,3400,Deck),Deck,1.05f,.65f);
            var ledge=Poly(1550,2460, 1780,2460, 1780,3400, 1550,3400);
            Floor(outside,"Upper grass launch ledge",ledge,Deck,grass);
            Box(outside,"Cliff face",P(1780,2930,-8.7f),new Vector3(.9f,18.3f,19.3f),walls);
            Box(outside,"Grassland landing",P(2560,2930,-18.5f),new Vector3(32,1,25),grass);
            Box(outside,"Grassland approach",P(3360,2930,-18.7f),new Vector3(12,1,25),grass);
            var treePath=Project+"Prefabs/TreeV2.prefab";
            float[,] trees={{2190,2520},{2480,2550},{2850,2510},{2430,3370},{2820,3340},{3200,3210},{3190,2660}};
            for(int i=0;i<trees.GetLength(0);i++)
                Prefab("Grassland tree "+(i+1),treePath,outside,P(trees[i,0],trees[i,1],-18f),Quaternion.Euler(0,i*53,0));
            var finish = Group("Grassland landing point", outside);
            finish.position = P(2630,2930,-18f);

            // Bake the native navigation mesh for the three melee guards.
            var surface = arena.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
            if (surface.navMeshData != null && !AssetDatabase.Contains(surface.navMeshData))
                AssetDatabase.CreateAsset(surface.navMeshData, NavPath);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            EditorSceneManager.CloseScene(scene,true);
            if(previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            var result=AssetDatabase.LoadAssetAtPath<SceneAsset>(Target);
            Selection.activeObject=result;
            EditorGUIUtility.PingObject(result);
            Debug.Log("Generated Glider Descent scene (LEGO layout): "+Target);
        }
        catch(Exception ex)
        {
            Debug.LogException(ex);
            if(scene.IsValid() && scene.isLoaded) EditorSceneManager.CloseScene(scene,true);
            if(previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
        }
    }


    [MenuItem("Tools/Workshop/Open LEGO Glider Descent Level")]
    public static void OpenGeneratedLevel()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += OpenGeneratedLevel;
            return;
        }
        if (File.Exists(VerifyMarker)) File.Delete(VerifyMarker);
        var scene = SceneManager.GetSceneByPath(Target);
        if (!scene.isLoaded) scene=EditorSceneManager.OpenScene(Target,OpenSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        var level=scene.GetRootGameObjects().Single(root=>root.name=="Glider Descent - LEGO layout");
        var obstacles=level.GetComponentsInChildren<WorkshopSketchObstacle>(true);
        foreach(var obstacle in obstacles)
        {
            var stat=obstacle.GetComponent<Stats>().stats[0];
            stat.RegenRate=new FloatReference(0);
            stat.DegenRate=new FloatReference(0);
            obstacle.GetComponent<MDamageable>().IgnoreDamagerReaction=true;
            EditorUtility.SetDirty(obstacle.GetComponent<Stats>());
            EditorUtility.SetDirty(obstacle.GetComponent<MDamageable>());
        }
        foreach(var guard in level.GetComponentsInChildren<WorkshopSketchArcher>(true))
            foreach(var agent in guard.GetComponentsInChildren<UnityEngine.AI.NavMeshAgent>(true)) agent.enabled=false;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        var old=SceneManager.GetSceneByPath(Source);
        if(old.isLoaded && !old.isDirty) EditorSceneManager.CloseScene(old,true);
        Selection.activeGameObject=level;
        if(SceneView.lastActiveSceneView)
        {
            SceneView.lastActiveSceneView.LookAt(new Vector3(15,0,-28),Quaternion.Euler(90,0,0),47,true,true);
            SceneView.lastActiveSceneView.Repaint();
        }
        var archerCount=level.GetComponentsInChildren<WorkshopSketchArcher>(true).Length;
        var zoneCount=level.GetComponentsInChildren<BoxCollider>(true).Count(c=>c.isTrigger&&c.gameObject.name=="Death strip");
        Debug.Log($"Glider Descent verification: {obstacles.Length} breakables, {archerCount} ranged guards, {zoneCount} spike death strips, {level.GetComponentsInChildren<MeshCollider>(true).Length} mesh colliders.");
    }
    private static Material Material(string name) =>
        AssetDatabase.LoadAssetAtPath<Material>(Project+"Materials/"+name+".mat")
        ?? throw new InvalidOperationException("Missing material: "+name);
    private static Vector3 P(float x,float y,float height) => new((x-500)*Scale,height,(470-y)*Scale);
    private static Vector2[] Poly(params float[] coords)
    {
        var p=new Vector2[coords.Length/2];
        for(int i=0;i<p.Length;i++) {var v=P(coords[i*2],coords[i*2+1],0);p[i]=new Vector2(v.x,v.z);}
        return p;
    }
    private static Transform Group(string name,Transform parent)
    {
        var g=new GameObject(name); if(parent)g.transform.SetParent(parent,false);return g.transform;
    }
    private static GameObject Box(Transform parent,string name,Vector3 pos,Vector3 size,Material mat,float angle=0)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=name;go.transform.SetParent(parent,false);
        go.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,angle,0));
        go.transform.localScale=size;go.GetComponent<MeshRenderer>().sharedMaterial=mat;
        return go;
    }
    private static GameObject Platform(Transform parent,string name,float x,float y,float w,float h,Material mat,float angle=0)
        => Box(parent,name,P(x,y,(Pit+Deck)*.5f),new Vector3(w*Scale,Deck-Pit,h*Scale),mat,angle);
    private static GameObject Prefab(string name,string path,Transform parent,Vector3 pos,Quaternion rotation=default)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if(!prefab) throw new InvalidOperationException("Missing prefab: "+path);
        var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);
        go.name=name;go.transform.SetPositionAndRotation(pos,rotation==default?Quaternion.identity:rotation);
        return go;
    }
    private static void Room(Transform parent,Vector2[] poly,float top,bool spikes,params int[] openings)
    {
        Floor(parent,spikes?"Pit floor":"Solid ground",poly,top,floor);
        var border=Group("Walls",parent);
        for(int i=0;i<poly.Length;i++)
        {
            if(openings.Contains(i)) continue;
            var a=poly[i];var b=poly[(i+1)%poly.Length];
            Wall(border,"Wall "+(i+1).ToString("00"),new Vector3(a.x,top,a.y),new Vector3(b.x,top,b.y), top,6f-top,.66f);
        }
        if(spikes) Spikes(parent,poly,top);
    }
    private static void Wall(Transform parent,string name,Vector3 a,Vector3 b,float baseY,float height,float width)
    {
        Vector3 diff=b-a;
        Vector3 center=(a+b)*.5f;center.y=baseY+height*.5f;
        Box(parent,name,center,new Vector3(diff.magnitude+width*.5f,height,width),walls,-Mathf.Atan2(diff.z,diff.x)*Mathf.Rad2Deg);
    }
    private static void SaveMesh(Mesh mesh)
    {
        mesh.name=(++meshIndex).ToString("00")+" - "+mesh.name;
        AssetDatabase.AddObjectToAsset(mesh,meshContainer);
    }
    private static GameObject MeshObject(Transform parent,string name,List<Vector3> v,List<int> t,Material mat,bool collider)
    {
        var mesh=new Mesh{name=name,indexFormat=v.Count>65535?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16};
        mesh.SetVertices(v);mesh.SetTriangles(t,0);mesh.SetUVs(0,v.Select(p=>new Vector2(p.x,p.z)).ToList());mesh.RecalculateNormals();mesh.RecalculateBounds();
        SaveMesh(mesh);
        var o=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));o.transform.SetParent(parent,false);
        o.GetComponent<MeshFilter>().sharedMesh=mesh;o.GetComponent<MeshRenderer>().sharedMaterial=mat;
        if(collider)o.AddComponent<MeshCollider>().sharedMesh=mesh;
        return o;
    }
    private static float Cross(Vector2 a,Vector2 b,Vector2 c)=>(b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x);
    private static bool Inside(Vector2 p,Vector2[] poly)
    {
        bool inside=false;
        for(int i=0,j=poly.Length-1;i<poly.Length;j=i++)
        {
            var a=poly[i];var b=poly[j];
            if((a.y>p.y)!=(b.y>p.y)&&p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;
        }
        return inside;
    }
    private static void Floor(Transform parent,string name,Vector2[] poly,float top,Material mat)
    {
        var verts=poly.Select(p=>new Vector3(p.x,top,p.y)).ToList();
        var indices=Enumerable.Range(0,poly.Length).ToList();
        float area=0;for(int i=0;i<poly.Length;i++){var a=poly[i];var b=poly[(i+1)%poly.Length];area+=a.x*b.y-b.x*a.y;}
        if(area>0)indices.Reverse();
        var tris=new List<int>();int guard=0;
        while(indices.Count>3 && guard++<poly.Length*poly.Length)
        {
            bool ear=false;
            for(int i=0;i<indices.Count;i++)
            {
                int a=indices[(i+indices.Count-1)%indices.Count],b=indices[i],c=indices[(i+1)%indices.Count];
                if(Cross(poly[a],poly[b],poly[c])>=-.00001f)continue;
                bool contained=false;
                foreach(int j in indices)
                {
                    if(j==a||j==b||j==c)continue;
                    if(Cross(poly[a],poly[b],poly[j])<=0&&Cross(poly[b],poly[c],poly[j])<=0&&Cross(poly[c],poly[a],poly[j])<=0){contained=true;break;}
                }
                if(contained)continue;
                tris.AddRange(new[]{a,b,c});indices.RemoveAt(i);ear=true;break;
            }
            if(!ear)throw new InvalidOperationException("Invalid floor polygon: "+name);
        }
        if(indices.Count==3)tris.AddRange(indices);
        MeshObject(parent,name,verts,tris,mat,true);
    }
    private static void Spikes(Transform parent,Vector2[] poly,float top)
    {
        var group=Group("Spike hazard",parent);
        var v=new List<Vector3>();var t=new List<int>();float step=.8f;
        float xmin=poly.Min(p=>p.x),xmax=poly.Max(p=>p.x),zmin=poly.Min(p=>p.y),zmax=poly.Max(p=>p.y);
        for(float z=zmin+step*.5f;z<zmax;z+=step)
        {
            float run=float.NaN;
            for(float x=xmin+step*.5f;x<=xmax+step;x+=step)
            {
                bool inside=x<xmax&&Inside(new Vector2(x,z),poly);
                if(inside)
                {
                    if(float.IsNaN(run))run=x;
                    int i=v.Count;float r=.27f;
                    v.AddRange(new[]{new Vector3(x-r,top,z-r),new Vector3(x+r,top,z-r),new Vector3(x+r,top,z+r),new Vector3(x-r,top,z+r),new Vector3(x,top+.72f,z)});
                    t.AddRange(new[]{i,i+4,i+1,i+1,i+4,i+2,i+2,i+4,i+3,i+3,i+4,i});
                }
                else if(!float.IsNaN(run))
                {
                    float length=x-run;
                    var zone=Prefab("Death strip",Project+"Prefabs/Zone Death.prefab",group,new Vector3((run+x-step)*.5f,top,z));
                    var col=zone.GetComponentInChildren<BoxCollider>();
                    col.center=new Vector3(0,.35f,0);col.size=new Vector3(length,.75f,step);
                    foreach(var renderer in zone.GetComponentsInChildren<Renderer>(true))renderer.enabled=false;
                    foreach(var canvas in zone.GetComponentsInChildren<Canvas>(true))canvas.enabled=false;
                    run=float.NaN;
                }
            }
        }
        MeshObject(group,"Visible spike field",v,t,spike,false);
    }
    private static void Obstacle(Transform parent,string name,float x,float y,float width,float height)
    {
        // Malbers damage system; a health stat and its empty event make this a real breakable.
        var o=Box(parent,name,P(x,y,Deck+height*.5f),new Vector3(width,height,1.6f),walls);
        var health=AssetDatabase.LoadAssetAtPath<StatID>(Malbers+"Common/Scriptable Assets/IDs/StatID/Health.asset");
        var stats=o.AddComponent<Stats>();
        stats.stats.Add(new Stat { ID=health, value=new FloatReference(35),maxValue=new FloatReference(35),minValue=new FloatReference(0),RegenRate=new FloatReference(0),DegenRate=new FloatReference(0) });
        var damage=o.AddComponent<MDamageable>();damage.stats=stats;damage.events=new MDamageable.DamagerEvents();damage.IgnoreDamagerReaction=true;
        var breaker=o.AddComponent<WorkshopSketchObstacle>();
        UnityEventTools.AddPersistentListener(damage.events.OnStatEmpty,breaker.Break);
    }
    private static void Enemy(Transform parent,string name,float x,float y,float height,bool ranged,BoxCollider deck)
    {
        var e=Prefab(name,Project+"Prefabs/Steve AI Variant.prefab",parent,P(x,y,height+.05f),Quaternion.Euler(0,ranged?-90:180,0));
        var manager=e.GetComponentInChildren<MWeaponManager>(true);
        var weapon=AssetDatabase.LoadAssetAtPath<GameObject>(Malbers+"Common/Prefabs/Weapons/"+(ranged?"Bow Main":"Sword")+".prefab");
        if(manager)
        {
            var so=new SerializedObject(manager);
            var prop=so.FindProperty("startWeapon.ConstantValue");
            if(prop!=null){prop.objectReferenceValue=weapon;so.ApplyModifiedPropertiesWithoutUndo();}
        }
        if(ranged)
        {
            foreach(var behaviour in e.GetComponentsInChildren<MonoBehaviour>(true))
                if(behaviour && (behaviour.GetType().Name=="MAnimalAIControl"||behaviour.GetType().Name=="MAnimalBrain"))behaviour.enabled=false;
            foreach(var agent in e.GetComponentsInChildren<UnityEngine.AI.NavMeshAgent>(true)) agent.enabled=false;
            e.AddComponent<WorkshopSketchArcher>();
            var boundary=e.AddComponent<WorkshopPlatformBoundary>();
            var serialized=new SerializedObject(boundary);serialized.FindProperty("platform").objectReferenceValue=deck;serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}





