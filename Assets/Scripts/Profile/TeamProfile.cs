using UnityEngine;
using System.Collections.Generic;

public enum BuildUpPlay { Balanced, ShortPassing, DirectPassing, CounterAttack }
public enum DefensiveApproach { Balanced, HighPress, DeepBlock }

[System.Serializable]
public class JerseyColors
{
    public Color home;
    public Color away;
    public Color third;
    public Color goalkeeper;
}

[CreateAssetMenu(fileName = "New Team", menuName = "Dotball/Team Profile")]
public class TeamProfile : ScriptableObject
{
    [Header("--- KLUB INFORMATION ---")]
    public string teamName;
    public Sprite teamLogo;
    public string abbreviation;
    public string stadiumName;

    [Header("--- JERSEY ---")]
    public JerseyColors jerseyColors;

    [Header("--- TEAM TACTICS ---")]
    public BuildUpPlay buildUpPlay;
    public DefensiveApproach defensiveApproach;
    [Range(1, 100)] public int defensiveLineHeight;

    [Header("--- BOARD ---")]
    public int transferBudget;

    [Header("--- SQUAD ---")]
    public List<PlayerProfile> squadList = new List<PlayerProfile>();
}