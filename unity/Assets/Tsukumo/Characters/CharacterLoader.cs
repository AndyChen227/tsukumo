using System;
using System.IO;
using System.Threading.Tasks;
using UniGLTF;
using UnityEngine;
using UniVRM10;

namespace Tsukumo.Characters
{
    // Put this on the camera. Reads characters/<id>/character.json, loads the
    // model of its default outfit, brings it to life and points the camera at it.
    [RequireComponent(typeof(Camera)), DisallowMultipleComponent]
    public sealed class CharacterLoader : MonoBehaviour
    {
        public const string CharacterFileName = "character.json";

        [Tooltip("Name of a folder inside characters/.")]
        public string characterId = "sample-a";
        [Tooltip("Degrees the arms are lowered from the model's T-pose.")]
        [Range(0f, 90f)] public float armsDown = 72f;
        [Tooltip("Listed here so that builds include it; models refer to it by name.")]
        [SerializeField] Shader characterShader;

        [Serializable] sealed class CharacterFile { public string name = ""; public string defaultOutfit = "default"; }

        public Vrm10Instance Current { get; private set; }

        // Next to the app when built, next to the Unity project in the editor.
        public static string CharactersFolder =>
            Path.GetFullPath(Path.Combine(Application.dataPath, Application.isEditor ? "../../characters" : "../characters"));

        async void Start()
        {
            try { await LoadAsync(StartArgument() ?? characterId); }
            catch (Exception e) { Debug.LogException(e, this); }
        }

        // Lets the built app start with another character: Tsukumo.exe -character sample-c
        static string StartArgument()
        {
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-character");
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }

        public async Task LoadAsync(string id)
        {
            string folder = Path.Combine(CharactersFolder, id);
            var file = JsonUtility.FromJson<CharacterFile>(File.ReadAllText(Path.Combine(folder, CharacterFileName)));
            string model = Path.Combine(folder, "outfits", file.defaultOutfit, "model.vrm");
            Vrm10Instance next = await Vrm10.LoadPathAsync(model, canLoadVrm0X: true, showMeshes: false,
                materialGenerator: new UrpVrm10MaterialDescriptorGenerator());
            if (next == null) throw new InvalidDataException("Could not read " + model);
            if (this == null) { Destroy(next.gameObject); return; } // closed while loading

            if (Current != null) Destroy(Current.gameObject);
            Current = next;
            next.name = file.name;
            Frame(next);
            BringToLife(next);
            next.GetComponent<RuntimeGltfInstance>().ShowMeshes();
        }

        // From here on she breathes, blinks and can be told what to do.
        void BringToLife(Vrm10Instance character)
        {
            var bones = new CharacterBones(character.transform, character.Runtime.ControlRig.GetBoneTransform, armsDown);
            character.gameObject.AddComponent<Character>().Set(bones, new VrmFace(character));
            character.Runtime.Process();
        }

        // The model stands at the origin and faces +Z.
        void Frame(Vrm10Instance character)
        {
            float top = character.Runtime.ControlRig.GetBoneTransform(HumanBodyBones.Head).position.y + 0.32f;
            var cam = GetComponent<Camera>();
            cam.fieldOfView = 20f;
            cam.nearClipPlane = 0.1f;
            float distance = top * 0.53f / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            transform.position = new Vector3(0f, top * 0.5f, distance);
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
    }
}
