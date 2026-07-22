using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Terraria;
using TerrariaApi.Server;
using TShockAPI;
using TShockAPI.Hooks;

namespace TownNPCImmunePlugin
{
    [ApiVersion(2, 1)]
    public class TownNPCImmunePlugin : TerrariaPlugin
    {
        public override string Name => "TownNPCImmune";
        public override string Author => "Custom";
        public override Version Version => new Version(4, 1, 0);
        public override string Description => "城镇NPC免疫伤害";

        public static Config ConfigData = new Config();
        private static string ConfigPath => Path.Combine(TShock.SavePath, "城镇NPC免疫配置.json");

        public TownNPCImmunePlugin(Main game) : base(game) { }

        public override void Initialize()
        {
            LoadConfig();
            ServerApi.Hooks.GameUpdate.Register(this, OnGameUpdate);
            GeneralHooks.ReloadEvent += OnReload;
            
            TShock.Log.ConsoleInfo($"[TownNPCImmune] 配置已加载");
            TShock.Log.ConsoleInfo($"[TownNPCImmune] 免疫敌怪伤害: {ConfigData.免疫敌怪伤害}");
            TShock.Log.ConsoleInfo($"[TownNPCImmune] 免疫玩家伤害: {ConfigData.免疫玩家伤害}");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ServerApi.Hooks.GameUpdate.Deregister(this, OnGameUpdate);
                GeneralHooks.ReloadEvent -= OnReload;
            }
            base.Dispose(disposing);
        }

        private void LoadConfig()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath, Encoding.UTF8);
                    ConfigData = JsonSerializer.Deserialize<Config>(json) ?? new Config();
                }
                else
                {
                    ConfigData = new Config();
                    SaveConfig();
                }
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[TownNPCImmune] 加载配置失败: {ex.Message}");
                ConfigData = new Config();
            }
        }

        private void SaveConfig()
        {
            try
            {
                string json = JsonSerializer.Serialize(ConfigData, new JsonSerializerOptions 
                { 
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                File.WriteAllText(ConfigPath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError($"[TownNPCImmune] 保存配置失败: {ex.Message}");
            }
        }

        private void OnReload(ReloadEventArgs args)
        {
            LoadConfig();
            args.Player?.SendSuccessMessage("[TownNPCImmune] 配置已重载");
            TShock.Log.ConsoleInfo($"[TownNPCImmune] 免疫敌怪伤害: {ConfigData.免疫敌怪伤害}");
            TShock.Log.ConsoleInfo($"[TownNPCImmune] 免疫玩家伤害: {ConfigData.免疫玩家伤害}");
        }

        private void OnGameUpdate(EventArgs args)
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                
                if (!npc.active || !npc.townNPC) continue;

                // 免疫敌怪伤害 - 免疫帧
                if (ConfigData.免疫敌怪伤害)
                {
                    for (int p = 0; p < npc.immune.Length; p++)
                    {
                        npc.immune[p] = 30;
                    }
                }

                // 免疫玩家伤害 - 恢复满血（玩家伤害不走免疫帧）
                if (ConfigData.免疫玩家伤害)
                {
                    npc.life = npc.lifeMax;
                }
            }
        }
    }

    public class Config
    {
        public bool 免疫玩家伤害 { get; set; } = false;
        public bool 免疫敌怪伤害 { get; set; } = true;
    }
}