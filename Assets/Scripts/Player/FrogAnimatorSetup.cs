#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

/// <summary>
/// Editor utility to create the Frog Animator Controller asset.
/// Run via: JumpChain > Create Frog Animator Controller
/// 
/// States created:
///   Idle → Walk → Jump → Fall → Land → Celebrate → Fail
/// </summary>
public static class FrogAnimatorSetup
{
    [MenuItem("JumpChain/Create Frog Animator Controller")]
    public static void CreateAnimator()
    {
        const string path = "Assets/Animations/FrogAnimatorController.controller";

        var controller = AnimatorController.CreateAnimatorControllerAtPath(path);

        // ── Parameters ──
        controller.AddParameter("Speed",       AnimatorControllerParameterType.Float);
        controller.AddParameter("IsJumping",   AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsGrounded",  AnimatorControllerParameterType.Bool);
        controller.AddParameter("Jump",        AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Land",        AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Celebrate",   AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Fail",        AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Idle",        AnimatorControllerParameterType.Trigger);

        // ── States ──
        var rootSM = controller.layers[0].stateMachine;

        var idle      = rootSM.AddState("Idle");
        var walk      = rootSM.AddState("Walk");
        var jump      = rootSM.AddState("Jump");
        var fall      = rootSM.AddState("Fall");
        var land      = rootSM.AddState("Land");
        var celebrate = rootSM.AddState("Celebrate");
        var fail      = rootSM.AddState("Fail");

        rootSM.defaultState = idle;

        // ── Transitions ──
        // Idle -> Walk (speed > 0.1)
        var t = idle.AddTransition(walk);
        t.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        t.hasExitTime = false;

        // Walk -> Idle (speed <= 0.1)
        t = walk.AddTransition(idle);
        t.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        t.hasExitTime = false;

        // Any -> Jump (trigger)
        var anyToJump = rootSM.AddAnyStateTransition(jump);
        anyToJump.AddCondition(AnimatorConditionMode.If, 0, "Jump");
        anyToJump.hasExitTime = false;
        anyToJump.canTransitionToSelf = false;

        // Jump -> Fall (not grounded after exit time)
        t = jump.AddTransition(fall);
        t.hasExitTime = true;
        t.exitTime    = 0.6f;
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "IsGrounded");

        // Fall -> Land (trigger)
        var anyToLand = rootSM.AddAnyStateTransition(land);
        anyToLand.AddCondition(AnimatorConditionMode.If, 0, "Land");
        anyToLand.hasExitTime = false;
        anyToLand.canTransitionToSelf = false;

        // Land -> Idle
        t = land.AddTransition(idle);
        t.hasExitTime = true;
        t.exitTime    = 1f;

        // Any -> Celebrate (trigger)
        var anyToCelebrate = rootSM.AddAnyStateTransition(celebrate);
        anyToCelebrate.AddCondition(AnimatorConditionMode.If, 0, "Celebrate");
        anyToCelebrate.hasExitTime = false;

        // Any -> Fail (trigger)
        var anyToFail = rootSM.AddAnyStateTransition(fail);
        anyToFail.AddCondition(AnimatorConditionMode.If, 0, "Fail");
        anyToFail.hasExitTime = false;

        AssetDatabase.SaveAssets();
        Debug.Log($"[FrogAnimator] Created at {path}");
        Selection.activeObject = controller;
    }
}
#endif
