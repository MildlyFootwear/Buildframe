using Buildframe.GameData;

namespace Buildframe.Methods.Calculation
{
    internal static class RivenStatConversion
    {

        public static StatsData convertDispositionedRiven(StatsData stats)
        {
            StatsData newStats = (StatsData)stats.Clone();

            int negativeAttributes = 0;

            bool promptModeSelect = false;

            if (stats.modDamage < 0)
            {
                negativeAttributes++;
                promptModeSelect = true;
            }
            if (stats.modDamageFaction < 0)
            {
                negativeAttributes++;
            }
            if (stats.modAttackSpeed < 0)
            {
                negativeAttributes++;
                promptModeSelect = true;
            }
            if (stats.modReloadTime < 0)
            {
                negativeAttributes++;
                promptModeSelect = true;
            }
            if (stats.modMagazine < 0)
            {
                negativeAttributes++;
                promptModeSelect = true;
            }
            if (stats.modSlash < 0)
            {
                negativeAttributes++;
            }
            if (stats.modImpact < 0)
            {
                negativeAttributes++;
            }
            if (stats.modPuncture < 0)
            {
                negativeAttributes++;
            }
            if (stats.modMultishot < 0)
            {
                negativeAttributes++;
                promptModeSelect = true;
            }
            if (stats.modCriticalChance < 0)
            {
                negativeAttributes++;
                promptModeSelect = true;
            }
            if (stats.modCriticalDamage < 0)
            {
                negativeAttributes++;
                promptModeSelect = true;
            }
            if (stats.modStatusChance < 0)
            {
                negativeAttributes++;
                promptModeSelect = true;
            }
            if (stats.modReserveAmmo < 0)
            {
                negativeAttributes++;
                promptModeSelect = true;
            }
            if (stats.name.Contains("-Z") || stats.name.Contains("-Grin") || stats.name.Contains("-Corp") || stats.name.Contains("-Inf") || stats.name.Contains("+Recoil"))
            {
                negativeAttributes++;
            }



            int positiveAttributes = 0;

            if (stats.modDamage > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modDamageFaction > 0)
            {
                positiveAttributes++;
            }
            if (stats.modAttackSpeed > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modReloadTime > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modMagazine > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modSlash > 0)
            {
                positiveAttributes++;
            }
            if (stats.modImpact > 0)
            {
                positiveAttributes++;
            }
            if (stats.modPuncture > 0)
            {
                positiveAttributes++;
            }
            if (stats.modHeat > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modCold > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modElectric > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modToxin > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modMultishot > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modCriticalChance > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modCriticalDamage > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modStatusChance > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.modReserveAmmo > 0)
            {
                positiveAttributes++;
                promptModeSelect = true;
            }
            if (stats.punchthrough > 0)
            {
                positiveAttributes++;
            }

            if (stats.name.Contains("+Z") || stats.name.Contains("/Z"))
            {
                positiveAttributes++;
            }
            if (stats.name.Contains("+Grin") || stats.name.Contains("/Grin"))
            {
                positiveAttributes++;
            }
            if (stats.name.Contains("+Corp") || stats.name.Contains("/Corp"))
            {
                positiveAttributes++;
            }
            if (stats.name.Contains("+Inf") || stats.name.Contains("/Inf"))
            {
                positiveAttributes++;
            }
            if (stats.name.Contains("-Recoil") || stats.name.Contains("/Recoil"))
            {
                positiveAttributes++;
            }

            if (stats.modStatusDamage > 0)
            {
                positiveAttributes++;
            }
            if (stats.modAmmoEfficiency > 0)
            {
                positiveAttributes++;
            }
            if (stats.modBlast > 0)
            {
                positiveAttributes++;
            }
            if (stats.modRadiation > 0)
            {
                positiveAttributes++;
            }
            if (stats.modViral > 0)
            {
                positiveAttributes++;
            }
            if (stats.modCorrosive > 0)
            {
                positiveAttributes++;
            }

            if (positiveAttributes == 1)
            {
                WriteLineIfDebug(stats.name + " is only +1, using failsafe of assuming 2.");
                positiveAttributes++;
            }

            if (positiveAttributes == 1)
            {
                WriteLineIfDebug(stats.name + " is only +1, using failsafe of assuming 2.");
                positiveAttributes++;
            }


            int changedStats = 0;

            int mode = 0; // 1 = rifle, 2 = shotgun, 3 = secondary, 4 = archgun, 5 = melee



            if (positiveAttributes == 2 && negativeAttributes == 0)
            {

                WriteLineIfDebug(stats.name + " is +2");
                if (mode == 1)
                {
                    // rifle

                    if (stats.modDamage > 0 && (stats.modDamage < 176.4 || stats.modDamage > 215.6))
                    {
                        newStats.modDamage = 200;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 64.2 || stats.modAttackSpeed > 78.4))
                    {
                        newStats.modAttackSpeed = 71.3;
                        changedStats++;
                    }


                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 53.5 || stats.modReloadTime > 65.3))
                    {
                        newStats.modReloadTime = 59.4;
                        changedStats++;
                    }


