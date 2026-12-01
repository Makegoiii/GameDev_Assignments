"""Writes Assets/Juice/Shaders/HitFlashLit.shadergraph (URP Lit Shader Graph).

Graph:
  Base Color  = Lerp(_BaseColor, _FlashColor, _FlashAmount)
  Emission    = Lerp(black,      _FlashColor, _FlashAmount)   -> bloom makes the flash glow
  Smoothness  = _Smoothness
_FlashAmount is set from code (HitFlash.cs, MaterialPropertyBlock): 1 on hit, fades to 0.
Open the file in Unity's Shader Graph window to see/edit the nodes.
Run: python3 Tools/shader_gen/make_hit_flash_graph.py
"""
import json
import os
import uuid

OUT = os.path.join(os.path.dirname(__file__), "..", "..", "Assets", "Juice", "Shaders", "HitFlashLit.shadergraph")
NS = uuid.UUID("6b1c3c52-4f0e-4f39-9f6a-2a1e13a00013")


def oid(name):
    return uuid.uuid5(NS, name).hex


def guid(name):
    return str(uuid.uuid5(NS, "guid-" + name))


def ref(name):
    return {"m_Id": oid(name)}


def draw(x, y, w=0.0, h=0.0):
    return {"m_Expanded": True, "m_Position": {"serializedVersion": "2", "x": x, "y": y, "width": w, "height": h}}


def node_common(name, title, slots, x, y):
    return {
        "m_SGVersion": 0, "m_ObjectId": oid(name), "m_Group": {"m_Id": ""}, "m_Name": title,
        "m_DrawState": draw(x, y), "m_Slots": [ref(s) for s in slots], "synonyms": [], "m_Precision": 0,
        "m_PreviewExpanded": True, "m_DismissedVersion": 0, "m_PreviewMode": 0,
        "m_CustomColors": {"m_SerializableColors": []},
    }


def vec3(x=0.0, y=0.0, z=0.0):
    return {"x": x, "y": y, "z": z}


def vec4(v=0.0):
    return {"x": v, "y": v, "z": v, "w": v}


objects = []


def block(name, descriptor, slot):
    n = node_common(name, descriptor, [slot["m_ObjectId_name"]], 0.0, 0.0)
    n["m_Type"] = "UnityEditor.ShaderGraph.BlockNode"
    n["m_SerializedDescriptor"] = descriptor
    objects.append(n)
    s = dict(slot)
    s["m_ObjectId"] = oid(s.pop("m_ObjectId_name"))
    objects.append(s)


def slot(name, type_, display, output_name, stage, value, default, extra=None, slot_id=0, slot_type=0):
    s = {"m_SGVersion": 0, "m_Type": "UnityEditor.ShaderGraph." + type_, "m_ObjectId_name": name, "m_Id": slot_id,
         "m_DisplayName": display, "m_SlotType": slot_type, "m_Hidden": False, "m_ShaderOutputName": output_name,
         "m_StageCapability": stage, "m_Value": value, "m_DefaultValue": default, "m_Labels": []}
    if extra:
        s.update(extra)
    return s


VERTEX = 1
FRAGMENT = 2
BOTH = 3

block("b_pos", "VertexDescription.Position", slot("s_pos", "PositionMaterialSlot", "Position", "Position", VERTEX, vec3(), vec3(), {"m_Space": 0}))
block("b_nrm", "VertexDescription.Normal", slot("s_nrm", "NormalMaterialSlot", "Normal", "Normal", VERTEX, vec3(), vec3(), {"m_Space": 0}))
block("b_tan", "VertexDescription.Tangent", slot("s_tan", "TangentMaterialSlot", "Tangent", "Tangent", VERTEX, vec3(), vec3(), {"m_Space": 0}))
color_extra = {"m_ColorMode": 0, "m_DefaultColor": {"r": 0.5, "g": 0.5, "b": 0.5, "a": 1.0}}
block("b_base", "SurfaceDescription.BaseColor", slot("s_base", "ColorRGBMaterialSlot", "Base Color", "BaseColor", FRAGMENT, vec3(0.5, 0.5, 0.5), vec3(), color_extra))
block("b_nts", "SurfaceDescription.NormalTS", slot("s_nts", "NormalMaterialSlot", "Normal (Tangent Space)", "NormalTS", FRAGMENT, vec3(), vec3(), {"m_Space": 3}))
block("b_met", "SurfaceDescription.Metallic", slot("s_met", "Vector1MaterialSlot", "Metallic", "Metallic", FRAGMENT, 0.0, 0.0))
block("b_smo", "SurfaceDescription.Smoothness", slot("s_smo", "Vector1MaterialSlot", "Smoothness", "Smoothness", FRAGMENT, 0.5, 0.5))
emission_extra = {"m_ColorMode": 1, "m_DefaultColor": {"r": 0.0, "g": 0.0, "b": 0.0, "a": 1.0}}
block("b_emi", "SurfaceDescription.Emission", slot("s_emi", "ColorRGBMaterialSlot", "Emission", "Emission", FRAGMENT, vec3(), vec3(), emission_extra))
block("b_occ", "SurfaceDescription.Occlusion", slot("s_occ", "Vector1MaterialSlot", "Ambient Occlusion", "Occlusion", FRAGMENT, 1.0, 1.0))

