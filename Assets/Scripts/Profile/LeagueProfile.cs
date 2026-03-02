using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New League", menuName = "Dotball/League Profile")]
public class LeagueProfile : ScriptableObject
{
    [Header("--- LEAGUE INFORMATION ---")]
    public string leagueName;
    public Sprite leagueIcon;
    public Nationality country;
    public int tierLevel = 1;

    [Header("--- COMPETITION RULES ---")]
    public int promotionSpots = 0;
    public int relegationSpots = 3;
    public int maxSubsAllowed = 5;

    [Header("--- FINANCIAL & REPUTATION ---")]
    [Range(1, 100)] public int leagueReputation;
    public int championPrizeMoney;

    [Header("--- TEAM LIST ---")]
    public List<TeamProfile> teamList = new List<TeamProfile>();
}