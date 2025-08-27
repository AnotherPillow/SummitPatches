using System;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics              ;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Locations;

namespace BeaSummitPatches
{
    /// <summary>The mod entry point.</summary>
    internal sealed class ModEntry : Mod
    {
        public static IMonitor smonitor;
        internal static Action<GameLocation, GameTime> GameLocation_UpdateWhenCurrentLocation_Call = null!;
        public override void Entry(IModHelper helper)
        {
            ModEntry.smonitor = this.Monitor;
            var harmony = new Harmony(this.ModManifest.UniqueID);

            // harmony.Patch(
            //     //         public TemporaryAnimatedSprite(string textureName, Rectangle sourceRect, float animationInterval, int animationLength, int numberOfLoops, Vector2 position, bool flicker, bool flipped, float layerDepth, float alphaFade, Color color, float scale, float scaleChange, float rotation, float rotationChange, bool local = false)        

            //     //                original: AccessTools.Constructor(typeof(SDate), new Type[] { typeof(int), typeof(string), typeof(int), typeof(bool) }),
            //     original: AccessTools.Constructor(typeof(TemporaryAnimatedSprite), new Type[] { typeof(string), typeof(Rectangle), typeof(float), typeof(int), typeof(int), typeof(Vector2), typeof(bool), typeof(bool), typeof(float), typeof(float), typeof(Color), typeof(float), typeof(float), typeof(float), typeof(float), typeof(bool) }),
            //     postfix: new HarmonyMethod(typeof(ModEntry), nameof(ModEntry.TemporaryAnimatedSprite_Constructor_Postfix))
            // );
            // https://github.com/Mushymato/HaveMoreKids/blob/main/HaveMoreKids/Framework/Patches/Child.cs#L30 - MPL2.0

            var baseMethod = typeof(GameLocation).GetMethod(
                "UpdateWhenCurrentLocation",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
            );

            var dm = new DynamicMethod(
                "GameLocation_UpdateWhenCurrentLocation",
                typeof(void),
                new[] { typeof(GameLocation), typeof(GameTime) },
                typeof(GameLocation)
            );

            var il = dm.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ldarg_1);
            il.Emit(OpCodes.Call, baseMethod);
            il.Emit(OpCodes.Ret);

            GameLocation_UpdateWhenCurrentLocation_Call =
                (Action<GameLocation, GameTime>)dm.CreateDelegate(typeof(Action<GameLocation, GameTime>));

            harmony.Patch(
                original: AccessTools.Method(typeof(StardewValley.Locations.Summit), nameof(StardewValley.Locations.Summit.UpdateWhenCurrentLocation)),
                prefix: new HarmonyMethod(typeof(ModEntry), nameof(ModEntry.UpdateWhenCurrentLocation_Prefix)),
                postfix: new HarmonyMethod(typeof(ModEntry), nameof(ModEntry.UpdateWhenCurrentLocation_Postfix))
            );

        }

        // return false to skip original, true to run the original
        public static bool UpdateWhenCurrentLocation_Prefix(Summit __instance, GameTime time)
        {
            // smonitor.Log("prefix called!", LogLevel.Info);
            GameLocation_UpdateWhenCurrentLocation_Call(__instance, time);

            return false;
        }

        public static void UpdateWhenCurrentLocation_Postfix(Summit __instance)
        {
            // smonitor.Log("postfix called!", LogLevel.Info);
        }
    }
}