def prop_common(name, display, reference):
    return {"m_ObjectId": oid(name), "m_Guid": {"m_GuidSerialized": guid(name)}, "m_Name": display,
            "m_DefaultRefNameVersion": 1, "m_RefNameGeneratedByDisplayName": display,
            "m_DefaultReferenceName": "_" + display.replace(" ", "_"), "m_OverrideReferenceName": reference,
            "m_GeneratePropertyBlock": True, "m_UseCustomSlotLabel": False, "m_CustomSlotLabel": "",
            "m_DismissedVersion": 0, "m_Precision": 0, "overrideHLSLDeclaration": False,
            "hlslDeclarationOverride": 0, "m_Hidden": False}


def color_prop(name, display, reference, rgba, hdr, main=False):
    p = prop_common(name, display, reference)
    p.update({"m_SGVersion": 3, "m_Type": "UnityEditor.ShaderGraph.Internal.ColorShaderProperty",
              "m_Value": dict(zip("rgba", rgba)), "isMainColor": main, "m_ColorMode": 1 if hdr else 0})
    objects.append(p)


def float_prop(name, display, reference, value, slider):
    p = prop_common(name, display, reference)
    p.update({"m_SGVersion": 1, "m_Type": "UnityEditor.ShaderGraph.Internal.Vector1ShaderProperty",
              "m_Value": value, "m_FloatType": 1 if slider else 0, "m_RangeValues": {"x": 0.0, "y": 1.0}})
    objects.append(p)


color_prop("p_base", "Base Color", "_BaseColor", [0.5, 0.5, 0.5, 1.0], False, main=True)
color_prop("p_flash", "Flash Color", "_FlashColor", [1.6, 1.6, 1.6, 1.0], True)
float_prop("p_amount", "Flash Amount", "_FlashAmount", 0.0, True)
float_prop("p_smooth", "Smoothness", "_Smoothness", 0.45, True)

def prop_node(name, prop, out_type, display, x, y):
    n = node_common(name, "Property", [name + "_out"], x, y)
    n["m_Type"] = "UnityEditor.ShaderGraph.PropertyNode"
    n["m_Property"] = ref(prop)
    objects.append(n)
    value = vec4() if out_type == "Vector4MaterialSlot" else 0.0
    s = slot(name + "_out", out_type, display, "Out", BOTH, value, value, slot_type=1)
    s["m_ObjectId"] = oid(s.pop("m_ObjectId_name"))
    objects.append(s)


prop_node("n_base", "p_base", "Vector4MaterialSlot", "Base Color", -700.0, 150.0)
prop_node("n_flash", "p_flash", "Vector4MaterialSlot", "Flash Color", -700.0, 220.0)
prop_node("n_amount", "p_amount", "Vector1MaterialSlot", "Flash Amount", -700.0, 290.0)
prop_node("n_smooth", "p_smooth", "Vector1MaterialSlot", "Smoothness", -400.0, 520.0)

def lerp_node(name, x, y):
    slots = [name + "_a", name + "_b", name + "_t", name + "_out"]
    n = node_common(name, "Lerp", slots, x, y)
    n["m_Type"] = "UnityEditor.ShaderGraph.LerpNode"
    n["synonyms"] = ["mix", "blend", "linear interpolate"]
    objects.append(n)
    for i, (sname, disp) in enumerate(zip(slots, ["A", "B", "T", "Out"])):
        s = slot(sname, "DynamicVectorMaterialSlot", disp, disp, BOTH, vec4(1.0 if disp == "B" else 0.0), vec4(),
                 slot_id=i, slot_type=1 if disp == "Out" else 0)
        s["m_ObjectId"] = oid(s.pop("m_ObjectId_name"))
        objects.append(s)