                    if (stats.modMultishot > 0 && (stats.modMultishot < 96.2 || stats.modMultishot > 117.6))
                    {
                        newStats.modMultishot = 107;
                        changedStats++;
                    }
                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 160.4 || stats.modCriticalChance > 196))
                    {
                        newStats.modCriticalChance = 178.2;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 128.3 || stats.modCriticalDamage > 156.8))
                    {
                        newStats.modCriticalDamage = 142.55;
                        changedStats++;
                    }
                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 96.2 || stats.modStatusChance > 117.6))
                    {
                        newStats.modStatusChance = 107;
                        changedStats++;
                    }

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 53.5 || stats.modReserveAmmo > 65.3))
                    {
                        newStats.modReserveAmmo = 59.4;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 53.5 || stats.modMagazine > 65.3))
                    {
                        newStats.modMagazine = 59.4;
                        changedStats++;
                    }
                }
                else if (mode == 2)
                {
                    // shotgun

                    if (stats.modDamage > 0 && (stats.modDamage < 176.1 || stats.modDamage > 215.2))
                    {
                        newStats.modDamage = 200;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 96.2 || stats.modAttackSpeed > 117.6))
                    {
                        newStats.modAttackSpeed = 107;
                        changedStats++;
                    }


                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 53.5 || stats.modReloadTime > 65.3))
                    {
                        newStats.modReloadTime = 59.4;
                        changedStats++;
                    }


                    if (stats.modMultishot > 0 && (stats.modMultishot < 128 || stats.modMultishot > 156.4))
                    {
                        newStats.modMultishot = 142.2;
                        changedStats++;
                    }
                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 96.2 || stats.modCriticalChance > 117.6))
                    {
                        newStats.modCriticalChance = 107;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 96.2 || stats.modCriticalDamage > 117.6))
                    {
                        newStats.modCriticalDamage = 107;
                        changedStats++;
                    }
                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 96.2 || stats.modStatusChance > 117.6))
                    {
                        newStats.modStatusChance = 107;
                        changedStats++;
                    }

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 96.2 || stats.modReserveAmmo > 117.6))
                    {
                        newStats.modReserveAmmo = 107;
                        changedStats++;
                    }
                    if (stats.modMagazine > 0 && (stats.modMagazine < 53.5 || stats.modMagazine > 65.3))
                    {
                        newStats.modMagazine = 59.4;
                        changedStats++;
                    }
                }
                else if (mode == 3)
                {
                    // secondary

                    if (stats.modDamage > 0 && (stats.modDamage < 234.8 || stats.modDamage > 287))
                    {
                        newStats.modDamage = 260.9;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 79.9 || stats.modAttackSpeed > 97.6))
                    {
                        newStats.modAttackSpeed = 88.75;
                        changedStats++;
                    }


                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 53.5 || stats.modReloadTime > 65.3))
                    {
                        newStats.modReloadTime = 59.4;
                        changedStats++;
                    }


                    if (stats.modMultishot > 0 && (stats.modMultishot < 128 || stats.modMultishot > 156.4))
                    {
                        newStats.modMultishot = 142.2;
                        changedStats++;
                    }
                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 160.4 || stats.modCriticalChance > 196))
                    {
                        newStats.modCriticalChance = 178.2;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 96.2 || stats.modCriticalDamage > 117.6))
                    {
                        newStats.modCriticalDamage = 107;
                        changedStats++;
                    }
                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 96.2 || stats.modStatusChance > 117.6))
                    {
                        newStats.modStatusChance = 107;
                        changedStats++;
                    }

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 96.2 || stats.modReserveAmmo > 117.6))
                    {
                        newStats.modReserveAmmo = 107;
                        changedStats++;
                    }
                    if (stats.modMagazine > 0 && (stats.modMagazine < 53.5 || stats.modMagazine > 65.3))
                    {
                        newStats.modMagazine = 59.4;
                        changedStats++;
                    }
                }
                else if (mode == 4)
                {
                    // archgun

                    if (stats.modDamage > 0 && (stats.modDamage < 106.8 || stats.modDamage > 130.5))
                    {
                        newStats.modDamage = 118.65;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 64.2 || stats.modAttackSpeed > 78.4))
                    {
                        newStats.modAttackSpeed = 71.3;
                        changedStats++;
                    }


                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 106.8 || stats.modReloadTime > 130.5))
                    {
                        newStats.modReloadTime = 118.65;
                        changedStats++;
                    }


                    if (stats.modMultishot > 0 && (stats.modMultishot < 64.5 || stats.modMultishot > 78.8))
                    {
                        newStats.modMultishot = 71.65;
                        changedStats++;
                    }
                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 106.8 || stats.modCriticalChance > 130.5))
                    {
                        newStats.modCriticalChance = 118.65;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 85.6 || stats.modCriticalDamage > 104.7))
                    {
                        newStats.modCriticalDamage = 95.15;
                        changedStats++;
                    }
                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 64.5 || stats.modStatusChance > 78.8))
                    {
                        newStats.modStatusChance = 71.65;
                        changedStats++;
                    }

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 106.8 || stats.modReserveAmmo > 130.5))
                    {
                        newStats.modReserveAmmo = 118.65;
                        changedStats++;
                    }
                    if (stats.modMagazine > 0 && (stats.modMagazine < 64.5 || stats.modMagazine > 78.8))
                    {
                        newStats.modMagazine = 71.65;
                        changedStats++;
                    }
                }


                if (stats.modStatusDamage > 0 && (stats.modStatusDamage < 96.2 || stats.modStatusDamage > 117.6))
                {
                    stats.modStatusDamage = 107;
                    changedStats++;
                }
                if (stats.modAmmoEfficiency > 0 && (stats.modAmmoEfficiency < 48.1 || stats.modAmmoEfficiency > 58.8))
                {
                    stats.modAmmoEfficiency = 53.45;
                    changedStats++;
                }
                if (stats.modBlast > 0 && (stats.modBlast < 96.2 || stats.modBlast > 117.6))
                {
                    stats.modBlast = 107;
                    changedStats++;
                }
                if (stats.modRadiation > 0 && (stats.modRadiation < 96.2 || stats.modRadiation > 117.6))
                {
                    stats.modRadiation = 107;
                    changedStats++;
                }
                if (stats.modViral > 0 && (stats.modViral < 96.2 || stats.modViral > 117.6))
                {
                    stats.modViral = 107;
                    changedStats++;
                }
                if (stats.modCorrosive > 0 && (stats.modCorrosive < 96.2 || stats.modCorrosive > 117.6))
                {
                    stats.modCorrosive = 107;
                    changedStats++;
                }

            }
            else if (positiveAttributes == 3 && negativeAttributes == 0)
            {

                WriteLineIfDebug(stats.name + " is +3");
                if (mode == 1)
                {
                    // rifle

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 40.5 || stats.modReserveAmmo > 49.5))
                    {
                        newStats.modReserveAmmo = 45;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 121.5 || stats.modCriticalChance > 148.5))
                    {
                        newStats.modCriticalChance = 135;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 97.2 || stats.modCriticalDamage > 118.8))
                    {
                        newStats.modCriticalDamage = 108;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 133.6 || stats.modDamage > 163.3))
                    {
                        newStats.modDamage = 148.45;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 48.6 || stats.modAttackSpeed > 59.4))
                    {
                        newStats.modAttackSpeed = 53.45;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 40.5 || stats.modMagazine > 49.5))
                    {
                        newStats.modMagazine = 45;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 72.9 || stats.modMultishot > 89.1))
                    {
                        newStats.modMultishot = 81;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 40.5 || stats.modReloadTime > 49.5))
                    {
                        newStats.modReloadTime = 45;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 72.9 || stats.modStatusChance > 89.1))
                    {
                        newStats.modStatusChance = 81;
                        changedStats++;
                    }

                }
                else if (mode == 2)
                {
                    // shotgun

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 72.9 || stats.modReserveAmmo > 89.1))
                    {
                        newStats.modReserveAmmo = 81;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 72.9 || stats.modCriticalChance > 89.1))
                    {
                        newStats.modCriticalChance = 81;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 72.9 || stats.modCriticalDamage > 89.1))
                    {
                        newStats.modCriticalDamage = 81;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 133.6 || stats.modDamage > 163.3))
                    {
                        newStats.modDamage = 148.45;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 72.9 || stats.modAttackSpeed > 89.1))
                    {
                        newStats.modAttackSpeed = 81;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 40.5 || stats.modMagazine > 49.5))
                    {
                        newStats.modMagazine = 45;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 97.0 || stats.modMultishot > 118.5))
                    {
                        newStats.modMultishot = 107.75;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 40.5 || stats.modReloadTime > 49.5))
                    {
                        newStats.modReloadTime = 45;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 72.9 || stats.modStatusChance > 89.1))
                    {
                        newStats.modStatusChance = 81;
                        changedStats++;
                    }

                }
                else if (mode == 3)
                {
                    // secondary

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 72.9 || stats.modReserveAmmo > 89.1))
                    {
                        newStats.modReserveAmmo = 81;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 121.5 || stats.modCriticalChance > 148.5))
                    {
                        newStats.modCriticalChance = 135;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 72.9 || stats.modCriticalDamage > 89.1))
                    {
                        newStats.modCriticalDamage = 81;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 177.9 || stats.modDamage > 217.4))
                    {
                        newStats.modDamage = 197.65;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 60.5 || stats.modAttackSpeed > 74))
                    {
                        newStats.modAttackSpeed = 67.25;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 40.5 || stats.modMagazine > 49.5))
                    {
                        newStats.modMagazine = 45;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 97 || stats.modMultishot > 118.5))
                    {
                        newStats.modMultishot = 107.75;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 40.5 || stats.modReloadTime > 49.5))
                    {
                        newStats.modReloadTime = 45;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 72.9 || stats.modStatusChance > 89.1))
                    {
                        newStats.modStatusChance = 81;
                        changedStats++;
                    }

                }
                else if (mode == 4)
                {
                    // archgun

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 80.9 || stats.modReserveAmmo > 98.9))
                    {
                        newStats.modReserveAmmo = 89.9 ;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 80.9 || stats.modCriticalChance > 98.9))
                    {
                        newStats.modCriticalChance = 135;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 64.9 || stats.modCriticalDamage > 79.3))
                    {
                        newStats.modCriticalDamage = 72.1;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 80.9 || stats.modDamage > 98.9))
                    {
                        newStats.modDamage = 89.9;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 48.6 || stats.modAttackSpeed > 59.4))
                    {
                        newStats.modAttackSpeed = 53.45;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 48.6 || stats.modMagazine > 59.4))
                    {
                        newStats.modMagazine = 45;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 48.6 || stats.modMultishot > 59.4))
                    {
                        newStats.modMultishot = 45;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 80.9 || stats.modReloadTime > 98.9))
                    {
                        newStats.modReloadTime = 89.9;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 48.8 || stats.modStatusChance > 59.2))
                    {
                        newStats.modStatusChance = 54;
                        changedStats++;
                    }

                }


                if (stats.modAmmoEfficiency > 0 && (stats.modAmmoEfficiency < 36.4 || stats.modAmmoEfficiency > 44.5))
                {
                    stats.modAmmoEfficiency = 40.45;
                    changedStats++;
                }

                if (stats.modBlast > 0 && (stats.modBlast < 72.9 || stats.modBlast > 89.1))
                {
                    stats.modBlast = 80.9;
                    changedStats++;
                }
                if (stats.modRadiation > 0 && (stats.modRadiation < 72.9 || stats.modRadiation > 89.1))
                {
                    stats.modRadiation = 80.9;
                    changedStats++;
                }
                if (stats.modViral > 0 && (stats.modViral < 72.9 || stats.modViral > 89.1))
                {
                    stats.modViral = 80.9;
                    changedStats++;
                }
                if (stats.modCorrosive > 0 && (stats.modCorrosive < 72.9 || stats.modCorrosive > 89.1))
                {
                    stats.modCorrosive = 80.9;
                    changedStats++;
                }

                if (stats.modStatusDamage > 0 && (stats.modStatusDamage < 72.9 || stats.modStatusDamage > 89.1))
                {
                    stats.modStatusDamage = 80.9;
                    changedStats++;
                }


            }
            else if (positiveAttributes == 2 && negativeAttributes == 1)
            {

                WriteLineIfDebug(stats.name + " is +2 -1");

            }
            else if (positiveAttributes == 3 && negativeAttributes == 1)
            {

                WriteLineIfDebug(stats.name + " is +3 -1");

            }
            else
            {
                MessageBox.Show("Riven disposition conversion failed for " + stats.name + " - " + stats.id + ".\n\nPositive attributes: " + positiveAttributes + "\nNegative attributes: " + negativeAttributes, "Riven Disposition Conversion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                WriteLineIfDebug("Riven disposition conversion failed for " + stats.name + " - " + stats.id + ".\n\nPositive attributes: " + positiveAttributes + "\nNegative attributes: " + negativeAttributes);
            }

            return newStats;
        }
    }
}