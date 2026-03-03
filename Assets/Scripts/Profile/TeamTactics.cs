public enum BuildUpPlay 
{ 
    Balanced, 
    ShortPassing, 
    DirectPassing, 
    CounterAttack 
}

public enum DefensiveApproach 
{ 
    Balanced, 
    HighPress, 
    DeepBlock 
}

public enum FormationType
{
    // 4 Defender Formations
    F_4_4_2_Flat, F_4_4_2_Holding,
    F_4_3_3_Flat, F_4_3_3_Attack, F_4_3_3_Defend, F_4_3_3_False9,
    F_4_2_3_1_Wide, F_4_2_3_1_Narrow,
    F_4_1_4_1, F_4_4_1_1_Midfield, F_4_4_1_1_Attack,
    F_4_1_2_1_2_Wide, F_4_1_2_1_2_Narrow,
    F_4_3_2_1, F_4_2_2_2, F_4_5_1_Flat, F_4_5_1_Attack,

    // 3 Defender Formations
    F_3_5_2, F_3_4_3_Flat, F_3_4_3_Diamond, F_3_4_2_1,
    F_3_1_4_2, F_3_4_1_2,

    // 5 Defender Formations
    F_5_3_2, F_5_4_1_Flat, F_5_4_1_Diamond, F_5_2_3, F_5_2_1_2
}