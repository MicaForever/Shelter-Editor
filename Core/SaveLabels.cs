using System.Collections.Generic;

namespace ShelteredSE.Core
{
    /// <summary>界面显示用的中文名。不参与 XML 定位，节点名保持原样。</summary>
    public static class SaveLabels
    {
        private static readonly Dictionary<string, string> SaveInfo = new Dictionary<string, string>
        {
            { "version", "存档版本" },
            { "familyName", "家庭名称" },
            { "daysSurvived", "生存天数" },
            { "timestamp", "存档时间" },
            { "relocations", "迁徙次数" },
            { "relocate", "是否迁徙" },
            { "rainDifficulty", "降雨难度" },
            { "resourcesDifficulty", "资源难度" },
            { "breachDifficulty", "入侵难度" },
            { "factionDifficulty", "派系难度" },
            { "moodDifficulty", "情绪难度" },
            { "mapSize", "地图大小" },
            { "fogSetting", "迷雾设置" },
            { "difficultySetting", "难度设置" },
            { "userId", "用户 ID" },
            { "encounters", "遭遇次数" },
            { "resources", "资源数量" },
            { "timeLimit", "时限" },
            { "spawnDifficulty", "刷新难度" },
            { "encountersDifficulty", "遭遇难度" }
        };

        private static readonly Dictionary<string, string> TreeTop = new Dictionary<string, string>
        {
            { "SaveInfo", "存档信息" },
            { "FamilyMembers", "家庭成员" },
            { "spawned_objects", "已生成物体" },
            { "CraftingManager", "制作管理" },
            { "LitterManager", "杂物管理" },
            { "NpcVisitManager", "NPC 访客" },
            { "EncounterManager", "遭遇管理" },
            { "TutorialManager", "教程管理" },
            { "FamilyManager", "家庭管理" },
            { "ExplorationManager", "探索管理" },
            { "FactionMan", "派系管理" },
            { "InteractionManager", "交互管理" },
            { "InventoryManager", "物品管理" },
            { "WeatherManager", "天气管理" },
            { "EnvironmentManager", "环境管理" },
            { "FoodManager", "食物管理" },
            { "WaterManager", "水资源管理" },
            { "EntertainmentManager", "娱乐管理" },
            { "ActivityLog", "活动日志" },
            { "Journal", "日志" },
            { "FireManager", "火灾管理" },
            { "BreachMan", "入侵管理" },
            { "QuestManager", "任务管理" },
            { "DifficultyManager", "难度管理" },
            { "initial_objects", "初始物体" },
            { "iconOffTimer", "图标计时" },
            { "Item_Bin", "物品回收" },
            { "background_features", "背景特征" },
            { "EncounterGenerator", "遭遇生成" },
            { "RelocationManager", "迁徙管理" },
            { "ShelterRoomGrid", "避难所房间网格" },
            { "ObjectManager", "物体管理" },
            { "GameTime", "游戏时间" },
            { "Map", "地图" }
        };

        public static string ForSaveInfo(string nodeName)
        {
            return SaveInfo.TryGetValue(nodeName, out var cn) ? cn : SplitCamel(nodeName);
        }

        public static string ForTreeNode(string nodeName, bool topLevel)
        {
            if (topLevel && TreeTop.TryGetValue(nodeName, out var top))
            {
                return top + " (" + nodeName + ")";
            }

            if (TreeField.TryGetValue(nodeName, out var field))
            {
                return field;
            }

            // 槽位 / 成员 / 物体 这类带序号的节点
            if (nodeName.StartsWith("member_") && int.TryParse(nodeName.Substring(7), out var memberIndex))
            {
                return "成员 " + memberIndex;
            }
            if (nodeName.Length > 1 && nodeName[0] == 'i' && int.TryParse(nodeName.Substring(1), out var slot))
            {
                return "槽位 " + slot;
            }
            if (nodeName.StartsWith("object_") && int.TryParse(nodeName.Substring(7), out var objIndex))
            {
                return "物体 " + objIndex;
            }

            return nodeName;
        }

