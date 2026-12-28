# Jack: street props

- `StreetProps.cs` puts litter bins, a post box, bicycle stands with three bicycles each, and a news stand on the pavement of the four streets round our block.
- Everything stands 9 to 11.5 m from the middle of a street, and 12.7 m or more from a crossing (bins and posts at along 23 to 47 m, the kiosk at 14.5 m).
- One mesh per kind, drawn each frame with `Graphics.RenderMeshInstanced`, with `OfficeMaterials.Lit()` and instancing on. Nothing is allocated per frame.
- Connect it with one line in `Cityscape.Motion`, after the traffic lights: `moving.AddComponent<StreetProps>();`
- Not compiled and not tested in Unity: I cannot run Unity here, so please test it before merging.
- Not sure: the props only avoid the trees and lamps by spacing, not by a check; the bicycle wheels are solid boxes, not rings; and the bikes overlap the stand rail a little.
