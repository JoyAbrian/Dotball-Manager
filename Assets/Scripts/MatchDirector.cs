using System.Collections.Generic;
using UnityEngine;

public class MatchDirector : MonoBehaviour
{
    public static MatchDirector Instance { get; private set; }

    [Header("Match Status")]
    public GameObject ball;
    public TeamProfile homeTeam;
    public TeamProfile awayTeam;

    public enum Possession { Neutral, Home, Away }
    public Possession currentPossession = Possession.Home;

    public enum MatchPhase { PreMatch, KickOff, OpenPlay, GoalScored }
    public MatchPhase currentPhase = MatchPhase.KickOff;

    [Header("Pitch Dimensions")]
    public float pitchLength = 20f;
    public float pitchWidth = 2f;

    private Dictionary<FormationType, Vector2[]> formationCoordinates;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        InitializeFormations();
    }

    private void Update()
    {
        // UpdatePossessionState(); 

        if (Input.GetKeyDown(KeyCode.Space) && currentPhase == MatchPhase.KickOff)
        {
            Debug.Log("PRRIIIITTT! Kick-Off Dimulai!");
            currentPhase = MatchPhase.OpenPlay;
            currentPossession = Possession.Home;
        }
    }

    public Vector2 GetBaseCoordinate(bool isHomeTeam, int playerIndex)
    {
        FormationType teamFormation = isHomeTeam ? homeTeam.playingStyle : awayTeam.playingStyle;
        Vector2[] coords = formationCoordinates[teamFormation];
        Vector2 rawPos = coords[playerIndex];

        if (currentPhase == MatchPhase.KickOff)
        {
            bool isTakingKickOff = (isHomeTeam && currentPossession == Possession.Home) ||
                                   (!isHomeTeam && currentPossession == Possession.Away);

            if (isTakingKickOff)
            {
                if (rawPos.x >= 0.3f && Mathf.Abs(rawPos.y) <= 0.25f)
                {
                    if (rawPos.y >= 0f) rawPos = new Vector2(0f, 0f);
                    else rawPos = new Vector2(-0.05f, 0f);
                }
                else
                {
                    rawPos.x = Mathf.Min(rawPos.x, -0.05f);
                }
            }
            else
            {
                rawPos.x = Mathf.Min(rawPos.x, -0.15f);
            }
        }

        float targetX = isHomeTeam ? rawPos.x * (pitchLength / 2) : -rawPos.x * (pitchLength / 2);
        float targetY = rawPos.y * (pitchWidth / 2);

        if (currentPhase == MatchPhase.OpenPlay)
        {
            if (isHomeTeam && currentPossession == Possession.Home) targetX += 10f;
            else if (!isHomeTeam && currentPossession == Possession.Away) targetX -= 10f;

            if (isHomeTeam && currentPossession == Possession.Away) targetX -= 15f;
            else if (!isHomeTeam && currentPossession == Possession.Home) targetX += 15f;
        }

        return new Vector2(targetX, targetY);
    }

    private void InitializeFormations()
    {
        formationCoordinates = new Dictionary<FormationType, Vector2[]>();

        formationCoordinates.Add(FormationType.F_4_4_2_Flat, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.2f, -0.7f), // 5: RM
            new Vector2(-0.2f, -0.2f), // 6: RCM
            new Vector2(-0.2f, 0.2f),  // 7: LCM
            new Vector2(-0.2f, 0.7f),  // 8: LM
            new Vector2(0.35f, -0.2f), // 9: RS
            new Vector2(0.35f, 0.2f)   // 10: LS
        });

        formationCoordinates.Add(FormationType.F_4_4_2_Holding, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.2f, -0.7f), // 5: RM
            new Vector2(-0.4f, -0.2f), // 6: RCDM
            new Vector2(-0.4f, 0.2f),  // 7: LCDM
            new Vector2(-0.2f, 0.7f),  // 8: LM
            new Vector2(0.35f, -0.2f), // 9: RS
            new Vector2(0.35f, 0.2f)   // 10: LS
        });

        formationCoordinates.Add(FormationType.F_4_3_3_Flat, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.2f, -0.4f), // 5: RCM
            new Vector2(-0.25f, 0f),   // 6: CM
            new Vector2(-0.2f, 0.4f),  // 7: LCM
            new Vector2(0.3f, -0.6f),  // 8: RW
            new Vector2(0.4f, 0f),     // 9: ST
            new Vector2(0.3f, 0.6f)    // 10: LW
        });

        formationCoordinates.Add(FormationType.F_4_3_3_Attack, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.3f, -0.3f), // 5: RCM
            new Vector2(0.0f, 0f),     // 6: CAM
            new Vector2(-0.3f, 0.3f),  // 7: LCM
            new Vector2(0.3f, -0.6f),  // 8: RW
            new Vector2(0.4f, 0f),     // 9: ST
            new Vector2(0.3f, 0.6f)    // 10: LW
        });

        formationCoordinates.Add(FormationType.F_4_3_3_Defend, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.4f, -0.3f), // 5: RCDM
            new Vector2(-0.2f, 0f),    // 6: CM
            new Vector2(-0.4f, 0.3f),  // 7: LCDM
            new Vector2(0.3f, -0.6f),  // 8: RW
            new Vector2(0.4f, 0f),     // 9: ST
            new Vector2(0.3f, 0.6f)    // 10: LW
        });

        formationCoordinates.Add(FormationType.F_4_3_3_False9, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.4f, 0f),    // 5: CDM
            new Vector2(-0.2f, -0.3f), // 6: RCM
            new Vector2(-0.2f, 0.3f),  // 7: LCM
            new Vector2(0.3f, -0.6f),  // 8: RW
            new Vector2(0.15f, 0f),    // 9: CF (False 9 drops deep)
            new Vector2(0.3f, 0.6f)    // 10: LW
        });

        formationCoordinates.Add(FormationType.F_4_2_3_1_Wide, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.4f, -0.2f), // 5: RCDM
            new Vector2(-0.4f, 0.2f),  // 6: LCDM
            new Vector2(0.0f, -0.6f),  // 7: RM
            new Vector2(0.0f, 0f),     // 8: CAM
            new Vector2(0.0f, 0.6f),   // 9: LM
            new Vector2(0.4f, 0f)      // 10: ST
        });

        formationCoordinates.Add(FormationType.F_4_2_3_1_Narrow, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.4f, -0.2f), // 5: RCDM
            new Vector2(-0.4f, 0.2f),  // 6: LCDM
            new Vector2(0.0f, -0.3f),  // 7: RCAM
            new Vector2(0.05f, 0f),    // 8: CAM
            new Vector2(0.0f, 0.3f),   // 9: LCAM
            new Vector2(0.4f, 0f)      // 10: ST
        });

        formationCoordinates.Add(FormationType.F_4_1_4_1, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.4f, 0f),    // 5: CDM
            new Vector2(-0.1f, -0.6f), // 6: RM
            new Vector2(-0.15f, -0.2f),// 7: RCM
            new Vector2(-0.15f, 0.2f), // 8: LCM
            new Vector2(-0.1f, 0.6f),  // 9: LM
            new Vector2(0.4f, 0f)      // 10: ST
        });

        formationCoordinates.Add(FormationType.F_4_4_1_1_Midfield, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.2f, -0.6f), // 5: RM
            new Vector2(-0.25f, -0.2f),// 6: RCM
            new Vector2(-0.25f, 0.2f), // 7: LCM
            new Vector2(-0.2f, 0.6f),  // 8: LM
            new Vector2(0.15f, 0f),    // 9: CF
            new Vector2(0.4f, 0f)      // 10: ST
        });

        formationCoordinates.Add(FormationType.F_4_4_1_1_Attack, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.2f, -0.6f), // 5: RM
            new Vector2(-0.25f, -0.2f),// 6: RCM
            new Vector2(-0.25f, 0.2f), // 7: LCM
            new Vector2(-0.2f, 0.6f),  // 8: LM
            new Vector2(0.05f, 0f),    // 9: CAM (Deeper than CF)
            new Vector2(0.4f, 0f)      // 10: ST
        });

        formationCoordinates.Add(FormationType.F_4_1_2_1_2_Wide, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.4f, 0f),    // 5: CDM
            new Vector2(-0.1f, -0.6f), // 6: RM
            new Vector2(-0.1f, 0.6f),  // 7: LM
            new Vector2(0.1f, 0f),     // 8: CAM
            new Vector2(0.35f, -0.2f), // 9: RS
            new Vector2(0.35f, 0.2f)   // 10: LS
        });

        formationCoordinates.Add(FormationType.F_4_1_2_1_2_Narrow, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.4f, 0f),    // 5: CDM
            new Vector2(-0.2f, -0.3f), // 6: RCM
            new Vector2(-0.2f, 0.3f),  // 7: LCM
            new Vector2(0.1f, 0f),     // 8: CAM
            new Vector2(0.35f, -0.2f), // 9: RS
            new Vector2(0.35f, 0.2f)   // 10: LS
        });

        formationCoordinates.Add(FormationType.F_4_3_2_1, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.2f, -0.4f), // 5: RCM
            new Vector2(-0.25f, 0f),   // 6: CM
            new Vector2(-0.2f, 0.4f),  // 7: LCM
            new Vector2(0.15f, -0.25f),// 8: RCF (Christmas Tree setup)
            new Vector2(0.15f, 0.25f), // 9: LCF
            new Vector2(0.4f, 0f)      // 10: ST
        });

        formationCoordinates.Add(FormationType.F_4_2_2_2, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.4f, -0.25f),// 5: RCDM
            new Vector2(-0.4f, 0.25f), // 6: LCDM
            new Vector2(0.05f, -0.4f), // 7: RCAM
            new Vector2(0.05f, 0.4f),  // 8: LCAM
            new Vector2(0.35f, -0.2f), // 9: RS
            new Vector2(0.35f, 0.2f)   // 10: LS
        });

        formationCoordinates.Add(FormationType.F_4_5_1_Flat, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.1f, -0.6f), // 5: RM
            new Vector2(-0.15f, -0.3f),// 6: RCM
            new Vector2(-0.2f, 0f),    // 7: CM
            new Vector2(-0.15f, 0.3f), // 8: LCM
            new Vector2(-0.1f, 0.6f),  // 9: LM
            new Vector2(0.4f, 0f)      // 10: ST
        });

        formationCoordinates.Add(FormationType.F_4_5_1_Attack, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.6f), // 1: RB
            new Vector2(-0.6f, -0.2f), // 2: RCB
            new Vector2(-0.6f, 0.2f),  // 3: LCB
            new Vector2(-0.6f, 0.6f),  // 4: LB
            new Vector2(-0.3f, 0f),    // 5: CM
            new Vector2(-0.1f, -0.6f), // 6: RM
            new Vector2(0.05f, -0.25f),// 7: RCAM
            new Vector2(0.05f, 0.25f), // 8: LCAM
            new Vector2(-0.1f, 0.6f),  // 9: LM
            new Vector2(0.4f, 0f)      // 10: ST
        });

        // ==========================================
        // 2. 3 Defenders Formations
        // ==========================================

        formationCoordinates.Add(FormationType.F_3_5_2, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.35f),// 1: RCB
            new Vector2(-0.65f, 0f),   // 2: CB (Sweeper sit deeper)
            new Vector2(-0.6f, 0.35f), // 3: LCB
            new Vector2(-0.35f, -0.2f),// 4: RCDM
            new Vector2(-0.35f, 0.2f), // 5: LCDM
            new Vector2(-0.1f, -0.65f),// 6: RM
            new Vector2(0.05f, 0f),    // 7: CAM
            new Vector2(-0.1f, 0.65f), // 8: LM
            new Vector2(0.35f, -0.2f), // 9: RS
            new Vector2(0.35f, 0.2f)   // 10: LS
        });

        formationCoordinates.Add(FormationType.F_3_4_3_Flat, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.35f),// 1: RCB
            new Vector2(-0.65f, 0f),   // 2: CB
            new Vector2(-0.6f, 0.35f), // 3: LCB
            new Vector2(-0.1f, -0.65f),// 4: RM
            new Vector2(-0.2f, -0.2f), // 5: RCM
            new Vector2(-0.2f, 0.2f),  // 6: LCM
            new Vector2(-0.1f, 0.65f), // 7: LM
            new Vector2(0.3f, -0.6f),  // 8: RW
            new Vector2(0.4f, 0f),     // 9: ST
            new Vector2(0.3f, 0.6f)    // 10: LW
        });

        formationCoordinates.Add(FormationType.F_3_4_3_Diamond, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.35f),// 1: RCB
            new Vector2(-0.65f, 0f),   // 2: CB
            new Vector2(-0.6f, 0.35f), // 3: LCB
            new Vector2(-0.1f, -0.65f),// 4: RM
            new Vector2(-0.35f, 0f),   // 5: CDM
            new Vector2(0.05f, 0f),    // 6: CAM
            new Vector2(-0.1f, 0.65f), // 7: LM
            new Vector2(0.3f, -0.6f),  // 8: RW
            new Vector2(0.4f, 0f),     // 9: ST
            new Vector2(0.3f, 0.6f)    // 10: LW
        });

        formationCoordinates.Add(FormationType.F_3_4_2_1, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.35f),// 1: RCB
            new Vector2(-0.65f, 0f),   // 2: CB
            new Vector2(-0.6f, 0.35f), // 3: LCB
            new Vector2(-0.1f, -0.65f),// 4: RM
            new Vector2(-0.2f, -0.2f), // 5: RCM
            new Vector2(-0.2f, 0.2f),  // 6: LCM
            new Vector2(-0.1f, 0.65f), // 7: LM
            new Vector2(0.15f, -0.25f),// 8: RCF
            new Vector2(0.15f, 0.25f), // 9: LCF
            new Vector2(0.4f, 0f)      // 10: ST
        });

        formationCoordinates.Add(FormationType.F_3_1_4_2, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.35f),// 1: RCB
            new Vector2(-0.65f, 0f),   // 2: CB
            new Vector2(-0.6f, 0.35f), // 3: LCB
            new Vector2(-0.4f, 0f),    // 4: CDM
            new Vector2(-0.1f, -0.65f),// 5: RM
            new Vector2(-0.15f, -0.2f),// 6: RCM
            new Vector2(-0.15f, 0.2f), // 7: LCM
            new Vector2(-0.1f, 0.65f), // 8: LM
            new Vector2(0.35f, -0.2f), // 9: RS
            new Vector2(0.35f, 0.2f)   // 10: LS
        });

        formationCoordinates.Add(FormationType.F_3_4_1_2, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.6f, -0.35f),// 1: RCB
            new Vector2(-0.65f, 0f),   // 2: CB
            new Vector2(-0.6f, 0.35f), // 3: LCB
            new Vector2(-0.2f, -0.65f),// 4: RM
            new Vector2(-0.25f, -0.2f),// 5: RCM
            new Vector2(-0.25f, 0.2f), // 6: LCM
            new Vector2(-0.2f, 0.65f), // 7: LM
            new Vector2(0.05f, 0f),    // 8: CAM
            new Vector2(0.35f, -0.2f), // 9: RS
            new Vector2(0.35f, 0.2f)   // 10: LS
        });

        // ==========================================
        // 3. 5 Defenders Formations
        // ==========================================

        formationCoordinates.Add(FormationType.F_5_3_2, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.45f, -0.6f),// 1: RWB (Higher than CB)
            new Vector2(-0.6f, -0.3f), // 2: RCB
            new Vector2(-0.65f, 0f),   // 3: CB
            new Vector2(-0.6f, 0.3f),  // 4: LCB
            new Vector2(-0.45f, 0.6f), // 5: LWB
            new Vector2(-0.2f, -0.3f), // 6: RCM
            new Vector2(-0.25f, 0f),   // 7: CM
            new Vector2(-0.2f, 0.3f),  // 8: LCM
            new Vector2(0.35f, -0.2f), // 9: RS
            new Vector2(0.35f, 0.2f)   // 10: LS
        });

        formationCoordinates.Add(FormationType.F_5_4_1_Flat, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.45f, -0.6f),// 1: RWB
            new Vector2(-0.6f, -0.3f), // 2: RCB
            new Vector2(-0.65f, 0f),   // 3: CB
            new Vector2(-0.6f, 0.3f),  // 4: LCB
            new Vector2(-0.45f, 0.6f), // 5: LWB
            new Vector2(-0.1f, -0.6f), // 6: RM
            new Vector2(-0.2f, -0.2f), // 7: RCM
            new Vector2(-0.2f, 0.2f),  // 8: LCM
            new Vector2(-0.1f, 0.6f),  // 9: LM
            new Vector2(0.4f, 0f)      // 10: ST
        });

        formationCoordinates.Add(FormationType.F_5_4_1_Diamond, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.45f, -0.6f),// 1: RWB
            new Vector2(-0.6f, -0.3f), // 2: RCB
            new Vector2(-0.65f, 0f),   // 3: CB
            new Vector2(-0.6f, 0.3f),  // 4: LCB
            new Vector2(-0.45f, 0.6f), // 5: LWB
            new Vector2(-0.3f, 0f),    // 6: CDM
            new Vector2(-0.05f, -0.6f),// 7: RM
            new Vector2(-0.05f, 0.6f), // 8: LM
            new Vector2(0.1f, 0f),     // 9: CAM
            new Vector2(0.4f, 0f)      // 10: ST
        });

        formationCoordinates.Add(FormationType.F_5_2_3, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.45f, -0.6f),// 1: RWB
            new Vector2(-0.6f, -0.3f), // 2: RCB
            new Vector2(-0.65f, 0f),   // 3: CB
            new Vector2(-0.6f, 0.3f),  // 4: LCB
            new Vector2(-0.45f, 0.6f), // 5: LWB
            new Vector2(-0.2f, -0.25f),// 6: RCM
            new Vector2(-0.2f, 0.25f), // 7: LCM
            new Vector2(0.3f, -0.6f),  // 8: RW
            new Vector2(0.4f, 0f),     // 9: ST
            new Vector2(0.3f, 0.6f)    // 10: LW
        });

        formationCoordinates.Add(FormationType.F_5_2_1_2, new Vector2[11] {
            new Vector2(-0.9f, 0f),    // 0: GK
            new Vector2(-0.45f, -0.6f),// 1: RWB
            new Vector2(-0.6f, -0.3f), // 2: RCB
            new Vector2(-0.65f, 0f),   // 3: CB
            new Vector2(-0.6f, 0.3f),  // 4: LCB
            new Vector2(-0.45f, 0.6f), // 5: LWB
            new Vector2(-0.2f, -0.25f),// 6: RCM
            new Vector2(-0.2f, 0.25f), // 7: LCM
            new Vector2(0.05f, 0f),    // 8: CAM
            new Vector2(0.35f, -0.2f), // 9: RS
            new Vector2(0.35f, 0.2f)   // 10: LS
        });
    }
}