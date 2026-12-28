using UnityEditor;
using UnityEngine;

// Import rules for the downloaded models in Assets/ThirdParty, so every person
// and prop arrives set up the same way. Files elsewhere are left alone.
public class OfficeAssetImport : AssetPostprocessor
{
    const string People = "Assets/ThirdParty/Rocketbox/People/";
    const string Clips = "Assets/ThirdParty/Rocketbox/Animations/";
    const string Props = "Assets/ThirdParty/PolyHaven/";

    void OnPreprocessModel()
    {
        var model = (ModelImporter)assetImporter;
        if (assetPath.StartsWith(People))
        {
            model.animationType = ModelImporterAnimationType.Human;
            model.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            model.importAnimation = false;
            model.importCameras = false;
            model.importLights = false;
            model.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
        }
        else if (assetPath.StartsWith(Clips))
        {
            model.animationType = ModelImporterAnimationType.Human;
            model.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            model.importAnimation = true;
            model.materialImportMode = ModelImporterMaterialImportMode.None;
        }
        else if (assetPath.StartsWith(Props))
        {
            model.animationType = ModelImporterAnimationType.None;
            model.importAnimation = false;
            model.importCameras = false;
            model.importLights = false;
            model.generateSecondaryUV = true;
        }
    }

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(People) && !assetPath.StartsWith(Props))
        {
            return;
        }

        var texture = (TextureImporter)assetImporter;
        var file = System.IO.Path.GetFileNameWithoutExtension(assetPath).ToLowerInvariant();
        var isNormal = file.EndsWith("_normal") || file.Contains("_nor_gl");
        var isData = file.Contains("_specular") || file.Contains("_arm") || file.Contains("_rough")
            || file.Contains("_metal") || file.Contains("_ao") || file.Contains("_disp");

        texture.textureType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        texture.sRGBTexture = !isNormal && !isData;
        texture.maxTextureSize = 2048;
        texture.anisoLevel = 8;
        texture.mipmapEnabled = true;
        if (file.Contains("opacity"))
        {
            texture.alphaIsTransparency = true;
            texture.mipMapsPreserveCoverage = true;
        }
    }

    void OnPreprocessAnimation()
    {
        if (!assetPath.StartsWith(Clips))
        {
            return;
        }

        var model = (ModelImporter)assetImporter;
        var name = System.IO.Path.GetFileName(assetPath).Replace(".max.fbx", "");
        var clips = model.defaultClipAnimations;
        foreach (var clip in clips)
        {
            clip.name = name;
            clip.loopTime = !name.Contains("walk_start") && !name.Contains("walk_stop");
            clip.lockRootRotation = true;
            clip.keepOriginalOrientation = true;
            clip.lockRootHeightY = true;
            clip.keepOriginalPositionY = true;
            clip.lockRootPositionXZ = !name.Contains("walk");
            clip.keepOriginalPositionXZ = true;
        }
        model.clipAnimations = clips;
    }
}
