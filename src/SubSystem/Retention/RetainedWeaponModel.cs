using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Pose = UnityEngine.Pose;

namespace StanceOverhaul.SubSystem.Retention
{
    /// <summary>
    /// The weapon shown in the left hand. Just a model, without animator, colliders or shooting. Lasers and lights work.
    /// </summary>
    internal class RetainedWeaponModel
    {
        private readonly GameObject _model;
        private readonly Transform _view;   // placed where EFT places the item in hands
        private readonly Transform _weapon; // the weapon bone
        private readonly List<Collider> _disabledColliders = new List<Collider>();

        private UnityEngine.Animator? _disabledAnimator;
        private GripPose _leftGrip = null!;
        private GameObject? _fallbackGrip;
        private bool _canPoseFingers;

        /// <summary>
        /// The left hand's grip, relative to the weapon bone.
        /// </summary>
        public Pose LeftGrip { get; private set; }

        public TacticalComboVisualController[] TacticalDevices { get; }

        public bool IsAlive => _model != null && _weapon != null && _leftGrip != null;

        /// <summary>
        /// Null if the model has no weapon bone or nothing for the left hand to hold.
        /// </summary>
        public static RetainedWeaponModel? Create(Player player, Weapon weapon)
        {
            // the bundles are already loaded, so this doesn't have to be async
            GameObject model = Singleton<ObjectsFactory>.Instance.CreateItem(weapon, false);
            if (model == null) return null;

            var retained = new RetainedWeaponModel(model);
            if (retained.AlignToWeaponBone() && retained.FindLeftGrip(player))
                return retained;

            retained.Destroy(player);
            return null;
        }

        private RetainedWeaponModel(GameObject model)
        {
            _model = model;

            _view = new GameObject("RetainedWeaponView").transform;
            _weapon = new GameObject("RetainedWeapon").transform;
            _weapon.SetParent(_view, false);

            _disabledAnimator = model.GetComponentInChildren<UnityEngine.Animator>();
            if (_disabledAnimator != null && _disabledAnimator.enabled)
                _disabledAnimator.enabled = false;
            else
                _disabledAnimator = null;

            foreach (Collider collider in model.GetComponentsInChildren<Collider>(true))
            {
                if (!collider.enabled) continue;
                collider.enabled = false;
                _disabledColliders.Add(collider);
            }

            TacticalDevices = model.GetComponentsInChildren<TacticalComboVisualController>(true);
            // LaserBeamFovShearPatch only corrects the local player's lasers, and EFT only sets the owner when they're toggled
            foreach (LaserBeam laser in model.GetComponentsInChildren<LaserBeam>(true))
                laser.SetOwner(true);

            // same as the weapon in hands
            TransformTools.SetLayersRecursively<MeshRenderer>(model, LayerMask.NameToLayer("Player"), "Shells");
            model.SetActive(true);
        }


        private bool AlignToWeaponBone()
        {
            Transform? bone = FindBone(ECharacterWeaponBones.weapon);
            if (bone == null) return false;

            Transform model = _model.transform;
            model.SetParent(_weapon, false);
            model.localPosition = Vector3.zero;
            model.localRotation = Quaternion.identity;
            model.localRotation = Quaternion.Inverse(bone.rotation) * _weapon.rotation;
            model.position += _weapon.position - bone.position;
            return true;
        }

        private Transform? FindBone(ECharacterWeaponBones bone)
        {
            TransformLinks links = _model.GetComponentInChildren<TransformLinks>(true);
            return links != null ? links.GetTransformOutOfRangeSafe(bone) : null;
        }

        // same pick as Player.UpdateFirstPersonGrip
        private bool FindLeftGrip(Player player)
        {
            _leftGrip = _model.GetComponentsInChildren<GripPose>()
                .Where(g => g.Hand == GripPose.EHand.Left && g.GripType != GripPose.EGripType.Alternative)
                .OrderByDescending(g => g.GripType == GripPose.EGripType.UnderbarrelWeapon)
                .ThenByDescending(g => HandPoser.NumParents(g.transform, _model.transform))
                .FirstOrDefault();

            if (_leftGrip == null)
            {
                Transform? marker = FindBone(ECharacterWeaponBones.weapon_L_IK_marker);
                if (marker == null) return false;

                _fallbackGrip = new GameObject("RetainedWeaponGrip");
                _fallbackGrip.transform.SetParent(marker, false);
                _leftGrip = _fallbackGrip.AddComponent<GripPose>();
            }

            LeftGrip = PoseMath.RelativeTo(PoseMath.Of(_weapon), PoseMath.Of(_leftGrip.transform));
            _canPoseFingers = CanPoseFingers(player.HandPosers[0]);
            return true;
        }

        // HandPoser throws if the grip has fewer entries than the hand has bones
        private bool CanPoseFingers(HandPoser hand)
        {
            int entries = _leftGrip.IsCached ? _leftGrip.Fingers?.Length ?? 0 : _leftGrip.GetComponentsInChildren<Transform>().Length;
            return entries >= hand.Children.Length;
        }

        public void SetPose(Pose view, Pose weapon)
        {
            _view.localScale = Vector3.one;
            _view.SetPositionAndRotation(view.position, view.rotation);
            _weapon.localPosition = weapon.position;
            _weapon.localRotation = weapon.rotation;
        }

        /// <summary>
        /// EFT squashes the arms along the view axis depending on FOV, the model needs the same to line up with the hand.
        /// </summary>
        public void ApplyFovSquash(float scale)
        {
            _view.localScale = new Vector3(1f, 1f, scale);
        }

        public void GripWithFingers(Player player)
        {
            if (_canPoseFingers)
                player.HandPosers[0].MapIkPalm(_leftGrip);
        }

        public void PlaySound(string eventName)
        {
            BaseSoundPlayer soundPlayer = _model.GetComponentInChildren<BaseSoundPlayer>(true);
            if (soundPlayer == null || !Singleton<BetterAudio>.Instantiated) return;

            BaseSoundPlayer.SoundElement? sound = soundPlayer.AdditionalSounds?
                .Find(s => s != null && (s.EventName == eventName || s.EventName == "Snd" + eventName));
            AudioClip? clip = sound?.RandomSoundClip;
            if (clip == null) return;

            Singleton<BetterAudio>.Instance.PlayNonspatial(clip, BetterAudio.AudioSourceGroupType.Weaponry, 0f, sound!.Volume);
        }

        public void Destroy(Player? player)
        {
            if (player != null && _canPoseFingers)
                player.HandPosers[0].MapIkPalm(null);

            if (_fallbackGrip != null)
            {
                // Destroy is delayed, the model could be in use again by then
                _fallbackGrip.transform.SetParent(null, false);
                Object.Destroy(_fallbackGrip);
            }

            if (_model != null)
            {
                // it goes back to EFT's pool, so undo our changes
                foreach (Collider collider in _disabledColliders)
                {
                    if (collider != null)
                        collider.enabled = true;
                }
                if (_disabledAnimator != null)
                    _disabledAnimator.enabled = true;

                _view.localScale = Vector3.one;
                AssetPoolObject.ReturnToPool(_model);
            }

            if (_view != null)
                Object.Destroy(_view.gameObject);
        }
    }
}