lerp_node("n_lerp_color", -350.0, 150.0)
lerp_node("n_lerp_glow", -350.0, 330.0)


def edge(out_node, out_slot, in_node, in_slot):
    return {"m_OutputSlot": {"m_Node": ref(out_node), "m_SlotId": out_slot},
            "m_InputSlot": {"m_Node": ref(in_node), "m_SlotId": in_slot}}


edges = [
    edge("n_base", 0, "n_lerp_color", 0),
    edge("n_flash", 0, "n_lerp_color", 1),
    edge("n_amount", 0, "n_lerp_color", 2),
    edge("n_lerp_color", 3, "b_base", 0),
    edge("n_flash", 0, "n_lerp_glow", 1),
    edge("n_amount", 0, "n_lerp_glow", 2),
    edge("n_lerp_glow", 3, "b_emi", 0),
    edge("n_smooth", 0, "b_smo", 0),
]

objects.append({"m_SGVersion": 1, "m_Type": "UnityEditor.Rendering.Universal.ShaderGraph.UniversalTarget",
                "m_ObjectId": oid("target"), "m_Datas": [], "m_ActiveSubTarget": ref("lit"),
                "m_AllowMaterialOverride": False, "m_SurfaceType": 0, "m_ZTestMode": 4, "m_ZWriteControl": 0,
                "m_AlphaMode": 0, "m_RenderFace": 2, "m_AlphaClip": False, "m_CastShadows": True,
                "m_ReceiveShadows": True, "m_DisableTint": False, "m_AdditionalMotionVectorMode": 0,
                "m_AlembicMotionVectors": False, "m_SupportsLODCrossFade": False, "m_CustomEditorGUI": "",
                "m_SupportVFX": False})
objects.append({"m_SGVersion": 2, "m_Type": "UnityEditor.Rendering.Universal.ShaderGraph.UniversalLitSubTarget",
                "m_ObjectId": oid("lit"), "m_WorkflowMode": 1, "m_NormalDropOffSpace": 0, "m_ClearCoat": False,
                "m_BlendModePreserveSpecular": True})
props = ["p_base", "p_flash", "p_amount", "p_smooth"]
objects.append({"m_SGVersion": 0, "m_Type": "UnityEditor.ShaderGraph.CategoryData", "m_ObjectId": oid("cat"),
                "m_Name": "", "m_ChildObjectList": [ref(p) for p in props]})

node_names = ["b_pos", "b_nrm", "b_tan", "b_base", "b_nts", "b_met", "b_smo", "b_emi", "b_occ",
              "n_base", "n_flash", "n_amount", "n_smooth", "n_lerp_color", "n_lerp_glow"]
graph = {
    "m_SGVersion": 3, "m_Type": "UnityEditor.ShaderGraph.GraphData", "m_ObjectId": oid("graph"),
    "m_Properties": [ref(p) for p in props], "m_Keywords": [], "m_Dropdowns": [],
    "m_CategoryData": [ref("cat")], "m_Nodes": [ref(n) for n in node_names],
    "m_GroupDatas": [], "m_StickyNoteDatas": [], "m_Edges": edges,
    "m_VertexContext": {"m_Position": {"x": 0.0, "y": 0.0}, "m_Blocks": [ref(b) for b in ["b_pos", "b_nrm", "b_tan"]]},
    "m_FragmentContext": {"m_Position": {"x": 0.0, "y": 200.0},
                          "m_Blocks": [ref(b) for b in ["b_base", "b_nts", "b_met", "b_smo", "b_emi", "b_occ"]]},
    "m_PreviewData": {"serializedMesh": {"m_SerializedMesh": "{\"mesh\":{\"instanceID\":0}}", "m_Guid": ""},
                      "preventRotation": False},
    "m_Path": "Coin Quest", "m_GraphPrecision": 1, "m_PreviewMode": 2, "m_OutputNode": {"m_Id": ""},
    "m_SubDatas": [], "m_ActiveTargets": [ref("target")],
}

os.makedirs(os.path.dirname(OUT), exist_ok=True)
with open(OUT, "w", encoding="utf-8") as f:
    f.write("\n\n".join(json.dumps(o, indent=4) for o in [graph] + objects) + "\n")
print("wrote", os.path.normpath(OUT))
