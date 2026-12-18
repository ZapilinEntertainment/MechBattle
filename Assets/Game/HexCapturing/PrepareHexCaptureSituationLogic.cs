using System.Collections.Generic;
using Unity.Mathematics;

namespace ZE.MechBattle.HexCapturing
{
    public static class PrepareHexCaptureSituationLogic
    {
        public static HexCaptureSituation Execute(int2 hexCoord, int playersCount, IReadOnlyDictionary<HexDataKey, PlayerCapturePowers> powersData)
        {
            var situation = new HexCaptureSituation()
            {
                MaxPowerfulPlayer = PlayerKey.Invalid,
                SecondPowerfulPlayer = PlayerKey.Invalid,
                MaxPowerfulPlayerPowers = default,
                SecondPlayerPowers = default,
            };

            for (var i = 0; i < playersCount; i++)
            {
                var playerKey = new PlayerKey(i);
                if (!powersData.TryGetValue(new(hexCoord, playerKey), out var playerPowers))
                    continue;


                var isNewMostPowerfulPlayer = (playerPowers.ActiveCapturePower > situation.MaxPowerfulPlayerPowers.ActiveCapturePower)

                    // if all participants are passive, select with most resistive power
                    || (situation.MaxPowerfulPlayerPowers.ActiveCapturePower == 0f && playerPowers.ResistPower != 0);

                if (isNewMostPowerfulPlayer)
                {
                    situation.SecondPlayerPowers = situation.MaxPowerfulPlayerPowers;
                    situation.SecondPowerfulPlayer = situation.MaxPowerfulPlayer;

                    situation.MaxPowerfulPlayer = playerKey;
                    situation.MaxPowerfulPlayerPowers = playerPowers;
                }
                else
                {
                    if (playerPowers.ActiveCapturePower > situation.SecondPlayerPowers.ActiveCapturePower 
                        || (situation.SecondPlayerPowers.ActiveCapturePower == 0f && playerPowers.ResistPower !=0))
                    {
                        situation.SecondPowerfulPlayer = playerKey;
                        situation.SecondPlayerPowers = playerPowers;
                    }
                }
            }

            return situation;
        }
    }
}
