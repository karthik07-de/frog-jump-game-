#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

/// <summary>
/// Phase 2 Animator Controller builder.
/// Creates a full-featured Frog animator with all Phase 2 states:
///   Idle → Walk → Run → Jump → DoubleJump → Fall → Land
///   → Celebrate → Dance → Wave → Sleep → Hit → Fail
///
/// Run via: JumpChain > Create Phase 2 Frog Animator
/// </summary>
public static class FrogAnimatorSetupV2
{
    private const string PATH = "Assets/Animations/FrogAnimatorControllerV2.controller";

    [MenuItem("JumpChain/Create Phase 2 Frog Animator")]
    public static void Create()
    {
        var ctrl  = AnimatorController.CreateAnimatorControllerAtPath(PATH);
        var root  = ctrl.layers[0].stateMachine;

        // ── Parameters ──────────────────────────────────
        ctrl.AddParameter("Speed",          AnimatorControllerParameterType.Float);
        ctrl.AddParameter("VerticalVelocity",AnimatorControllerParameterType.Float);
        ctrl.AddParameter("IsGrounded",     AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("IsJumping",      AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("IsRunning",      AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("Jump",           AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("DoubleJump",     AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Land",           AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Celebrate",      AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Dance",          AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Wave",           AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Sleep",          AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Hit",            AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Fail",           AnimatorControllerParameterType.Trigger);

        // ── States ──────────────────────────────────────
        var idle        = AddState(root, "Idle",        new Vector3(100, 100));
        var walk        = AddState(root, "Walk",        new Vector3(300, 100));
        var run         = AddState(root, "Run",         new Vector3(500, 100));
        var jump        = AddState(root, "Jump",        new Vector3(300, -80));
        var doubleJump  = AddState(root, "DoubleJump",  new Vector3(500, -80));
        var fall        = AddState(root, "Fall",        new Vector3(300, -200));
        var land        = AddState(root, "Land",        new Vector3(100, -80));
        var celebrate   = AddState(root, "Celebrate",   new Vector3(700, 100));
        var dance       = AddState(root, "Dance",       new Vector3(700, 200));
        var wave        = AddState(root, "Wave",        new Vector3(700, 300));
        var sleep       = AddState(root, "Sleep",       new Vector3(700, 400));
        var hit         = AddState(root, "Hit",         new Vector3(100, -200));
        var fail        = AddState(root, "Fail",        new Vector3(300, -320));

        root.defaultState = idle;

        // ── Locomotion transitions ───────────────────────
        // Idle ↔ Walk
        AddTrans(idle, walk,  t => { t.AddCondition(AnimatorConditionMode.Greater,  0.1f, "Speed"); });
        AddTrans(walk, idle,  t => { t.AddCondition(AnimatorConditionMode.Less,     0.1f, "Speed"); });

        // Walk ↔ Run
        AddTrans(walk, run,   t => { t.AddCondition(AnimatorConditionMode.If,    0f, "IsRunning"); });
        AddTrans(run,  walk,  t => { t.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsRunning"); });

        // Any → Jump (trigger)
        AddAnyTrans(root, jump, t => {
            t.AddCondition(AnimatorConditionMode.If, 0, "Jump");
            t.canTransitionToSelf = false;
        });

        // Any → DoubleJump (trigger)
        AddAnyTrans(root, doubleJump, t => {
            t.AddCondition(AnimatorConditionMode.If, 0, "DoubleJump");
            t.canTransitionToSelf = false;
        });

        // Jump → Fall (exit time + not grounded)
        var jf = jump.AddTransition(fall);
        jf.hasExitTime = true; jf.exitTime = 0.5f;
        jf.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsGrounded");

        // DoubleJump → Fall
        var djf = doubleJump.AddTransition(fall);
        djf.hasExitTime = true; djf.exitTime = 0.5f;
        djf.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsGrounded");

        // Any → Land (trigger)
        AddAnyTrans(root, land, t => {
            t.AddCondition(AnimatorConditionMode.If, 0, "Land");
            t.canTransitionToSelf = false;
        });

        // Land → Idle (exit time)
        var li = land.AddTransition(idle);
        li.hasExitTime = true; li.exitTime = 1f; li.duration = 0.1f;

        // ── Special states (any → trigger) ──────────────
        AddAnyTrans(root, celebrate, t => {
            t.AddCondition(AnimatorConditionMode.If, 0, "Celebrate");
            t.canTransitionToSelf = false;
        });
        AddAnyTrans(root, dance, t => {
            t.AddCondition(AnimatorConditionMode.If, 0, "Dance");
            t.canTransitionToSelf = false;
        });
        AddAnyTrans(root, wave, t => {
            t.AddCondition(AnimatorConditionMode.If, 0, "Wave");
            t.canTransitionToSelf = false;
        });
        AddAnyTrans(root, sleep, t => {
            t.AddCondition(AnimatorConditionMode.If, 0, "Sleep");
            t.canTransitionToSelf = false;
        });
        AddAnyTrans(root, hit, t => {
            t.AddCondition(AnimatorConditionMode.If, 0, "Hit");
            t.canTransitionToSelf = false;
        });
        AddAnyTrans(root, fail, t => {
            t.AddCondition(AnimatorConditionMode.If, 0, "Fail");
            t.canTransitionToSelf = false;
        });

        // Recovery from Hit → Idle
        var hi = hit.AddTransition(idle);
        hi.hasExitTime = true; hi.exitTime = 1f;

        // Special states loop → Idle on trigger re-press (handled by transitions back)
        foreach (var s in new[] { dance, wave, sleep })
        {
            var back = s.AddTransition(idle);
            back.hasExitTime = true; back.exitTime = 1f;
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[FrogAnimatorV2] Created at {PATH}");
        Selection.activeObject = ctrl;
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
    private static AnimatorState AddState(AnimatorStateMachine sm, string name, Vector3 pos)
    {
        var s = sm.AddState(name, pos);
        s.writeDefaultValues = false;
        return s;
    }

    private static AnimatorStateTransition AddTrans(AnimatorState from, AnimatorState to,
        System.Action<AnimatorStateTransition> configure)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration    = 0.1f;
        configure?.Invoke(t);
        return t;
    }

    private static AnimatorStateTransition AddAnyTrans(AnimatorStateMachine sm,
        AnimatorState to, System.Action<AnimatorStateTransition> configure)
    {
        var t = sm.AddAnyStateTransition(to);
        t.hasExitTime = false;
        t.duration    = 0.08f;
        configure?.Invoke(t);
        return t;
    }
}
#endif
