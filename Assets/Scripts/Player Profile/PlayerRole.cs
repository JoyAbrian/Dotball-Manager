public enum PlayerPosition
{ 
    GK, CB, RB, LB, RWB, LWB, CDM, CM, CAM, RM, LM, RW, LW, CF, ST, None
}

public enum PlayerRole
{
    Goalkeeper, SweeperKeeper,
    DefendCB, BallPlayingCB, Fullback, Wingback, Falseback,
    Holding, BoxToBox, Playmaker, HalfWinger,
    Winger, InsideForward, Poacher, FalseNine, TargetForward
}

public enum RoleFamiliarity { Base, Plus, PlusPlus }

[System.Serializable]
public class PlayerRoleData
{
    public PlayerRole role;
    public RoleFamiliarity familiarity;
}