using UnityEngine;
namespace LabGuard
{
    [ExecuteAlways]
    [RequireComponent(typeof(TextMesh))]
    public class LabWorldLabel : MonoBehaviour
    {
        void OnEnable(){Font.textureRebuilt+=Refresh;Refresh(null);}
        void OnDisable(){Font.textureRebuilt-=Refresh;}
        void LateUpdate(){Refresh(null);}
        public static void Prepare(LabGame game)
        {
            var labels=game.GetComponentsInChildren<LabWorldLabel>(true);
            foreach(var label in labels){var text=label.GetComponent<TextMesh>();if(text.font)text.font.RequestCharactersInTexture(text.text,text.fontSize,text.fontStyle);}
            foreach(var label in labels)label.Refresh(null);
        }
        void Refresh(Font changed)
        {
            var text=GetComponent<TextMesh>();var renderer=GetComponent<MeshRenderer>();
            if(text.font && renderer.sharedMaterial && (changed==null || changed==text.font))renderer.sharedMaterial.mainTexture=text.font.material.mainTexture;
        }
    }
}
