using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ZuwuLegacy.Common.Systems;

namespace ZuwuLegacy.Common.Commands
{
    public class TangRelicCommand : ModCommand
    {
        public override CommandType Type => CommandType.Chat;
        public override string Command => "tmrelic";
        public override string Usage => "/tmrelic";
        public override string Description => "传送到唐朝遗迹调试坐标。";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            Point16 origin = TangRelicWorld.tangRelicOrigin;
            if (origin == Point16.NegativeOne)
            {
                caller.Reply("当前世界没有记录唐朝遗迹坐标。请用最新版本重新生成世界。", Color.OrangeRed);
                return;
            }

            Vector2 target = new Vector2((origin.X - 10) * 16f, (origin.Y + 22) * 16f);
            caller.Player.Teleport(target, TeleportationStyleID.RodOfDiscord);
            caller.Reply($"已传送到唐朝遗迹附近：tile ({origin.X}, {origin.Y})。", Color.Gold);
        }
    }
}

