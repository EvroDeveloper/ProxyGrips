using UnityEngine;
using SLZ.Marrow;

namespace GripProxy.Grips
{
    [AddComponentMenu("MarrowSDK/Grips/Barrel Grip (Proxy)")]
    public class BarrelGripProxy : GripProxy<BarrelGrip>
    {
        [Space(10)]
        [Header("Required Settings")]
        public CapsuleCollider capsuleCollider;

        protected override string gripName => "brl_grip";
        protected override Collider Collider => capsuleCollider;

        public override void SetupGrip(BarrelGrip createdGrip)
        {
            CapsuleCollider capCol = createdGrip.gameObject.AddComponent<CapsuleCollider>();
            capCol.center = capsuleCollider.center;
            capCol.height = capsuleCollider.height;
            capCol.radius = capsuleCollider.radius;
            capCol.direction = capsuleCollider.direction;
            capCol.isTrigger = true;

            DefaultSetupTargetGrip(createdGrip, FindHandPose("HalfCylinder"));

            createdGrip.CapsuleCollider = capCol;
            createdGrip.ringThickness = 0.02f;
            createdGrip.ringHandPose = FindHandPose("BoxSandwichGrip");
            createdGrip.ringMinBreakForce = float.PositiveInfinity;
            createdGrip.ringMaxBreakForce = float.PositiveInfinity;
            createdGrip.sideHandPose = FindHandPose("SoftGrab");
            createdGrip.sideMinBreakForce = float.PositiveInfinity;
            createdGrip.sideMaxBreakForce = float.PositiveInfinity;
            createdGrip.edgeHandPose = FindHandPose("HalfCylinder");
            createdGrip.edgeMinBreakForce = float.PositiveInfinity;
            createdGrip.edgeMaxBreakForce = float.PositiveInfinity;
            createdGrip.capHandPose = FindHandPose("SoftGrab");
            createdGrip.capMinBreakForce = float.PositiveInfinity;
            createdGrip.capMaxBreakForce = float.PositiveInfinity;
            createdGrip.enabledCaps = BarrelGrip.Caps.NegativeCap | BarrelGrip.Caps.PositiveCap;
        }
    }
}