using System;

namespace ZE.MechBattle
{
    [Flags]
    public enum FreeUnitsActionsFlag
    {
        Nothing = 0,
        AddUnitsToExistingSquad = 1 << 0,
        FormNewSquads = 1 << 1,    
        RESERVED = 1 << 2
    }
}
