using System;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ZuwuLegacy.Common.Worldgen
{
    public static class StructureHelperBridge
    {
        public const string ModName = "StructureHelper";

        public static bool TryPlaceStructure(TangRelicStructureTemplate template, Point16 topLeft, Mod owner, out string reason)
        {
            reason = string.Empty;

            if (!ModLoader.TryGetMod(ModName, out Mod structureHelper))
            {
                reason = "StructureHelper mod is not loaded.";
                return false;
            }

            bool hasSingleStructure = owner.FileExists($"{template.Path}.shstruct");
            bool hasMultiStructure = owner.FileExists($"{template.Path}.shmstruct");

            if (!hasSingleStructure && !hasMultiStructure)
            {
                reason = $"Missing StructureHelper template asset: {template.Path}.shstruct or {template.Path}.shmstruct.";
                return false;
            }

            return hasSingleStructure
                ? TryInvokeGenerator(structureHelper, "StructureHelper.API.Generator", "GenerateStructure", template.Path, topLeft, owner, out reason)
                : TryInvokeGenerator(structureHelper, "StructureHelper.API.MultiStructureGenerator", "GenerateMultistructureRandom", template.Path, topLeft, owner, out reason);
        }

        public static Rectangle GetReservedArea(Point16 topLeft, Point16 size, int padding = 8)
        {
            return new Rectangle(
                topLeft.X - padding,
                topLeft.Y - padding,
                size.X + padding * 2,
                size.Y + padding * 2);
        }

        private static bool TryInvokeGenerator(Mod structureHelper, string typeName, string methodName, string path, Point16 topLeft, Mod owner, out string reason)
        {
            reason = string.Empty;

            Type generatorType = structureHelper.GetType().Assembly.GetType(typeName);
            if (generatorType is null)
            {
                reason = $"StructureHelper API type not found: {typeName}.";
                return false;
            }

            Type genFlagsType;
            try
            {
                genFlagsType = GetGenFlagsType(structureHelper);
            }
            catch (Exception ex)
            {
                reason = $"StructureHelper GenFlags API not found: {ex.Message}";
                return false;
            }

            MethodInfo method = generatorType.GetMethod(
                methodName,
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                new[] { typeof(string), typeof(Point16), typeof(Mod), typeof(bool), typeof(bool), genFlagsType },
                modifiers: null);

            if (method is null)
            {
                reason = $"StructureHelper API method not found: {typeName}.{methodName}.";
                return false;
            }

            object genFlagsNone = Enum.ToObject(genFlagsType, 0);

            try
            {
                method.Invoke(null, new object[] { path, topLeft, owner, false, false, genFlagsNone });
                return true;
            }
            catch (TargetInvocationException ex) when (ex.InnerException is not null)
            {
                reason = $"StructureHelper generation failed for {path}: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}";
                return false;
            }
            catch (Exception ex)
            {
                reason = $"StructureHelper generation failed for {path}: {ex.GetType().Name}: {ex.Message}";
                return false;
            }
        }

        private static Type GetGenFlagsType(Mod structureHelper)
        {
            Type genFlagsType = structureHelper.GetType().Assembly.GetType("StructureHelper.GenFlags");
            if (genFlagsType is null)
                throw new InvalidOperationException("StructureHelper.GenFlags type not found.");

            return genFlagsType;
        }
    }
}
