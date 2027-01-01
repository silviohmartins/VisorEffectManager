using System;
using System.Collections.Generic;
using System.Reflection;
using RenderStackStructure.ImageEffects.VisorEffectStructure;
using SPTushonka.Reflection.Patching;
using UnityEngine;
using VisorEffectRS = RenderStackStructure.ImageEffects.VisorEffectStructure.VisorEffect;

namespace VisorEffectManager.Patches
{
    /// <summary>
    /// Records the mask set on each VisorEffect. With the Narrow mask the game clears every
    /// texture on purpose, so it must not be restored when a removal setting is disabled.
    /// </summary>
    internal class FaceShieldMaskPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(VisorEffectRS).GetMethod(nameof(VisorEffectRS.SetMask), BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
        }

        [PatchPostfix]
        private static void Postfix(VisorEffectRS __instance, EMask mask)
        {
            VisorTextures.SetMask(__instance, mask);
        }
    }

    /// <summary>
    /// Applies the settings right before the visor is rendered. SetMask only runs when the helmet
    /// slot changes, so applying here also covers swapping the visor and toggling via hotkeys.
    /// </summary>
    internal class FaceShieldPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(VisorEffectRS).GetMethod(nameof(VisorEffectRS.Render), BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
        }

        [PatchPrefix]
        private static void Prefix(VisorEffectRS __instance)
        {
            // Same threshold the game uses to skip the effect entirely
            if (__instance.Intensity < 0.01f)
            {
                return;
            }

            VisorTextures.Apply(__instance);
        }
    }

    internal static class VisorTextures
    {
        // Key by native IL2CPP pointer because managed wrappers can be recreated across calls
        private static readonly HashSet<IntPtr> NarrowMask = new HashSet<IntPtr>();
        private static bool _errorLogged;

        internal static void SetMask(VisorEffectRS visor,  EMask mask)
        {
            if (visor == null)
            {
                return;
            }

            if (mask == EMask.Narrow)
            {
                NarrowMask.Add(visor.Pointer);
            }
            else
            {
                NarrowMask.Remove(visor.Pointer);
            }
        }

        internal static void Apply(VisorEffectRS visor)
        {
            try
            {
                if (VisorEffectManager.RemoveGlassDamage == null ||
                    VisorEffectManager.RemoveScratches == null ||
                    VisorEffectManager.RemoveBlur == null ||
                    VisorEffectManager.RemoveDistortion == null)
                {
                    return;
                }

                Material material = visor._material;
                if (material == null)
                {
                    return;
                }

                var profile = visor._profile;
                if (profile == null)
                {
                    return;
                }

                bool narrow = NarrowMask.Contains(visor.Pointer);

                // Removed effects get null; otherwise restore the game's default texture (see VisorEffect.SetDefault)
                material.SetTexture("_GlassDamageTex", VisorEffectManager.RemoveGlassDamage.Value || narrow ? null : visor._glassDamageRenderTexture);
                material.SetTexture("_ScratchesTex", VisorEffectManager.RemoveScratches.Value || narrow ? null : profile.Scratches);
                material.SetTexture("_BlurMask", VisorEffectManager.RemoveBlur.Value || narrow ? null : profile.BlurMask);
                material.SetTexture("_DistortMask", VisorEffectManager.RemoveDistortion.Value || narrow ? null : profile.DistortMask);
            }
            catch (Exception ex)
            {
                // Runs every frame, so only log the first failure
                if (!_errorLogged)
                {
                    _errorLogged = true;
                    VisorEffectManager.LogSource?.LogError($"FaceShieldPatch: Error applying visor settings - {ex.Message}\n{ex.StackTrace}");
                }
            }
        }
    }
}
