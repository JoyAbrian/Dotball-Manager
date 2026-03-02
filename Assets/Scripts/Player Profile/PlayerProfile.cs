using System.Collections.Generic;
using UnityEngine;

public enum WorkRate { Low, Medium, High }
public enum PreferredFoot { Right, Left, Both }

[CreateAssetMenu(fileName = "New FC Player", menuName = "Dotball/FC Player Profile")]
public class PlayerProfile : ScriptableObject
{
    [Header("--- BIODATA ---")]
    public string playerName;
    public PlayerNationality nationality;
    public int age;
    public float heightCm;
    public float weightKg;
    public PreferredFoot preferredFoot;
    public WorkRate attackingWorkRate;
    public WorkRate defendingWorkRate;
    [Range(1, 5)] public int weakFoot;
    [Range(1, 5)] public int skillMoves;

    [Header("--- POSISI BERMAIN ---")]
    public PlayerPosition mainPosition;
    public PlayerPosition altPosition1 = PlayerPosition.None;
    public PlayerPosition altPosition2 = PlayerPosition.None;

    [Header("--- FC IQ ROLES ---")]
    public List<PlayerRoleData> roles = new List<PlayerRoleData>();

    [Header("--- PACE ---")]
    [Range(1, 99)] public int acceleration;
    [Range(1, 99)] public int sprintSpeed;

    [Header("--- SHOOTING ---")]
    [Range(1, 99)] public int positioning;
    [Range(1, 99)] public int finishing;
    [Range(1, 99)] public int shotPower;
    [Range(1, 99)] public int longShots;
    [Range(1, 99)] public int volleys;
    [Range(1, 99)] public int penalties;

    [Header("--- PASSING ---")]
    [Range(1, 99)] public int vision;
    [Range(1, 99)] public int crossing;
    [Range(1, 99)] public int freeKickAccuracy;
    [Range(1, 99)] public int shortPassing;
    [Range(1, 99)] public int longPassing;
    [Range(1, 99)] public int curve;

    [Header("--- DRIBBLING ---")]
    [Range(1, 99)] public int agility;
    [Range(1, 99)] public int balance;
    [Range(1, 99)] public int reactions;
    [Range(1, 99)] public int ballControl;
    [Range(1, 99)] public int dribbling;
    [Range(1, 99)] public int composure;

    [Header("--- DEFENDING ---")]
    [Range(1, 99)] public int interceptions;
    [Range(1, 99)] public int headingAccuracy;
    [Range(1, 99)] public int defensiveAwareness;
    [Range(1, 99)] public int standingTackle;
    [Range(1, 99)] public int slidingTackle;

    [Header("--- PHYSICALITY ---")]
    [Range(1, 99)] public int jumping;
    [Range(1, 99)] public int stamina;
    [Range(1, 99)] public int strength;
    [Range(1, 99)] public int aggression;
    
    [Header("--- GOALKEEPING ---")]
    [Range(1, 99)] public int gkDiving;
    [Range(1, 99)] public int gkHandling;
    [Range(1, 99)] public int gkKicking;
    [Range(1, 99)] public int gkPositioning;
    [Range(1, 99)] public int gkReflexes;
}