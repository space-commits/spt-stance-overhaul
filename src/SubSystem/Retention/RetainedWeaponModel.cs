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
    /// A model of a weapon that isn't in hands, for show only: no animator, colliders or shooting.
    /// EFT can only hold one item, so this is what stays visible in the left hand. Its lasers and lights stay on.
    /// </summary>
    internal class RetainedWeaponModel
    {
        private readonly GameObject _model;
        private readonly Transform _view;   // placed where EFT places the item in hands
        private readonly Transform _weapon; // the weapon bone, relative to the view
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
            // the weapon is in hands, so its bundles are loaded and this doesn't have to be async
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
            // LaserBeamFovShearPatch only corrects the local player's lasers, and EFT only marks those when they're toggled.
            // It can stay on in the pool: another player's weapon isn't squashed, so there's nothing to correct
            foreach (LaserBeam laser in model.GetComponentsInChildren<LaserBeam>(true))
                laser.SetOwner(true);

            // same layers EFT gives the weapon in hands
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

        // picks the same grip EFT does for the weapon in hands (Player.UpdateFirstPersonGrip)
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

        // HandPoser reads one entry per finger bone and would throw every frame on a grip with fewer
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
        /// EFT squashes the arms and the weapon in hands along the view axis, depending on FOV.
        /// Without the same squash the hand wouldn't line up with the grip on screen.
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
                // Destroy waits for the end of the frame, by then the model may be in use again
                _fallbackGrip.transform.SetParent(null, false);
                Object.Destroy(_fallbackGrip);
            }

            if (_model != null)
            {
                // the model goes back to EFT's pool and gets reused, so undo everything done to it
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
