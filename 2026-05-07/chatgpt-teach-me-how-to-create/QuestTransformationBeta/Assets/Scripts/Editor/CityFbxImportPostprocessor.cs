// Keeps the imported city FBX visual-only and lightweight for the prototype background.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace TransformationPrototype.Editor
{
    public class CityFbxImportPostprocessor : AssetPostprocessor
    {
        private const string CityFbxPath = "Assets/Models/City/uploads_files_2303244_CITY+BUILDINGS.fbx";

        private void OnPreprocessModel()
        {
            if (!IsCityFbx(assetPath))
            {
                return;
            }

            ModelImporter importer = (ModelImporter)assetImporter;
            importer.addCollider = false;
            importer.importAnimation = false;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importVisibility = true;
            importer.isReadable = false;
            importer.meshCompression = ModelImporterMeshCompression.Medium;
            importer.weldVertices = true;
            importer.keepQuads = true;
            importer.optimizeMeshPolygons = true;
            importer.optimizeMeshVertices = true;
        }

        private void OnPostprocessModel(GameObject root)
        {
            if (!IsCityFbx(assetPath) || root == null)
            {
                return;
            }

            Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                Object.DestroyImmediate(colliders[i]);
            }
        }

        [MenuItem("Transformation Prototype/Reimport City Model Visual Only")]
        public static void ReimportCityModel()
        {
            AssetDatabase.ImportAsset(CityFbxPath, ImportAssetOptions.ForceUpdate);
            Debug.Log("City FBX reimported as visual-only background art.");
        }

        private static bool IsCityFbx(string path)
        {
            return string.Equals(
                path.Replace('\\', '/'),
                CityFbxPath,
                System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
#endif
