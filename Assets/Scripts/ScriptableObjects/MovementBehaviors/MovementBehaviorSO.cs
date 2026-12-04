using UnityEngine;

[CreateAssetMenu(fileName = "MovementBehaviorSO", menuName = "Scriptable Objects/MovementBehaviorSO")]
public class MovementBehaviorSO : ScriptableObject
{
    [Header("Basic Movement")]
    [SerializeField] public Vector3 constForce;
    [SerializeField] public float maxMoveSpd;
    [SerializeField] public Vector3[] dashForceList;
    [SerializeField] public float[] dashTimingList;

    [Header("Turning")]
    [SerializeField] public bool looksVertical;
    [SerializeField] public Vector3 constTurnDirectional; // constant directional turn for spinning.
    [SerializeField] public float constTurnToTargetSpeed; // constant speed turning towards a target for steady tracking.
    [SerializeField] public float constTurnToTargetAccel; // accelerated turning towards the target, for a sweeping motion that can overshoot.

    [SerializeField] public Vector3 turnToTargetOffset; // offset from the target, 
    [SerializeField] public float turnToTargetShotGravity; // used for things like a cannon that lobs a shot in an arc to hit the target spot.

    [Header("Decisions and Movement Altering")]
    [SerializeField] public float optimalRange;
}