        /// <summary>任意层级都能识别的字段名（覆盖存档中出现频率最高的节点）。</summary>
        private static readonly Dictionary<string, string> TreeField = new Dictionary<string, string>
        {
            { "type", "类型" }, { "discovered", "已发现" }, { "count", "数量" }, { "items", "物品列表" },
            { "visible", "可见" }, { "active", "激活" }, { "activated", "已激活" }, { "enabled", "已启用" },
            { "locked", "已锁定" }, { "paused", "已暂停" }, { "value", "数值" }, { "maxValue", "最大值" },
            { "level", "等级" }, { "experience", "经验" }, { "cap", "上限" }, { "id", "ID" }, { "name", "名称" },
            { "path", "路径" }, { "recipe", "配方" }, { "features", "特征" }, { "jobs", "工作" },
            { "automation", "自动化" }, { "health", "健康" }, { "hunger", "饥饿" }, { "loyalty", "忠诚" },
            { "percentage", "百分比" }, { "cooldownTime", "冷却时间" }, { "integrity", "完整度" },
            { "light", "灯光" }, { "lightEnabled", "灯光开启" }, { "occupiedByunc", "占用状态" },
            { "isSearchable", "可搜索" }, { "questInvisible", "任务隐藏" }, { "questInstanceId", "任务实例 ID" },
            { "restockDays", "补货天数" }, { "dateVisited", "到访日期" }, { "timesRestocked", "补货次数" },
            { "showLastVisited", "显示上次到访" }, { "hiddenItemsUnlocked", "隐藏物品已解锁" },
            { "locItemCount", "地点物品数" }, { "comItemCount", "通用物品数" },
            { "nextChangeTime", "下次变化时间" }, { "nextIncreaseTime", "下次增长时间" },
            { "nextDegradeTime", "下次腐坏时间" }, { "incMultiplier", "增长倍率" },
            { "isBeingUpgraded", "正在升级" }, { "stopUpgrading", "停止升级" },
            { "memberIDUpgrade", "升级成员 ID" }, { "upgrade_levels", "升级等级" },
            { "autoDegrade", "自动腐坏" }, { "degradeInterval", "腐坏间隔" }, { "ductTaped", "已用胶带修补" },
            { "beingFixed", "修理中" }, { "brokenTime", "损坏时间" }, { "burning", "燃烧中" },
            { "fireTime", "起火时间" }, { "damageTime", "受损时间" }, { "objType", "物体类型" },
            { "is_painted", "已粉刷" }, { "graffitiCount", "涂鸦数量" }, { "wall", "墙面" }, { "wires", "电线" },
            { "pendingDeath", "濒死状态" }, { "immuneUntil", "免疫至" }, { "catatonic", "紧张症" },
            { "unconscious", "昏迷" }, { "adopted", "已收养" }, { "away", "外出" }, { "ghostId", "幽灵 ID" },
            { "character_id", "角色 ID" }, { "CharacterPreset", "角色预设" }, { "preset_id", "预设 ID" },
            { "mesh_id", "模型 ID" }, { "first_name", "名" }, { "last_name", "姓" },
            { "head_tex", "头部贴图" }, { "torso_tex", "躯干贴图" }, { "leg_tex", "腿部贴图" },
            { "overlay_torso", "躯干叠加" }, { "torsoOverlay", "躯干叠加" },
            { "skin_color", "肤色" }, { "hair_color", "发色" }, { "shirt_color", "上衣颜色" },
            { "pants_color", "裤子颜色" }, { "personality", "性格" }, { "weapon", "武器" },
            { "equipped1", "装备 1" }, { "equipped2", "装备 2" },
            { "str", "力量" }, { "dex", "灵巧" }, { "per", "感知" }, { "cha", "魅力" }, { "int", "智力" },
            { "isStrength", "是否优势" }, { "strength", "优势" }, { "weakness", "弱点" },
            { "species", "物种" }, { "backgroundNPC", "背景 NPC" }, { "flipMesh", "翻转模型" },
            { "transform", "变换" }, { "pos", "位置" }, { "rot", "旋转" }, { "scale", "缩放" },
            { "start_time", "开始时间" }, { "end_time", "结束时间" }, { "selectable", "可选中" },
            { "disableable", "可禁用" }, { "BurnableObject", "可燃物体" }, { "UpgradeObject", "可升级物体" },
            { "version", "版本" }, { "familyName", "家庭名称" }, { "daysSurvived", "生存天数" },
            { "timestamp", "存档时间" }, { "relocations", "迁徙次数" }, { "relocate", "是否迁徙" },
            { "rainDifficulty", "降雨难度" }, { "mapSize", "地图大小" }, { "fogSetting", "迷雾设置" },
            { "difficultySetting", "难度设置" }, { "userId", "用户 ID" },
            { "resourcesDifficulty", "资源难度" }, { "breachDifficulty", "入侵难度" },
            { "factionDifficulty", "派系难度" }, { "moodDifficulty", "情绪难度" },
            { "encountersDifficulty", "遭遇难度" }, { "spawnDifficulty", "刷新难度" },
            { "encounters", "遭遇次数" }, { "resources", "资源数量" }, { "timeLimit", "时限" }
        };

        private static string SplitCamel(string name)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i])) sb.Append(' ');
                sb.Append(name[i]);
            }
            var text = sb.ToString();
            return text.Length > 0 ? char.ToUpper(text[0]) + text.Substring(1) : text;
        }
    }
}
