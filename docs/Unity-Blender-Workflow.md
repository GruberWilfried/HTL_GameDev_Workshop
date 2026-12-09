# Unity and Blender workflow

This project uses Unity 2022.3.9f1. Keep editable Blender files as source and export FBX files into Unity for predictable imports across machines.

## Folder layout

```text
Blender/
  Source/                 # .blend files and any source-only references
Assets/_My3DGame/Models/  # exported .fbx files and model-specific textures
Assets/_My3DGame/Materials/
Assets/_My3DGame/Prefabs/
```

Keep each model's textures beside its FBX in a named subfolder when practical. Assign final Unity materials in Unity and save reusable configured objects as prefabs. Avoid editing imported FBX meshes in Unity; make geometry and rig changes in Blender, then re-export.

## Blender modeling defaults

- Use meters: a 1 Blender unit object should import as 1 Unity unit (one meter).
- Apply object scale and rotation before export (`Ctrl+A` → Rotation & Scale). Keep the object's origin/pivot where it should be in Unity.
- Model with Blender's Z axis up. FBX export converts axes for Unity; leave **Apply Transform** off unless a specific asset needs it.
- Use clear object and mesh names. Remove cameras, lights, hidden helpers, and unrelated scene objects from the export selection.
- Keep game-ready topology and use simple collision meshes. Name collision meshes with Unity's convention, e.g. `UCX_Crate_01` for mesh `Crate_01`.
- For animated assets, keep a consistent armature and apply the same export settings to every animation clip.

## Exporting FBX

In Blender, select the intended objects and choose **File → Export → FBX**. Use these defaults as a starting point:

- **Selected Objects**: on.
- **Object Types**: Mesh and Armature as needed; exclude Camera and Light.
- **Scale**: 1.0; **Apply Scalings**: FBX Units Scale.
- **Forward**: `-Z Forward`; **Up**: `Y Up`.
- **Apply Transform**: off.
- **Geometry → Apply Modifiers**: on for final game meshes; keep a separate editable source file.
- **Armature**: disable Add Leaf Bones.
- Export to `Assets/_My3DGame/Models/` and use a stable filename. Keep textures available to Unity as regular image files; do not rely on Blender's packed textures alone.

After import, check the model's dimensions, orientation, pivot, materials, and animation in Unity. Set Model Importer scale only to correct a known unit mismatch; fixing the Blender source and re-exporting is easier to maintain.

## Iteration and source control

1. Save the `.blend` source under `Blender/Source/`.
2. Export the game-ready FBX into `Assets/_My3DGame/Models/`.
3. Let Unity import it, configure the Model Importer, then create or update prefabs and materials.
4. Commit both the Blender source and Unity assets together when they represent the same change.

Unity is already configured for **Visible Meta Files** and **Force Text** serialization. Keep `.meta` files with their assets and commit them. Do not copy imported models into Unity through Explorer while Unity is open if you can instead export directly into the project; let the Editor finish importing before editing prefabs that reference the model.

For Git repositories, consider Git LFS for large `.blend`, `.fbx`, and texture files if repository size becomes a problem. Keep the `.meta` files under ordinary Git; they contain Unity asset identity and should not be regenerated casually.

## Blender file compatibility

The `.blend` route can be convenient for quick iteration, but Unity needs Blender installed to convert it during import and Blender-version differences can change imports. This workflow exports FBX explicitly so the Unity project can import the delivered model without depending on the artist's Blender setup. Record the Blender version used for a project or team in the README when multiple people share source files.

## First asset checklist

- [ ] Confirm Blender is installed and note its version.
- [ ] Make a small test prop at real-world scale with its origin at the intended pivot.
- [ ] Export FBX with the defaults above and verify orientation and dimensions in Unity.
- [ ] Create a Unity material and prefab; check that references survive closing and reopening the project.
- [ ] Add Git LFS rules only if the team's asset sizes or hosting limits call for them.
