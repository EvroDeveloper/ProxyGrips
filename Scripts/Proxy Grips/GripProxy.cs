using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SLZ.Marrow;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GripProxy.Grips
{
    [ExecuteInEditMode]
    public class GripProxy<T> : MonoBehaviour where T : Grip
    {
        [SerializeField]
        [HideInInspector]
        private Grip cachedGrip;
        public void OnValidate()
        {
#if UNITY_EDITOR
            if(enabled)
                EditorApplication.delayCall += CreateOrUpdateGrip;
#endif
        }
        public void OnEnable()
        {
            CreateOrUpdateGrip();
        }
        public void OnDisable()
        {
            DestroyGrip();
        }

        protected virtual string gripName => "grip";
        protected virtual Transform parent => transform;
        protected virtual Collider Collider => null;

        public void CreateOrUpdateGrip()
        {
            if(Collider == null)
            {
                DestroyGrip();
                return;
            }
            T grip = cachedGrip as T;
            if(grip == null)
            {
                GameObject gripGobj = new GameObject(gripName);
                //gripGobj.hideFlags = HideFlags.HideInHierarchy;
                gripGobj.layer = LayerMask.NameToLayer("Interactable");
                gripGobj.transform.SetParent(Collider.transform);
                gripGobj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                grip = gripGobj.AddComponent<T>();
                cachedGrip = grip;
            }
            SetupGrip(grip);
        }

        private void DestroyGrip()
        {
            if(cachedGrip != null)
            {
#if UNITY_EDITOR
                EditorApplication.delayCall += () => { DestroyImmediate(cachedGrip.gameObject); };
#else
                Destroy(cachedGrip.gameObject);
#endif
            }
        }

        public virtual void SetupGrip(T createdGrip)
        {
            
        }

        protected void DefaultSetupGrip(Grip grip, HandPose defaultPose)
        {
            grip.isThrowable = Collider.attachedRigidbody != null;
            grip.handleAmplifyCurve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(1, 0));
            grip.handPose = defaultPose;
            grip.primaryMovementAxis = Vector3.forward;
            grip.secondaryMovementAxis = Vector3.up;
            grip.gripOptions = InteractionOptions.MultipleHands;
            grip.priority = 1;
            grip.minBreakForce = float.PositiveInfinity;
            grip.maxBreakForce = float.PositiveInfinity;
            grip.defaultGripDistance = float.PositiveInfinity;
        }

        protected void DefaultSetupTargetGrip(TargetGrip targetGrip, HandPose defaultPose)
        {
            DefaultSetupGrip(targetGrip, defaultPose);
            targetGrip.rotationLimit = 180f;
            targetGrip.rotationPriorityBuffer = 20f;
            targetGrip.handPoseOnFlippedPrimaryAxis = defaultPose;
        }
        
        protected HandPose FindHandPose(string handPoseName)
        {
#if UNITY_EDITOR
            string[] searchResult = AssetDatabase.FindAssets("t:handpose " + handPoseName);
            foreach(string guid in searchResult)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                HandPose handPose = AssetDatabase.LoadAssetAtPath<HandPose>(path);
                if(handPose.name.ToLower() != handPoseName.ToLower()) continue;
                if(path.Contains("Data/HandPose")) return handPose;
            }
            // none were found in Data/HandPose type folder
#endif
            return null;
        }
    }
}
