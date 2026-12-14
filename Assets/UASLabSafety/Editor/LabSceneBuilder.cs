using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using LabGuard;
public static class LabSceneBuilder
{
    public const string ScenePath="Assets/UASLabSafety/Scenes/Lab_Utama.unity";
    const string Root="Assets/UASLabSafety/";
    static Material maroon,white,green,yellow,blue,metal;
    static Transform content;
    [MenuItem("Tools/Lab Safety/Build UAS Scene")]
    public static void Build()
    {
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        // Existing serialized scenes are opened, never silently overwritten by the builder.
        if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);Validate();return;}
        foreach(string folder in new[]{"Scenes","Materials","Prefabs","Configuration"})Directory.CreateDirectory(Root+folder);
        AssetDatabase.Refresh();
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/_Laboratory.unity");
        foreach(var root in scene.GetRootGameObjects())
        {
            foreach(var script in root.GetComponentsInChildren<MonoBehaviour>(true))if(script)UnityEngine.Object.DestroyImmediate(script);
            foreach(var c in root.GetComponentsInChildren<Camera>(true))c.enabled=false;
            foreach(var c in root.GetComponentsInChildren<AudioListener>(true))c.enabled=false;
            foreach(var c in root.GetComponentsInChildren<AudioSource>(true))c.enabled=false;
            foreach(var c in root.GetComponentsInChildren<Canvas>(true))c.gameObject.SetActive(false);
            if(root.name=="Player"||root.name=="TeleportDock")root.SetActive(false);
        }
        // Real source geometry remains. Mesh colliders provide LOS and physical surfaces.
        foreach(var mesh in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            if(mesh.sharedMesh && mesh.GetComponent<Renderer>() && !mesh.GetComponent<Collider>())mesh.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh.sharedMesh;
        maroon=Mat("NIM_511015",new Color32(81,16,21,255));white=Mat("Teks_terang",new Color(.92f,.95f,.94f));green=Mat("Zona_aman",new Color(.1f,.65f,.35f));yellow=Mat("Peringatan",new Color(1,.72f,.08f));blue=Mat("Lensa",new Color(.15f,.65f,.8f));metal=Mat("Logam",new Color(.23f,.28f,.32f));
        var config=ScriptableObject.CreateInstance<LabConfig>();AssetDatabase.CreateAsset(config,Root+"Configuration/Adrian.asset");
        var rootNew=new GameObject("LabGuard — Pengembangan UAS");content=rootNew.transform;
        var game=rootNew.AddComponent<LabGame>();game.config=config;game.progress=rootNew.AddComponent<LabProgress>();game.speaker=rootNew.AddComponent<AudioSource>();game.speaker.playOnAwake=false;
        // Invisible safety surface below the existing visual floor, avoiding gaps in imported collision meshes.
        var floor=Cube("Collider lantai",new Vector3(-.5f,-.07f,1.4f),new Vector3(12.8f,.1f,8.8f),metal);floor.GetComponent<Renderer>().enabled=false;
        var p=new GameObject("Viewer desktop · pengendali tunggal");p.transform.SetParent(content);p.transform.position=new Vector3(2,0,-2.1f);p.layer=2;
        var motor=p.AddComponent<CharacterController>();motor.height=1.7f;motor.radius=.24f;motor.center=new Vector3(0,.85f,0);motor.skinWidth=.02f;
        game.player=p.AddComponent<LabPlayer>();game.player.motor=motor;game.player.game=game;
        var cameraObj=new GameObject("Pandangan");cameraObj.transform.SetParent(p.transform,false);cameraObj.transform.localPosition=Vector3.up*1.6f;cameraObj.layer=2;
        var cam=cameraObj.AddComponent<Camera>();cam.nearClipPlane=.3f;cam.farClipPlane=60;cam.fieldOfView=65;cam.tag="MainCamera";cameraObj.AddComponent<AudioListener>();game.player.view=cam;
        // A source laboratory table is reused at the exercise station.
        var table=Model("Assets/Game Contents/laboratory/prefab/lab_table.prefab",content);
        Fit(table,new Vector3(2,0,-.55f),new Vector3(1.5f,.85f,.85f));
        var tabletop=Cube("Aksen meja NIM",new Vector3(2,.86f,-.55f),new Vector3(1.5f,.035f,.86f),maroon);
        var bottle=Item("bottle","Botol latihan A",new Vector3(1.65f,1.04f,-.65f),true);
        var bottleModel=Model("Assets/Game Contents/laboratory/prefab/flask_5.prefab",bottle.transform);Fit(bottleModel,bottle.transform.position-new Vector3(0,.15f,0),new Vector3(.17f,.3f,.17f));
        ColliderBox(bottle,new Vector3(.18f,.3f,.18f));Label(bottle.transform,"A · LATIHAN",new Vector3(0,.02f,-.1f),.025f);
        var goggles=Item("goggles","Kacamata pelindung — Kenakan",new Vector3(2.25f,.96f,-.8f),false);
        Part(goggles.transform,"Lensa kiri",PrimitiveType.Cube,new Vector3(-.085f,0,0),new Vector3(.14f,.07f,.025f),blue);
        Part(goggles.transform,"Lensa kanan",PrimitiveType.Cube,new Vector3(.085f,0,0),new Vector3(.14f,.07f,.025f),blue);
        Part(goggles.transform,"Jembatan",PrimitiveType.Cube,Vector3.zero,new Vector3(.05f,.025f,.03f),metal);
        Part(goggles.transform,"Pengikat",PrimitiveType.Cube,new Vector3(0,0,.1f),new Vector3(.3f,.025f,.025f),metal);ColliderBox(goggles,new Vector3(.34f,.12f,.25f));
        Label(goggles.transform,"KENAKAN APD",new Vector3(0,.15f,0),.035f);
        var gas=Item("gas","Tabung latihan — tempatkan tegak",new Vector3(4,.55f,-.7f),true);
        Part(gas.transform,"Badan tabung",PrimitiveType.Cylinder,Vector3.zero,new Vector3(.34f,.5f,.34f),maroon);
        Part(gas.transform,"Bahu",PrimitiveType.Sphere,new Vector3(0,.43f,0),new Vector3(.34f,.25f,.34f),maroon);
        Part(gas.transform,"Katup",PrimitiveType.Cylinder,new Vector3(0,.64f,0),new Vector3(.05f,.1f,.05f),metal);
        Part(gas.transform,"Roda katup",PrimitiveType.Cylinder,new Vector3(0,.74f,0),new Vector3(.17f,.02f,.17f),yellow);
        ColliderBox(gas,new Vector3(.35f,1.02f,.35f));Label(gas.transform,"GAS\nLATIHAN",new Vector3(0,.1f,-.18f),.045f);gas.body.mass=8;
        var box=Item("box","Kotak penghalang — pindahkan",new Vector3(3.5f,.5f,2.15f),true);
        var boxModel=Model("Assets/Game Contents/laboratory/prefab/box_1.prefab",box.transform);Fit(boxModel,box.transform.position-new Vector3(0,.5f,0),new Vector3(.8f,1,.65f));ColliderBox(box,new Vector3(.8f,1,.65f));box.body.mass=3;Label(box.transform,"PINDAHKAN",new Vector3(0,.1f,-.34f),.06f);
        var apar=Item("extinguisher","APAR — periksa keterjangkauan",new Vector3(4.6f,1,2.7f),false);
        var aparModel=Model("Assets/Game Contents/laboratory/prefab/extinguisher.prefab",apar.transform);Fit(aparModel,apar.transform.position-new Vector3(0,.4f,0),new Vector3(.3f,.8f,.22f));ColliderBox(apar,new Vector3(.35f,.8f,.25f));Label(apar.transform,"APAR · PERIKSA",new Vector3(0,.6f,0),.05f);
        var bottleZone=Zone("bottle",bottle,new Vector3(2.48f,1.04f,-.35f),.25f,"ZONA A",.89f);
        var gasZone=Zone("gas",gas,new Vector3(4,.55f,1),.3f,"DUDUKAN TABUNG",.04f);
        Part(gasZone.transform,"Dudukan",PrimitiveType.Cylinder,new Vector3(0,-.52f,0),new Vector3(.55f,.025f,.55f),green);
        var exit=new GameObject("Area jalur keluar");exit.transform.SetParent(content);exit.transform.position=new Vector3(3.5f,.6f,2.15f);
        Cube("Penanda jalur keluar",new Vector3(3.5f,.015f,2.15f),new Vector3(1.1f,.02f,1.3f),green);
        Label(content,"JALUR KELUAR\nBEBASKAN AREA HIJAU",new Vector3(3.5f,2.5f,2.9f),.075f);
        Cube("Rambu keselamatan",new Vector3(4.8f,1.8f,2.9f),new Vector3(1,.6f,.04f),yellow);
        Label(content,"!  LAB LATIHAN\nAPD • TATA • PERIKSA",new Vector3(4.8f,1.8f,2.86f),.045f,Color.black);
        // Explicit LOS demo: movable box directly in front of a small labelled target.
        var los=Item("visibility","Target uji pandangan — terlihat setelah kotak dipindah",new Vector3(3.5f,.7f,2.7f),false);
        Part(los.transform,"Target",PrimitiveType.Sphere,Vector3.zero,Vector3.one*.18f,blue);ColliderBox(los,Vector3.one*.2f);
        game.progress.bottleZone=bottleZone;game.progress.gasZone=gasZone;game.progress.extinguisher=apar;game.progress.exitArea=exit.transform;game.progress.portableMask=1<<8;
        var inspect=new GameObject("Titik cek akses APAR");inspect.transform.SetParent(content);inspect.transform.position=new Vector3(4.6f,1,1.5f);game.progress.inspectionPoint=inspect.transform;
        game.items=new[]{bottle,goggles,gas,box,apar,los};game.zones=new[]{bottleZone,gasZone};foreach(var item in game.items){item.Remember();PrefabUtility.SaveAsPrefabAsset(item.gameObject,Root+"Prefabs/"+item.id+".prefab");}
        game.menuBoard=new GameObject("Papan menu LabGuard");game.menuBoard.transform.SetParent(content);game.menuBoard.transform.position=new Vector3(2,1.65f,.35f);
        Part(game.menuBoard.transform,"Papan",PrimitiveType.Cube,Vector3.zero,new Vector3(2.8f,1.85f,.08f),maroon);
        Label(game.menuBoard.transform,"LABGUARD\nMisi Laboratorium Aman",new Vector3(0,.62f,-.06f),.085f);
        string[] labels={"Mulai Latihan Keselamatan","Praktikum UTS","Cara Bermain","Kredit"};
        for(int i=0;i<4;i++)
        {
            var button=Part(game.menuBoard.transform,labels[i],PrimitiveType.Cube,new Vector3(0,.15f-i*.29f,-.07f),new Vector3(2.35f,.24f,.03f),metal);
            button.AddComponent<BoxCollider>();button.AddComponent<LabMenuButton>().action=i;Label(game.menuBoard.transform,labels[i],new Vector3(0,.15f-i*.29f,-.095f),.05f);
        }
        game.io=rootNew.AddComponent<IOMonitor>();game.io.game=game;
        game.stereo=rootNew.AddComponent<StereoRig>();game.stereo.source=cam;
        game.stereo.left=Eye(cam,"Mata kiri");game.stereo.right=Eye(cam,"Mata kanan");
        game.technicalObjects=new GameObject("Peralatan praktikum");game.technicalObjects.transform.SetParent(content);
        var pad=Part(game.technicalObjects.transform,"Bantalan virtual",PrimitiveType.Cube,new Vector3(-1.6f,.85f,-.1f),new Vector3(.5f,.15f,.45f),green);
        var proxy=Part(game.technicalObjects.transform,"Alat virtual",PrimitiveType.Sphere,new Vector3(-1.6f,1.1f,-.1f),Vector3.one*.08f,blue);
        Label(game.technicalObjects.transform,"BANTALAN UJI VIRTUAL",new Vector3(-1.6f,1.5f,.25f),.055f);
        var target=Part(game.technicalObjects.transform,"Target tracking / stereo",PrimitiveType.Cube,new Vector3(-1.1f,1.25f,.4f),new Vector3(.25f,.5f,.25f),yellow);
        for(int i=0;i<6;i++)Part(game.technicalObjects.transform,"Tepi korespondensi",PrimitiveType.Cube,new Vector3(-2.2f+i*.25f,1.4f,1),new Vector3(.025f,1,.025f),white);
        game.haptics=rootNew.AddComponent<HapticSim>();game.haptics.pad=pad.transform;game.haptics.proxy=proxy.transform;
        game.viewerTracker=rootNew.AddComponent<TrackerSim>();game.viewerTracker.target=cam.transform;
        game.objectTracker=rootNew.AddComponent<TrackerSim>();game.objectTracker.target=target.transform;
        var marker=Part(game.technicalObjects.transform,"Marker tangan simulasi",PrimitiveType.Sphere,new Vector3(0,1,0),Vector3.one*.09f,blue);
        game.gesture=rootNew.AddComponent<GestureLab>();game.gesture.head=cam.transform;game.gesture.marker=marker.transform;
        game.technicalObjects.SetActive(false);
        RenderSettings.ambientLight=new Color(.65f,.65f,.65f);RenderSettings.ambientIntensity=1;
        var fill=new GameObject("Cahaya latihan");fill.transform.SetParent(content);fill.transform.position=new Vector3(2,3,0);var light=fill.AddComponent<Light>();light.type=LightType.Point;light.range=12;light.intensity=2;
        ConfigurePresentation();
        EditorSceneManager.SaveScene(scene,ScenePath);
        // Keep legacy indices 0..10 intact, resolving each stored GUID to its actual path.
        var scenes=new List<EditorBuildSettingsScene>();
        foreach(var entry in EditorBuildSettings.scenes)
        {
            var path=AssetDatabase.GUIDToAssetPath(entry.guid.ToString());if(string.IsNullOrEmpty(path)||!File.Exists(path))throw new Exception("Scene legacy tidak ditemukan: "+entry.path);
            if(path!=ScenePath)scenes.Add(new EditorBuildSettingsScene(path,entry.enabled));
        }
        scenes.Add(new EditorBuildSettingsScene(ScenePath,true));
        if(!scenes.Any(s=>s.path=="Assets/Scenes/StartGame.unity"))scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/StartGame.unity",true));
        EditorBuildSettings.scenes=scenes.ToArray();AssetDatabase.SaveAssets();Validate();
        Debug.Log("LAB_SCENE_BUILD_COMPLETE");
    }
    static Camera Eye(Camera main,string name){var obj=new GameObject(name);obj.transform.SetParent(main.transform,false);var c=obj.AddComponent<Camera>();c.CopyFrom(main);c.enabled=false;return c;}
    public static void ConfigurePresentation()
    {
        var game=UnityEngine.Object.FindAnyObjectByType<LabGame>();
        if(game.presentationVersion>=3)return;
        if(game.presentationVersion==2)
        {
            foreach(var label in game.technicalObjects.GetComponentsInChildren<TextMesh>(true))label.color=game.config.primary;
            game.presentationVersion=3;return;
        }
        var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var material=AssetDatabase.LoadAssetAtPath<Material>(Root+"Materials/Teks_dengan_depth.mat");
        if(!material){material=new Material(Shader.Find("LabGuard/World Text"));AssetDatabase.CreateAsset(material,Root+"Materials/Teks_dengan_depth.mat");}
        foreach(var label in game.GetComponentsInChildren<TextMesh>(true))
        {
            if(!label.GetComponent<LabWorldLabel>()){label.characterSize*=.4f;label.font=font;label.GetComponent<MeshRenderer>().sharedMaterial=material;label.gameObject.AddComponent<LabWorldLabel>();}
        }
        foreach(var light in UnityEngine.Object.FindObjectsByType<Light>())if(light.type==LightType.Point)light.intensity=Mathf.Min(light.intensity,.5f);
        RenderSettings.ambientLight=new Color(.4f,.4f,.4f);
        foreach(var root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            if(new[]{"Stirring rod","Mortar and Pestle","Funnel","Beaker tongs"}.Contains(root.name))root.SetActive(false);
        game.haptics.pad.position=new Vector3(-1.6f,.85f,-.4f);
        game.haptics.proxy.position=new Vector3(-1.6f,1.04f,-.4f);
        game.objectTracker.target.position=new Vector3(-1.1f,1.3f,-.25f);
        foreach(Transform child in game.technicalObjects.transform)
        {
            if(child.name=="Tepi korespondensi"){var p=child.position;p.z=-.3f;child.position=p;child.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Root+"Materials/Logam.mat");}
            if(child.name=="BANTALAN UJI VIRTUAL")child.position=new Vector3(-1.6f,1.85f,-.4f);
        }
        foreach(var label in game.technicalObjects.GetComponentsInChildren<TextMesh>(true))label.color=game.config.primary;
        game.SetWorldLabelsVisible(false);game.presentationVersion=3;
        foreach(var item in game.items)PrefabUtility.SaveAsPrefabAsset(item.gameObject,Root+"Prefabs/"+item.id+".prefab");
        AssetDatabase.SaveAssets();
    }
    static Material Mat(string name,Color color){var m=new Material(Shader.Find("Standard"));m.color=color;AssetDatabase.CreateAsset(m,Root+"Materials/"+name+".mat");return m;}
    static GameObject Cube(string name,Vector3 position,Vector3 scale,Material mat){var g=Part(content,name,PrimitiveType.Cube,position,scale,mat);g.AddComponent<BoxCollider>();return g;}
    static GameObject Part(Transform parent,string name,PrimitiveType type,Vector3 local,Vector3 scale,Material mat)
    {var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=local;g.transform.localScale=scale;UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());g.GetComponent<Renderer>().sharedMaterial=mat;return g;}
    static LabItem Item(string id,string label,Vector3 p,bool portable)
    {var g=new GameObject(label);g.transform.SetParent(content);g.transform.position=p;var i=g.AddComponent<LabItem>();i.id=id;i.label=label;i.portable=portable;if(portable){g.layer=8;i.body=g.AddComponent<Rigidbody>();i.body.mass=.5f;i.body.interpolation=RigidbodyInterpolation.Interpolate;i.body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;}return i;}
    static void ColliderBox(LabItem item,Vector3 size){item.gameObject.AddComponent<BoxCollider>().size=size;foreach(var t in item.GetComponentsInChildren<Transform>())t.gameObject.layer=item.portable?8:0;}
    static GameObject Model(string path,Transform parent)
    {var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(!prefab)throw new Exception("Aset tidak ada: "+path);var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);PrefabUtility.UnpackPrefabInstance(go,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);go.transform.SetParent(parent,false);foreach(var b in go.GetComponentsInChildren<MonoBehaviour>(true))UnityEngine.Object.DestroyImmediate(b);foreach(var c in go.GetComponentsInChildren<Collider>(true))UnityEngine.Object.DestroyImmediate(c);foreach(var b in go.GetComponentsInChildren<Rigidbody>(true))UnityEngine.Object.DestroyImmediate(b);return go;}
    static void Fit(GameObject go,Vector3 bottom,Vector3 size)
    {go.transform.rotation=Quaternion.identity;var b=Bounds(go);go.transform.localScale=Vector3.Scale(go.transform.localScale,new Vector3(size.x/Mathf.Max(.001f,b.size.x),size.y/Mathf.Max(.001f,b.size.y),size.z/Mathf.Max(.001f,b.size.z)));b=Bounds(go);go.transform.position+=bottom-new Vector3(b.center.x,b.min.y,b.center.z);}
    static Bounds Bounds(GameObject go){var rs=go.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);return b;}
    static void Label(Transform parent,string text,Vector3 local,float size,Color? color=null)
    {var g=new GameObject(text);g.transform.SetParent(parent,false);g.transform.localPosition=local;var t=g.AddComponent<TextMesh>();t.text=text;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.fontSize=48;t.characterSize=size;t.color=color??Color.white;}
    static LabZone Zone(string id,LabItem item,Vector3 p,float radius,string label,float floor)
    {var g=new GameObject(label);g.transform.SetParent(content);g.transform.position=p;var z=g.AddComponent<LabZone>();z.accepts=id;z.item=item;z.radius=radius;Cube(label+" marka",new Vector3(p.x,floor,p.z),new Vector3(radius*2,.015f,radius*2),green);Label(content,label,new Vector3(p.x,floor+.3f,p.z+.25f),.04f);return z;}
    [MenuItem("Tools/Lab Safety/Validate UAS Scene")]
    public static void Validate()
    {
        var game=UnityEngine.Object.FindFirstObjectByType<LabGame>();if(!game)throw new Exception("LabGame tidak terpasang");
        if(UnityEngine.Object.FindObjectsByType<LabGame>(FindObjectsSortMode.None).Length!=1)throw new Exception("Controller ganda");
        if(game.items.Length!=6 || game.zones.Length!=2 || !game.io || !game.stereo || !game.haptics || !game.viewerTracker || !game.objectTracker || !game.gesture)throw new Exception("Wiring tidak lengkap");
        int listeners=UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(x=>x.enabled);if(listeners!=1)throw new Exception("AudioListener aktif: "+listeners);
        Debug.Log("LAB_SCENE_VALIDATED");
    }
}
