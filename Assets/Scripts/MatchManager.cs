using UnityEngine;

public class MatchManager : MonoBehaviour
{
    [Header("Match Setup")]
    public TeamProfile homeTeam;
    public TeamProfile awayTeam;

    [Header("Spawning")]
    public GameObject playerPrefab;

    [Header("Hierarchy Organization")]
    public Transform homeParent;
    public Transform awayParent;

    private void Start()
    {
        if (MatchDirector.Instance == null)
        {
            Debug.LogError("MatchDirector tidak ditemukan di scene!");
            return;
        }

        SpawnTeam(homeTeam, true);
        SpawnTeam(awayTeam, false);
    }

    private void SpawnTeam(TeamProfile team, bool isHome)
    {
        if (team.squadList == null || team.squadList.Count < 11)
        {
            Debug.LogWarning($"Tim {team.teamName} kekurangan pemain! Minimal 11 pemain.");
            return;
        }

        for (int i = 0; i < 11; i++)
        {
            Vector2 spawnPos = MatchDirector.Instance.GetBaseCoordinate(isHome, i);

            GameObject playerObj = Instantiate(playerPrefab, spawnPos, Quaternion.identity);

            playerObj.name = (isHome ? "[H] " : "[A] ") + team.squadList[i].playerName;

            if (isHome && homeParent != null) playerObj.transform.SetParent(homeParent);
            else if (!isHome && awayParent != null) playerObj.transform.SetParent(awayParent);

            SpriteRenderer sr = playerObj.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                if (i == 0)
                {
                    Color gkColor = team.jerseyColors.goalkeeper;
                    gkColor.a = 1f;
                    sr.color = gkColor;
                }
                else
                {
                    Color playerColor = isHome ? team.jerseyColors.home : team.jerseyColors.away;
                    playerColor.a = 1f;
                    sr.color = playerColor;
                }
            }
        }
    }
}