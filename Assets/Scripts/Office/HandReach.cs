using UnityEngine;

// Puts a person's palms where they belong: around a handle, against another hand, on a shoulder.
// A palm's rotation reads: forward along the fingers, up towards the thumb side. The right palm
// then faces left, and the left palm faces right.
// Reach is for OnAnimatorIK, Finish for LateUpdate.
public class HandReach
{
    class Side
    {
        public Transform hand;
        public AvatarIKGoal goal;
        public Vector3 palm;            // from the wrist, in the hand's own space
        public Quaternion turn;
        public Quaternion wanted;
        public float weight;
    }

    const float PalmDepth = 0.028f;     // from the bones to the middle of what the hand holds

    readonly Animator animator;
    readonly Side left;
    readonly Side right;

    public HandReach(Animator animator)
    {
        this.animator = animator;
        left = Measure(HumanBodyBones.LeftHand, AvatarIKGoal.LeftHand, 1f);
        right = Measure(HumanBodyBones.RightHand, AvatarIKGoal.RightHand, -1f);
    }

    Side Measure(HumanBodyBones bone, AvatarIKGoal goal, float inside)
    {
        var hand = animator.GetBoneTransform(bone);
        var index = hand;
        var little = hand;
        foreach (Transform child in hand)
        {
            index = child.name.EndsWith("Finger1") ? child : index;
            little = child.name.EndsWith("Finger4") ? child : little;
        }
        var middle = (index.position + little.position) * 0.5f;
        var turn = Quaternion.LookRotation(middle - hand.position, index.position - little.position);
        var back = Quaternion.Inverse(hand.rotation);
        return new Side
        {
            hand = hand,
            goal = goal,
            turn = back * turn,
            palm = back * (Vector3.Lerp(hand.position, middle, 0.8f) + turn * Vector3.right * (inside * PalmDepth) - hand.position)
        };
    }

    public void Reach(bool rightHand, Vector3 palm, Quaternion turn, float weight)
    {
        var side = rightHand ? right : left;
        side.wanted = turn * Quaternion.Inverse(side.turn);
        side.weight = weight;
        animator.SetIKPositionWeight(side.goal, weight);
        animator.SetIKPosition(side.goal, palm - side.wanted * side.palm);
    }

    public void Finish()
    {
        Finish(left);
        Finish(right);
    }

    static void Finish(Side side)
    {
        if (side.weight > 0f)
        {
            side.hand.rotation = Quaternion.Slerp(side.hand.rotation, side.wanted, side.weight);
            side.weight = 0f;
        }
    }

    // Where the palm really is, for whatever lies in it.
    public void Palm(bool rightHand, out Vector3 position, out Quaternion turn)
    {
        var side = rightHand ? right : left;
        position = side.hand.position + side.hand.rotation * side.palm;
        turn = side.hand.rotation * side.turn;
    }
}
