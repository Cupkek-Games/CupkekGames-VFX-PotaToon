using UnityEngine;
using PotaToon;
using CupkekGames.Fadeables;

namespace CupkekGames.VFX.PotaToon
{
    /// <summary>
    /// Drives PotaToonCharacter.ditherFadeMaxZ via the Fadeable system.
    /// Configure _in (visible, e.g. 0.5) and _out (invisible, e.g. 9999) in the inspector.
    /// FadeOut → maxZ ramps to _out → character fully dithers away.
    /// FadeIn  → maxZ ramps to _in  → character becomes visible.
    /// </summary>
    public class PotatoonFadeableDither : FadeableMono
    {
        private PotaToonCharacter _character;

        protected override void Awake()
        {
            base.Awake();

            _character = GetComponent<PotaToonCharacter>();
            if (_character == null)
            {
                _character = GetComponentInParent<PotaToonCharacter>();
            }

            if (_character == null)
            {
                Debug.LogError($"[PotatoonFadeableDither] {gameObject.name}: No PotaToonCharacter found!", this);
                return;
            }
        }

        protected override void OnEnable()
        {
            Fadeable.OnApply += Apply;

            if (_character != null)
            {
                _character.useDitherFade = true;
                ResetPassStates();
            }

            base.OnEnable();
        }

        protected override void OnDisable()
        {
            Fadeable.OnApply -= Apply;

            if (_character != null)
            {
                _character.useDitherFade = false;
            }

            base.OnDisable();
        }

        /// <summary>
        /// Refreshes PotaToonCharacter's cached material list. Call after material
        /// instances are created (e.g. via renderer.materials) so the character —
        /// and <see cref="ResetPassStates"/> — operate on the instances instead of
        /// the shared materials cached at its Awake.
        /// </summary>
        public void UpdateMaterials()
        {
            if (_character == null) return;

            _character.UpdateMaterials();
        }

        /// <summary>
        /// Re-enables the standard rendering passes on all materials managed by PotaToonCharacter.
        /// Call after material instances are created (e.g. via renderer.materials) to fix black
        /// materials caused by stale pass states inherited from shared materials.
        /// </summary>
        public void ResetPassStates()
        {
            if (_character == null) return;

            foreach (Material mat in _character.allMaterials)
            {
                if (mat != null && mat.HasProperty("_UseDitherFade"))
                {
                    mat.SetShaderPassEnabled("UniversalForward", true);
                    mat.SetShaderPassEnabled("SRPDefaultUnlit", true);
                    mat.SetShaderPassEnabled("OpaqueDitherFade", false);
                    mat.SetShaderPassEnabled("OpaqueDitherFadeOutline", false);
                }
            }
        }

        private void Apply()
        {
            if (_character == null) return;

            _character.ditherFadeMaxZ = Fadeable.Value;
        }
    }
}
