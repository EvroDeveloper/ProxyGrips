using UnityEngine;
using SLZ.Marrow;

namespace GripProxy.Grips
{
    [AddComponentMenu("MarrowSDK/Grips/Cylinder Grip (Proxy)")]
    public class CylinderGripProxy : GripProxy<CylinderGrip>
    {
        [Header("Required Settings")]
        public CapsuleCollider capsuleCollider;

        protected override string gripName => "cyl_grip";
        protected override Collider Collider => capsuleCollider;

        public override void SetupGrip(CylinderGrip createdGrip)
        {
            CapsuleCollider capCol = createdGrip.gameObject.AddComponent<CapsuleCollider>();
            capCol.center = capsuleCollider.center;
            capCol.height = capsuleCollider.height;
            capCol.radius = capsuleCollider.radius;
            capCol.direction = capsuleCollider.direction;
            capCol.isTrigger = true;

            if(createdGrip.targetTransform == null)
            {
                Transform target = new GameObject("target").transform;
                target.SetParent(createdGrip.transform);
                createdGrip.targetTransform = target;
            }

            createdGrip.targetTransform.SetLocalPositionAndRotation(capCol.center, Quaternion.identity);

            switch (capCol.direction)
            {
                case 0:
                createdGrip.targetTransform.localEulerAngles = new Vector3(270f, 0f, 90f);
                break;
                case 1:
                createdGrip.targetTransform.localEulerAngles = new Vector3(90f, 0f, 0f);
                break;
            }

            DefaultSetupTargetGrip(createdGrip, FindHandPose("CylinderGripLarge"));

            createdGrip.radius = capsuleCollider.radius;
            createdGrip.limit = capsuleCollider.height / 2f;

            createdGrip.dynamicFriction = 0.7f;
            createdGrip.staticFriction = 0.9f;

            createdGrip.rotationalFrictionMult = 1f;
            createdGrip.aspectRatio = 1f;
        }
    }
}