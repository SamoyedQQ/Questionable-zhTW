using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Plugin;
using FFXIVClientStructs.FFXIV.Client.Game.Object;

namespace Questionable.Windows.ConfigComponents;

internal sealed class DebugConfigComponent : ConfigComponent
{
    public DebugConfigComponent(IDalamudPluginInterface pluginInterface, Configuration configuration)
        : base(pluginInterface, configuration)
    {
    }

    public override void DrawTab()
    {
        using var tab = ImRaii.TabItem("Advanced###Debug");
        if (!tab)
            return;

        ImGui.TextColored(ImGuiColors.DalamudRed,
            "這裡任何一個選項都可能造成非預期的行為，風險自負。");

        ImGui.Separator();

        bool debugOverlay = Configuration.Advanced.DebugOverlay;
        if (ImGui.Checkbox("啟用除錯浮動視窗", ref debugOverlay))
        {
            Configuration.Advanced.DebugOverlay = debugOverlay;
            Save();
        }

        using (ImRaii.Disabled(!debugOverlay))
        {
            using (ImRaii.PushIndent())
            {
                bool combatDataOverlay = Configuration.Advanced.CombatDataOverlay;
                if (ImGui.Checkbox("啟用戰鬥資料浮動視窗", ref combatDataOverlay))
                {
                    Configuration.Advanced.CombatDataOverlay = combatDataOverlay;
                    Save();
                }
            }
        }

        bool highlightNpc = Configuration.Advanced.HighlightSelectedNpc;
        if (ImGui.Checkbox("高亮與目前任務步驟相關的 NPC", ref highlightNpc))
        {
            Configuration.Advanced.HighlightSelectedNpc = highlightNpc;
            Save();
        }

        using (ImRaii.Disabled(!highlightNpc))
        {
            using (ImRaii.PushIndent())
            {
                var highlightColorNames = Enum.GetNames<ObjectHighlightColor>();
                var highlightColorValues = Enum.GetValues<ObjectHighlightColor>();
                var selectedHighlightColor = Array.IndexOf(highlightColorValues, Configuration.Advanced.HighlightColor);
                ImGui.SetNextItemWidth(150f);
                if (ImGui.Combo("高亮顏色", ref selectedHighlightColor, highlightColorNames, highlightColorNames.Length))
                {
                    Configuration.Advanced.HighlightColor = (ObjectHighlightColor)selectedHighlightColor;
                    Save();
                }
            }
        }

        bool neverFly = Configuration.Advanced.NeverFly;
        if (ImGui.Checkbox("停用飛行（即使該地區已解鎖）", ref neverFly))
        {
            Configuration.Advanced.NeverFly = neverFly;
            Save();
        }

        bool additionalStatusInformation = Configuration.Advanced.AdditionalStatusInformation;
        if (ImGui.Checkbox("顯示額外的狀態資訊", ref additionalStatusInformation))
        {
            Configuration.Advanced.AdditionalStatusInformation = additionalStatusInformation;
            Save();
        }

        if (additionalStatusInformation)
        {
            bool showTracked = Configuration.Advanced.ShowTracked;
            bool showDailies = Configuration.Advanced.ShowDailies;
            bool showDirector = Configuration.Advanced.ShowDirector;
            bool showActionManager = Configuration.Advanced.ShowActionManager;
            bool showNewGamePlus = Configuration.Advanced.ShowNewGamePlus;
            using (ImRaii.PushIndent())
            {
                ImGui.AlignTextToFramePadding();
                if (ImGui.Checkbox("顯示追蹤中的任務", ref showTracked))
                {
                    Configuration.Advanced.ShowTracked = showTracked;
                    Save();
                }
                if (ImGui.Checkbox("顯示已接取／已完成的每日任務", ref showDailies))
                {
                    Configuration.Advanced.ShowDailies = showDailies;
                    Save();
                }
                if (ImGui.Checkbox("顯示 Director 資訊", ref showDirector))
                {
                    Configuration.Advanced.ShowDirector = showDirector;
                    Save();
                }
                if (ImGui.Checkbox("顯示技能管理器", ref showActionManager))
                {
                    Configuration.Advanced.ShowActionManager = showActionManager;
                    Save();
                }
                if (ImGui.Checkbox("顯示新周目章節", ref showNewGamePlus))
                {
                    Configuration.Advanced.ShowNewGamePlus = showNewGamePlus;
                    Save();
                }
            }
        }

        ImGui.Separator();

        ImGui.Text("AutoDuty 設定");
        using (ImRaii.PushIndent())
        {
            ImGui.AlignTextToFramePadding();
            bool disableAutoDutyBareMode = Configuration.Advanced.DisableAutoDutyBareMode;
            if (ImGui.Checkbox("使用 AutoDuty 的循環前／循環中／循環後設定", ref disableAutoDutyBareMode))
            {
                Configuration.Advanced.DisableAutoDutyBareMode = disableAutoDutyBareMode;
                Save();
            }

            ImGui.SameLine();
            ImGuiComponents.HelpMarker(
                "用 Questionable 跑迷宮時，通常會關掉 AutoDuty 的循環設定，因為那些設定可能出問題（甚至把你的電腦關機）。");
        }

        ImGui.Separator();
        ImGui.Text("任務／互動略過");
        using (ImRaii.PushIndent())
        {
            bool skipAetherCurrents = Configuration.Advanced.SkipAetherCurrents;
            if (ImGui.Checkbox("不要接風脈泉／風脈泉任務", ref skipAetherCurrents))
            {
                Configuration.Advanced.SkipAetherCurrents = skipAetherCurrents;
                Save();
            }

            ImGui.SameLine();
            ImGuiComponents.HelpMarker("如果 Questionable 在主線期間沒幫你處理，漏掉的風脈泉／任務就得自己去補。沒有辦法自動補齊所有漏掉的風脈泉。");

            bool skipClassJobQuests = Configuration.Advanced.SkipClassJobQuests;
            if (ImGui.Checkbox("不要接職業／特職／職能任務", ref skipClassJobQuests))
            {
                Configuration.Advanced.SkipClassJobQuests = skipClassJobQuests;
                Save();
            }

            ImGui.SameLine();
            ImGuiComponents.HelpMarker("2.0、3.0 以及（70 級技能的）4.0 的職業技能都要靠任務解鎖。如果你打算用任務搜尋器／登入者搜尋排副本，不建議停用。");

            bool skipARealmRebornHardModePrimals = Configuration.Advanced.SkipARealmRebornHardModePrimals;
            if (ImGui.Checkbox("不要接 2.0 高難度蠻神任務", ref skipARealmRebornHardModePrimals))
            {
                Configuration.Advanced.SkipARealmRebornHardModePrimals = skipARealmRebornHardModePrimals;
                Save();
            }

            ImGui.SameLine();
            ImGuiComponents.HelpMarker("高難度伊弗利特／迦樓羅／泰坦是 2.5 任務「好意」以及進入 3.0 的必要條件。");

            bool skipCrystalTowerRaids = Configuration.Advanced.SkipCrystalTowerRaids;
            if (ImGui.Checkbox("不要接水晶塔任務", ref skipCrystalTowerRaids))
            {
                Configuration.Advanced.SkipCrystalTowerRaids = skipCrystalTowerRaids;
                Save();
            }

            ImGui.SameLine();
            ImGuiComponents.HelpMarker("水晶塔系列是 2.55 任務「凡事都有定期」以及進入 3.0 的必要條件。");

            bool preventQuestCompletion = Configuration.Advanced.PreventQuestCompletion;
            if (ImGui.Checkbox("不要完成任務", ref preventQuestCompletion))
            {
                Configuration.Advanced.PreventQuestCompletion = preventQuestCompletion;
                Save();
            }

            ImGui.SameLine();
            ImGuiComponents.HelpMarker("啟用後，Questionable 不會去交任務、完成任務。除了最後的繳交步驟以外，其他都照樣自動進行。");

            bool namazuPreferCraft = Configuration.Advanced.NamazuPreferCraft;
            if (ImGui.Checkbox("南瓜蟲：優先用製作職而非採集職", ref namazuPreferCraft))
            {
                Configuration.Advanced.NamazuPreferCraft = namazuPreferCraft;
                Save();
            }

            ImGui.SameLine();
            ImGuiComponents.HelpMarker("南瓜蟲族的友好部族任務可以用製作職或採集職完成，這裡設定你偏好哪一種。");

            bool showWindowOnStart = Configuration.Advanced.ShowWindowOnStart;
            if (ImGui.Checkbox("啟動時顯示視窗", ref showWindowOnStart))
            {
                Configuration.Advanced.ShowWindowOnStart = showWindowOnStart;
                Save();
            }

            ImGui.SameLine();
            ImGuiComponents.HelpMarker("啟用後，外掛載入時會顯示 Questionable 的進度視窗。");

            bool startMinimized = Configuration.Advanced.StartMinimized;
            if (ImGui.Checkbox("以最小化狀態啟動", ref startMinimized))
            {
                Configuration.Advanced.StartMinimized = startMinimized;
                Save();
            }

            ImGui.SameLine();
            ImGuiComponents.HelpMarker("啟用後，Questionable 的進度視窗載入時會是最小化狀態。");

            #if DEBUG
            bool openEditor = Configuration.Advanced.OpenEditor;
            if (ImGui.Checkbox("Open editor when starting quest", ref openEditor))
            {
                Configuration.Advanced.OpenEditor = openEditor;
                Save();
            }

            ImGui.SameLine();
            ImGuiComponents.HelpMarker("When enabled, Questionable will open the path for the current quest in your default text editor.");
            #endif
        }
    }
}