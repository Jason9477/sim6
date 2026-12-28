using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Lets a person fall over with real physics, and eases them back into their animation.
// The joints only exist while they lie on the floor.
[DefaultExecutionOrder(40)]
public class Tumble : MonoBehaviour
{
    class Part
    {
        public Transform bone;
        public Rigidbody body;
        public Collider shape;
        public Joint joint;
    }

    readonly List<Part> parts = new List<Part>();
    Animator animator;
    Transform[] bones;
    Quaternion[] pose;
    Transform hips;
    Vector3 hipsAt;
    float blend;

    public bool Down => parts.Count > 0;
    public Vector3 Position => hips.position;
    public bool Still => parts.Count > 0 && parts[0].body.linearVelocity.sqrMagnitude < 0.02f;

    void Awake()
    {
        animator = GetComponent<Animator>();
        hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        bones = hips.GetComponentsInChildren<Transform>();
        pose = new Quaternion[bones.Length];
    }

    // push: metres per second. point: where it hit.
    public void Fall(Vector3 point, Vector3 push)
    {
        if (Down)
        {
            return;
        }
        Remember();
        animator.enabled = false;
        // The joints know how far a knee may bend from the straight pose, so make them in that one.
        var straight = animator.avatar.humanDescription.skeleton.GroupBy(b => b.name).ToDictionary(g => g.Key, g => g.First().rotation);
        foreach (var bone in bones)
        {
            if (bone != hips && straight.TryGetValue(bone.name, out var turn))
            {
                bone.localRotation = turn;
            }
        }
        Build();
        for (var i = 0; i < bones.Length; i++)
        {
            bones[i].localRotation = pose[i];
        }
        Physics.SyncTransforms();
        var struck = parts.OrderBy(p => (p.body.worldCenterOfMass - point).sqrMagnitude).First();
        foreach (var part in parts)
        {
            part.body.linearVelocity = push * (part == struck ? 1.5f : 0.75f);
            part.body.angularVelocity = Vector3.Cross(Vector3.up, push) * 0.5f;
        }
    }

    // The animation takes over again, from the pose they lie in.
    public void End()
    {
        Remember();
        foreach (var part in parts)
        {
            Destroy(part.joint);
            Destroy(part.shape);
            Destroy(part.body);
        }
        parts.Clear();
        animator.enabled = true;
        blend = 1f;
    }

    void Remember()
    {
        for (var i = 0; i < bones.Length; i++)
        {
            pose[i] = bones[i].localRotation;
        }
        hipsAt = hips.position;
    }

    void LateUpdate()
    {
        if (Down || blend <= 0f)
        {
            return;
        }
        blend = Mathf.MoveTowards(blend, 0f, Time.deltaTime / 1.3f);
        var old = Mathf.SmoothStep(0f, 1f, blend);
        hips.position = Vector3.Lerp(hips.position, hipsAt, old);
        for (var i = 0; i < bones.Length; i++)
        {
            bones[i].localRotation = Quaternion.Slerp(bones[i].localRotation, pose[i], old);
        }
    }

    void Build()
    {
        var right = transform.right;
        var up = transform.up;
        var ahead = transform.forward;
        var middle = Add(HumanBodyBones.Hips, HumanBodyBones.Spine, 0.13f, 12f, null, right, ahead, 0f, 0f, 0f);
        var chest = Add(HumanBodyBones.Spine, HumanBodyBones.Neck, 0.14f, 16f, middle, right, ahead, -25f, 25f, 15f);
        Add(HumanBodyBones.Head, HumanBodyBones.LastBone, 0.1f, 5f, chest, right, ahead, -35f, 30f, 25f);
        foreach (var left in new[] { true, false })
        {
            var side = left ? -1f : 1f;
            var thigh = Add(left ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg, left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg, 0.075f, 7f, middle, right, ahead, -25f, 95f, 25f);
            Add(left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg, left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot, 0.055f, 4f, thigh, right, ahead, -120f, 0f, 3f);
            var arm = Add(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm, left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm, 0.05f, 2.5f, chest, up * side, ahead, -80f, 30f, 60f);
            Add(left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm, left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand, 0.042f, 1.8f, arm, up * side, ahead, -120f, 0f, 5f);
        }
    }

    Rigidbody Add(HumanBodyBones from, HumanBodyBones to, float radius, float mass, Rigidbody parent, Vector3 axis, Vector3 swing, float low, float high, float sway)
    {
        var bone = animator.GetBoneTransform(from);
        var end = to == HumanBodyBones.LastBone ? bone.position + transform.up * 0.2f : animator.GetBoneTransform(to).position;
        var along = bone.InverseTransformVector(end - bone.position);
        var direction = Mathf.Abs(along.x) > Mathf.Abs(along.y) ? Mathf.Abs(along.x) > Mathf.Abs(along.z) ? 0 : 2 : Mathf.Abs(along.y) > Mathf.Abs(along.z) ? 1 : 2;
        var scale = bone.lossyScale.x;
        var shape = bone.gameObject.AddComponent<CapsuleCollider>();
        shape.direction = direction;
        shape.center = along * 0.5f;
        shape.radius = radius / scale;
        shape.height = along.magnitude + radius * (parent == null ? 2f : 1f) / scale;
        var body = bone.gameObject.AddComponent<Rigidbody>();
        body.mass = mass;
        body.linearDamping = 0.15f;
        body.angularDamping = 1.2f;
        body.maxDepenetrationVelocity = 1.2f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        CharacterJoint joint = null;
        if (parent != null)
        {
            joint = bone.gameObject.AddComponent<CharacterJoint>();
            joint.connectedBody = parent;
            joint.axis = bone.InverseTransformDirection(axis);
            joint.swingAxis = bone.InverseTransformDirection(swing);
            joint.lowTwistLimit = new SoftJointLimit { limit = low };
            joint.highTwistLimit = new SoftJointLimit { limit = high };
            joint.swing1Limit = new SoftJointLimit { limit = sway };
            joint.swing2Limit = new SoftJointLimit { limit = sway * 0.6f };
            joint.enableProjection = true;
            joint.enablePreprocessing = false;
        }
        parts.Add(new Part { bone = bone, body = body, shape = shape, joint = joint });
        return body;
    }
}
