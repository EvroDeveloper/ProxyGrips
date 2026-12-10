using UnityEngine;
using SLZ.Marrow;
using System;

namespace GripProxy.Grips
{
    [AddComponentMenu("MarrowSDK/Grips/Box Grip (Proxy)")]
    public class BoxGripProxy : GripProxy<BoxGrip>
    {
        [Space(10)]
        [Header("Required Settings")]
        public BoxCollider boxCollider;

        //[Space(10)]
        //[Header("Optional Settings")]
        //public BoxGrip.Faces enabledFaces;

        protected override string gripName => "box_grip";
        protected override Collider Collider => boxCollider;

        public override void SetupGrip(BoxGrip grip)
        {
            BoxCollider triggerCol = grip.gameObject.AddComponent<BoxCollider>();
            triggerCol.isTrigger = true;
            triggerCol.center = boxCollider.center;
            triggerCol.size = boxCollider.size;

            DefaultSetupTargetGrip(grip, null);

            grip.sandwichSize = 0.15f;
            grip.edgePadding = 0.1f;
            grip.faceInsetdistance = 0f;
            grip.faceDepth = 0f;

            grip.sandwichHandPose = FindHandPose("BoxSandwichGrip");
            grip.canBeSandwichedGrabbed = true;

            grip.edgeHandPose = FindHandPose("BoxEdgeGrip");
            grip.edgeHandPoseRadius = 0.05f;
            grip.canBeEdgeGrabbed = true;

            grip.cornerHandPose = FindHandPose("BoxCornerGrip");
            grip.cornerHandPoseRadius = 0.05f;
            grip.canBeCornerGrabbed = true;

            grip.faceHandPose = FindHandPose("BoxFaceGrip");
            grip.faceHandPoseRadius = 1f;
            grip.canBeFaceGrabbed = true;

            // i think these are right hex codes
            grip.enabledFaces = (BoxGrip.Faces)0x3f;
            grip.enabledEdges = (BoxGrip.Edges)0xfff;
            grip.enabledCorners = (BoxGrip.Corners)0xff;

            grip._boxCollider = triggerCol;
        }
    }
}