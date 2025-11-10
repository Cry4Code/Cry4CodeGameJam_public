using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ResourceKey
{
    
}

public static class RobotArmTriggers
{
    public static int TryGrip = Animator.StringToHash("TryGrip");
    public static int SuccessGrip = Animator.StringToHash("SuccessGrip");
    public static int FailGrip = Animator.StringToHash("FailGrip");
    public static int Release = Animator.StringToHash("Release");
}

public static class Tags
{
    public static string Player = "Player";
    public static string Props = "Props";
}

public static class StageSettings
{
    public const float TRASH_SPAWN_TIME = 10.0f;
    public const float TRASH_SPAWN_OFFSET = 2.0f;
    public const int TRASH_LIMIT = 35;

    public const float GAME_PHASE1_END_TIME = 30f;
    public const float GAME_PHASE2_END_TIME = 50f;
    public const float GAME_PHASE3_END_TIME = 90f;

    public const float GAME_PHASE1_CARRY_INTERVAL = 10f;
    public const float GAME_PHASE2_CARRY_INTERVAL = 8f;
    public const float GAME_PHASE4_CARRY_INTERVAL = 6f;

    public const float BBOL_BBOL_BASE_SPEED = 1f;
    public const float BBOL_BBOL_BUFF_SPEED = 3f;
    public const float CARGO_BUFF_DURATION = 10f;
}