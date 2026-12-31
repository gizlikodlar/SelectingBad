using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppTLD.AddressableAssets;
using ModSettings;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace SelectingBad
{
    internal sealed class SelectingBadSettings : JsonModSettings
    {
        private const string ModName = "Selecting Bad";
        private const int FirstRow = 66;
        private const int RowHeight = 48;
        private static readonly string[] IconKeys =
            { "GEAR_Bow", "GEAR_Torch", "GEAR_Arrow", "GEAR_KeroseneLampB", "GEAR_Rifle" };

        [Name("Bow — Select Lowest Condition")] public bool Bow = true;
        [Name("Torch — Select Lowest Condition")] public bool Torch = true;
        [Name("Arrow — Select Lowest Condition")] public bool Arrow = true;
        [Name("Storm Lantern — Select Lowest Condition")] public bool Lantern = true;
        [Name("Firearms — Select Lowest Condition")] public bool Firearm = true;

        private readonly List<UICamera> mouseCameras = new();
        private readonly AsyncOperationHandle<GameObject>[] icons = new AsyncOperationHandle<GameObject>[IconKeys.Length];
        private GUIStyle launcherStyle;
        private GUIStyle titleStyle;
        private GUIStyle rowStyle;
        private GUIStyle switchLabelStyle;
        private bool editorOpen;
        private bool draftBow;
        private bool draftTorch;
        private bool draftArrow;
        private bool draftLantern;
        private bool draftFirearm;

        private SelectingBadSettings() : base("SelectingBad.json") { }

        internal static Action Register()
        {
            var settings = new SelectingBadSettings();
            settings.SetFieldVisible(nameof(Bow), false);
            settings.SetFieldVisible(nameof(Torch), false);
            settings.SetFieldVisible(nameof(Arrow), false);
            settings.SetFieldVisible(nameof(Lantern), false);
            settings.SetFieldVisible(nameof(Firearm), false);
            settings.AddToModSettings(ModName);
            settings.ApplyConfirmed();
            return settings.Draw;
        }

        private void Draw()
        {
            var options = InterfaceManager.GetPanel<Panel_OptionsMenu>();
            if (!options || !options.IsEnabled() || !IsVisible() || !GameObject.Find("Mod settings grid (Selecting Bad)"))
            {
                CloseEditor();
                return;
            }

            int oldDepth = GUI.depth;
            GUI.depth = -500;
            try
            {
                if (editorOpen)
                {
                    DrawEditor();
                    return;
                }

                float width = Mathf.Clamp(Screen.width * .16f, 140f, 420f);
                var button = new Rect(Screen.width * .424f - width / 2f, Screen.height * .21f,
                    width, Mathf.Clamp(Screen.height * .055f, 34f, 92f));
                launcherStyle ??= new GUIStyle(GUI.skin.button);
                launcherStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height / 56f), 14, 38);
                if (GUI.Button(button, "Open Editor", launcherStyle))
                    OpenEditor();
            }
            finally { GUI.depth = oldDepth; }
        }

        private void OpenEditor()
        {
            draftBow = Bow;
            draftTorch = Torch;
            draftArrow = Arrow;
            draftLantern = Lantern;
            draftFirearm = Firearm;
            editorOpen = true;
            for (int i = 0; i < IconKeys.Length; i++)
                icons[i] = AssetHelper.SafeLoadAssetAsync<GameObject>(IconKeys[i], false);

            foreach (var camera in UnityEngine.Object.FindObjectsByType<UICamera>(FindObjectsSortMode.None))
            {
                if (!camera || !camera.useMouse)
                    continue;

                mouseCameras.Add(camera);
                camera.useMouse = false;
            }
        }

        private void DrawEditor()
        {
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
            {
                Event.current.Use();
                CloseEditor();
                return;
            }

            var oldMatrix = GUI.matrix;
            try
            {
                const float panelWidth = 600f;
                int buttonY = FirstRow + RowHeight * IconKeys.Length + 8;
                float panelHeight = buttonY + 50;
                Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, .83f));
                float scale = Mathf.Min(Screen.width * .40f / panelWidth, Screen.height * .82f / panelHeight);
                GUI.matrix = Matrix4x4.TRS(
                    new Vector3((Screen.width - panelWidth * scale) / 2, (Screen.height - panelHeight * scale) / 2, 0),
                    Quaternion.identity, new Vector3(scale, scale, 1));

                titleStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold };
                rowStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleLeft };
                switchLabelStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.MiddleCenter };
                Fill(new Rect(0, 0, panelWidth, panelHeight), new Color(.08f, .11f, .12f, 1));
                GUI.Label(new Rect(26, 16, 548, 38), ModName, titleStyle);
                DrawSwitch(0, "Bow — Select Lowest Condition", ref draftBow);
                DrawSwitch(1, "Torch — Select Lowest Condition", ref draftTorch);
                DrawSwitch(2, "Arrow — Select Lowest Condition", ref draftArrow);
                DrawSwitch(3, "Storm Lantern — Select Lowest Condition", ref draftLantern);
                DrawSwitch(4, "Firearms — Select Lowest Condition", ref draftFirearm);

                if (GUI.Button(new Rect(24, buttonY, 178, 34), "Reset to Defaults"))
                    draftBow = draftTorch = draftArrow = draftLantern = draftFirearm = true;
                if (GUI.Button(new Rect(336, buttonY, 112, 34), "Cancel"))
                    CloseEditor();
                else if (GUI.Button(new Rect(461, buttonY, 115, 34), "Confirm"))
                    ConfirmEditor();
            }
            finally { GUI.matrix = oldMatrix; }
        }

        private void DrawSwitch(int iconIndex, string label, ref bool enabled)
        {
            int y = FirstRow + RowHeight * iconIndex;
            Fill(new Rect(24, y, 552, 43), new Color(.14f, .18f, .19f, 1));
            var handle = icons[iconIndex];
            if (handle.IsValid() && handle.IsDone && handle.Status == AsyncOperationStatus.Succeeded && handle.Result)
            {
                var item = handle.Result.GetComponent<GearItem>();
                var icon = item ? item.GetInventoryIconTexture() : null;
                if (icon)
                    GUI.DrawTexture(new Rect(34, y + 4, 35, 35), icon, ScaleMode.ScaleToFit);
            }

            GUI.Label(new Rect(79, y, 394, 43), label, rowStyle);

            enabled = GUI.Toggle(new Rect(478, y + 6, 88, 30), enabled, GUIContent.none, GUIStyle.none);
            var trackColor = enabled ? new Color(.33f, .66f, .41f) : new Color(.33f, .37f, .40f);
            GUI.DrawTexture(new Rect(517, y + 11, 46, 21), Texture2D.whiteTexture,
                ScaleMode.StretchToFill, true, 0, trackColor, 0, 10.5f);
            GUI.DrawTexture(new Rect(enabled ? 544 : 520, y + 14, 16, 15), Texture2D.whiteTexture,
                ScaleMode.StretchToFill, true, 0, Color.white, 0, 7.5f);
            GUI.Label(new Rect(478, y, 36, 43), enabled ? "ON" : "OFF", switchLabelStyle);
        }

        private static void Fill(Rect area, Color color)
        {
            var oldColor = GUI.color;
            GUI.color = color;
            try { GUI.DrawTexture(area, Texture2D.whiteTexture); }
            finally { GUI.color = oldColor; }
        }

        private void ConfirmEditor()
        {
            Bow = draftBow;
            Torch = draftTorch;
            Arrow = draftArrow;
            Lantern = draftLantern;
            Firearm = draftFirearm;
            Save();
            Reload();
            ApplyConfirmed();
            CloseEditor();
        }

        private void ApplyConfirmed()
        {
            SelectionOptions.BowEnabled = Bow;
            SelectionOptions.TorchEnabled = Torch;
            SelectionOptions.ArrowLowestCondition = Arrow;
            SelectionOptions.LanternEnabled = Lantern;
            SelectionOptions.FirearmEnabled = Firearm;
        }

        private void CloseEditor()
        {
            if (!editorOpen)
                return;

            editorOpen = false;
            foreach (var camera in mouseCameras)
                if (camera) camera.useMouse = true;
            mouseCameras.Clear();
            for (int i = 0; i < icons.Length; i++)
            {
                if (icons[i].IsValid()) Addressables.Release(icons[i]);
                icons[i] = default;
            }
            if (IsVisible()) RefreshGUI();
        }
    }
}
