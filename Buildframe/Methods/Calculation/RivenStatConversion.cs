using Buildframe.GameData;

namespace Buildframe.Methods.Calculation
{
    internal static class RivenStatConversion
    {

        public static StatsData convertDispositionedRiven(StatsData stats)
        {
            StatsData newStats = stats.Clone();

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

            if (positiveAttributes < 2)
            {
                WriteLineIfDebug(stats.name + " is using failsafe of assuming 2.");
                positiveAttributes = 2;
            }


            int changedStats = 0;

            int mode = 0; // 1 = rifle, 2 = shotgun, 3 = secondary, 4 = archgun, 5 = melee

            if (stats.tags.Contains("WeaponName_"))
            {
                foreach (string s in stats.tags.Split(' '))
                {
                    if (s.IndexOf("WeaponName_") == 0)
                    {
                        string name = s.Replace("WeaponName_", "").Replace("_", " ");
                        foreach (WeaponData w in CommonVars.weaponStats.Values)
                        {
                            if (w.name.IndexOf(name) == 0)
                            {
                                if (w.tags.Contains("Pistol") || w.tags.Contains("Secondary"))
                                {
                                    mode = 3;
                                }
                                else if (w.tags.Contains("Shotgun"))
                                {
                                    mode = 2;
                                }
                                else if (w.tags.Contains("Rifle") || w.tags.Contains("Sniper") || w.tags.Contains("Primary"))
                                {
                                    mode = 1;
                                }
                                else if (w.tags.Contains("Archgun"))
                                {
                                    mode = 4;
                                }
                                else if (w.tags.Contains("Melee"))
                                {
                                    mode = 5;
                                }
                            }
                            if (mode != 0)
                            {
                                break;
                            }
                        }
                    }
                }
            }
            else if (!stats.tags.Contains(" "))
            {
                foreach (WeaponData w in CommonVars.weaponStats.Values)
                {
                    if (w.tags.Contains(stats.tags))
                    {
                        if (w.tags.Contains("Pistol") || w.tags.Contains("Secondary"))
                        {
                            mode = 3;
                        }
                        else if (w.tags.Contains("Shotgun"))
                        {
                            mode = 2;
                        }
                        else if (w.tags.Contains("Rifle") || w.tags.Contains("Sniper") || w.tags.Contains("Primary"))
                        {
                            mode = 1;
                        }
                        else if (w.tags.Contains("Archgun"))
                        {
                            mode = 4;
                        }
                        else if (w.tags.Contains("Melee"))
                        {
                            mode = 5;
                        }
                    }
                }
            }
            if (mode == 0)
            {
                MessageBox.Show("Failed to determine weapon type for " + stats.name + ".", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                WriteLineIfDebug("Failed to determine weapon type for " + stats.name);
                return stats;
            }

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

                if (stats.punchthrough > 0 && (stats.punchthrough < 2.9 || stats.punchthrough > 3.5))
                {
                    newStats.punchthrough = 3.3;
                    changedStats++;
                }

                // elements & IPS

                if (mode != 4)
                {

                    if (stats.modCold > 0 && (stats.modCold < 96.2 || stats.modCold > 117.6))
                    {
                        newStats.modCold = 106.9;
                        changedStats++;
                    }
                    if (stats.modElectric > 0 && (stats.modElectric < 96.2 || stats.modElectric > 117.6))
                    {
                        newStats.modElectric = 106.9;
                        changedStats++;
                    }
                    if (stats.modHeat > 0 && (stats.modHeat < 96.2 || stats.modHeat > 117.6))
                    {
                        newStats.modHeat = 106.9;
                        changedStats++;
                    }
                    if (stats.modToxin > 0 && (stats.modToxin < 96.2 || stats.modToxin > 117.6))
                    {
                        newStats.modToxin = 106.9;
                        changedStats++;
                    }

                }
                else
                {

                    if (stats.modCold > 0 && (stats.modCold < 128 || stats.modCold > 156.4))
                    {
                        newStats.modCold = 142.2;
                        changedStats++;
                    }
                    if (stats.modElectric > 0 && (stats.modElectric < 128 || stats.modElectric > 156.4))
                    {
                        newStats.modElectric = 142.2;
                        changedStats++;
                    }
                    if (stats.modHeat > 0 && (stats.modHeat < 128 || stats.modHeat > 156.4))
                    {
                        newStats.modHeat = 142.2;
                        changedStats++;
                    }
                    if (stats.modToxin > 0 && (stats.modToxin < 128 || stats.modToxin > 156.4))
                    {
                        newStats.modToxin = 142.2;
                        changedStats++;
                    }

                }

                if (stats.modImpact > 0 && (stats.modImpact < 192.5 || stats.modImpact > 235.2))
                {
                    newStats.modImpact = 213.85;
                    changedStats++;
                }
                if (stats.modPuncture > 0 && (stats.modPuncture < 192.5 || stats.modPuncture > 235.2))
                {
                    newStats.modPuncture = 213.85;
                    changedStats++;
                }
                if (stats.modSlash > 0 && (stats.modSlash < 192.5 || stats.modSlash > 235.2))
                {
                    newStats.modSlash = 213.85;
                    changedStats++;
                }

                // spliced stats

                if (stats.modStatusDamage > 0 && (stats.modStatusDamage < 96.2 || stats.modStatusDamage > 117.6))
                {
                    newStats.modStatusDamage = 107;
                    changedStats++;
                }
                if (stats.modAmmoEfficiency > 0 && (stats.modAmmoEfficiency < 48.1 || stats.modAmmoEfficiency > 58.8))
                {
                    newStats.modAmmoEfficiency = 53.45;
                    changedStats++;
                }
                if (stats.modBlast > 0 && (stats.modBlast < 96.2 || stats.modBlast > 117.6))
                {
                    newStats.modBlast = 107;
                    changedStats++;
                }
                if (stats.modRadiation > 0 && (stats.modRadiation < 96.2 || stats.modRadiation > 117.6))
                {
                    newStats.modRadiation = 107;
                    changedStats++;
                }
                if (stats.modViral > 0 && (stats.modViral < 96.2 || stats.modViral > 117.6))
                {
                    newStats.modViral = 107;
                    changedStats++;
                }
                if (stats.modCorrosive > 0 && (stats.modCorrosive < 96.2 || stats.modCorrosive > 117.6))
                {
                    newStats.modCorrosive = 107;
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

                if (stats.punchthrough > 0 && (stats.punchthrough < 2.2 || stats.punchthrough > 2.7))
                {
                    newStats.punchthrough = 2.4;
                    changedStats++;
                }

                // elements & IPS

                if (mode != 4)
                {

                    if (stats.modCold > 0 && (stats.modCold < 72.9 || stats.modCold > 89.1))
                    {
                        newStats.modCold = 80.9;
                        changedStats++;
                    }
                    if (stats.modElectric > 0 && (stats.modElectric < 72.9 || stats.modElectric > 89.1))
                    {
                        newStats.modElectric = 80.9;
                        changedStats++;
                    }
                    if (stats.modHeat > 0 && (stats.modHeat < 72.9 || stats.modHeat > 89.1))
                    {
                        newStats.modHeat = 80.9;
                        changedStats++;
                    }
                    if (stats.modToxin > 0 && (stats.modToxin < 72.9 || stats.modToxin > 89.1))
                    {
                        newStats.modToxin = 80.9;
                        changedStats++;
                    }

                }
                else
                {

                    if (stats.modCold > 0 && (stats.modCold < 97 || stats.modCold > 118.5))
                    {
                        newStats.modCold = 107.75;
                        changedStats++;
                    }
                    if (stats.modElectric > 0 && (stats.modElectric < 97 || stats.modElectric > 118.5))
                    {
                        newStats.modElectric = 107.75;
                        changedStats++;
                    }
                    if (stats.modHeat > 0 && (stats.modHeat < 97 || stats.modHeat > 118.5))
                    {
                        newStats.modHeat = 107.75;
                        changedStats++;
                    }
                    if (stats.modToxin > 0 && (stats.modToxin < 97 || stats.modToxin > 118.5))
                    {
                        newStats.modToxin = 107.75;
                        changedStats++;
                    }

                }

                if (stats.modImpact > 0 && (stats.modImpact < 145.8 || stats.modImpact > 178.2))
                {
                    newStats.modImpact = 162.0;
                    changedStats++;
                }
                if (stats.modPuncture > 0 && (stats.modPuncture < 145.8 || stats.modPuncture > 178.2))
                {
                    newStats.modPuncture = 162.0;
                    changedStats++;
                }
                if (stats.modSlash > 0 && (stats.modSlash < 145.8 || stats.modSlash > 178.2))
                {
                    newStats.modSlash = 162.0;
                    changedStats++;
                }

                // spliced stats

                if (stats.modAmmoEfficiency > 0 && (stats.modAmmoEfficiency < 36.4 || stats.modAmmoEfficiency > 44.5))
                {
                    newStats.modAmmoEfficiency = 40.45;
                    changedStats++;
                }

                if (stats.modBlast > 0 && (stats.modBlast < 72.9 || stats.modBlast > 89.1))
                {
                    newStats.modBlast = 80.9;
                    changedStats++;
                }
                if (stats.modRadiation > 0 && (stats.modRadiation < 72.9 || stats.modRadiation > 89.1))
                {
                    newStats.modRadiation = 80.9;
                    changedStats++;
                }
                if (stats.modViral > 0 && (stats.modViral < 72.9 || stats.modViral > 89.1))
                {
                    newStats.modViral = 80.9;
                    changedStats++;
                }
                if (stats.modCorrosive > 0 && (stats.modCorrosive < 72.9 || stats.modCorrosive > 89.1))
                {
                    newStats.modCorrosive = 80.9;
                    changedStats++;
                }

                if (stats.modStatusDamage > 0 && (stats.modStatusDamage < 72.9 || stats.modStatusDamage > 89.1))
                {
                    newStats.modStatusDamage = 80.9;
                    changedStats++;
                }


            }
            else if (positiveAttributes == 2 && negativeAttributes == 1)
            {

                WriteLineIfDebug(stats.name + " is +2 -1");

                if (mode == 1)
                {
                    // rifle

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 66.8 || stats.modReserveAmmo > 81.6))
                    {
                        newStats.modReserveAmmo = 74.2;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 200.5 || stats.modCriticalChance > 245))
                    {
                        newStats.modCriticalChance = 222.75;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 160.4 || stats.modCriticalDamage > 196))
                    {
                        newStats.modCriticalDamage = 178;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 220.5 || stats.modDamage > 269.5))
                    {
                        newStats.modDamage = 245;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 80.2 || stats.modAttackSpeed > 98.1))
                    {
                        newStats.modAttackSpeed = 89.15;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 66.8 || stats.modMagazine > 81.7))
                    {
                        newStats.modMagazine = 74.25;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 120.3 || stats.modMultishot > 147))
                    {
                        newStats.modMultishot = 133.5;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 66.8 || stats.modReloadTime > 81.7))
                    {
                        newStats.modReloadTime = 74.25;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 120.3 || stats.modStatusChance > 147))
                    {
                        newStats.modStatusChance = 133.5;
                        changedStats++;
                    }

                    // penalized stat

                    if (stats.modReserveAmmo < 0 && (stats.modReserveAmmo < -32.6  || stats.modReserveAmmo > -26.7))
                    {
                        newStats.modReserveAmmo = -29.65;
                        changedStats++;
                    }

                    if (stats.modCriticalChance < 0 && (stats.modCriticalChance < -98 || stats.modCriticalChance > -80.2))
                    {
                        newStats.modCriticalChance = -89.1;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage < 0 && (stats.modCriticalDamage < -78.4 || stats.modCriticalDamage > -64.2))
                    {
                        newStats.modCriticalDamage = -71.3;
                        changedStats++;
                    }

                    if (stats.modDamage < 0 && (stats.modDamage < -107.8 || stats.modDamage > -88.2))
                    {
                        newStats.modDamage = -98.0;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed < 0 && (stats.modAttackSpeed < -39.2 || stats.modAttackSpeed > -32.1))
                    {
                        newStats.modAttackSpeed = -35.65;
                        changedStats++;
                    }

                    if (stats.modMagazine < 0 && (stats.modMagazine < -32.7 || stats.modMagazine > -26.7))
                    {
                        newStats.modMagazine = -29.65;
                        changedStats++;
                    }

                    if (stats.modMultishot < 0 && (stats.modMultishot < -58.8 || stats.modMultishot > -48.1))
                    {
                        newStats.modMultishot = -53.45;
                        changedStats++;
                    }

                    if (stats.modReloadTime < 0 && (stats.modReloadTime < -32.7 || stats.modReloadTime > -26.7))
                    {
                        newStats.modReloadTime = -29.65;
                        changedStats++;
                    }

                    if (stats.modStatusChance < 0 && (stats.modStatusChance < -58.8 || stats.modStatusChance > -48.1))
                    {
                        newStats.modStatusChance = -53.45;
                        changedStats++;
                    }

                }
                else if (mode == 2)
                {
                    // shotgun

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 120.3 || stats.modReserveAmmo > 147))
                    {
                        newStats.modReserveAmmo = 133.5;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 120.3 || stats.modCriticalChance > 147))
                    {
                        newStats.modCriticalChance = 133.5;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 120.3 || stats.modCriticalDamage > 147))
                    {
                        newStats.modCriticalDamage = 133.5;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 220.1 || stats.modDamage > 269))
                    {
                        newStats.modDamage = 245;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 120.3 || stats.modAttackSpeed > 147))
                    {
                        newStats.modAttackSpeed = 133.5;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 66.8 || stats.modMagazine > 81.7))
                    {
                        newStats.modMagazine = 74.25;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 160 || stats.modMultishot > 195.5))
                    {
                        newStats.modMultishot = 177.75;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 66.8 || stats.modReloadTime > 81.7))
                    {
                        newStats.modReloadTime = 74.25;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 120.3 || stats.modStatusChance > 147))
                    {
                        newStats.modStatusChance = 133.5;
                        changedStats++;
                    }

                    // penalized stat

                    if (stats.modReserveAmmo < 0 && (stats.modReserveAmmo < -58.8 || stats.modReserveAmmo > -48.1))
                    {
                        newStats.modReserveAmmo = -53.45;
                        changedStats++;
                    }

                    if (stats.modCriticalChance < 0 && (stats.modCriticalChance < -58.8 || stats.modCriticalChance > -48.1))
                    {
                        newStats.modCriticalChance = -53.45;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage < 0 && (stats.modCriticalDamage < -58.8 || stats.modCriticalDamage > -48.1))
                    {
                        newStats.modCriticalDamage = -53.45;
                        changedStats++;
                    }

                    if (stats.modDamage < 0 && (stats.modDamage < -107.8 || stats.modDamage > -88.2))
                    {
                        newStats.modDamage = -98.0;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed < 0 && (stats.modAttackSpeed < -58.8 || stats.modAttackSpeed > -48.1))
                    {
                        newStats.modAttackSpeed = -53.45;
                        changedStats++;
                    }

                    if (stats.modMagazine < 0 && (stats.modMagazine < -32.7 || stats.modMagazine > -26.7))
                    {
                        newStats.modMagazine = -29.65;
                        changedStats++;
                    }

                    if (stats.modMultishot < 0 && (stats.modMultishot < -78.2 || stats.modMultishot > -64))
                    {
                        newStats.modMultishot = -71.1;
                        changedStats++;
                    }

                    if (stats.modReloadTime < 0 && (stats.modReloadTime < -32.7 || stats.modReloadTime > -26.7))
                    {
                        newStats.modReloadTime = -29.65;
                        changedStats++;
                    }

                    if (stats.modStatusChance < 0 && (stats.modStatusChance < -58.8 || stats.modStatusChance > -48.1))
                    {
                        newStats.modStatusChance = -53.45;
                        changedStats++;
                    }

                }
                else if (mode == 3)
                {
                    // secondary

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 120.3 || stats.modReserveAmmo > 147))
                    {
                        newStats.modReserveAmmo = 133.5;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 200.5 || stats.modCriticalChance > 245))
                    {
                        newStats.modCriticalChance = 222.75;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 120.3 || stats.modCriticalDamage > 147))
                    {
                        newStats.modCriticalDamage = 133.5;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 293.5 || stats.modDamage > 358.7))
                    {
                        newStats.modDamage = 245;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 99.8 || stats.modAttackSpeed > 122))
                    {
                        newStats.modAttackSpeed = 110.9;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 66.8 || stats.modMagazine > 81.7))
                    {
                        newStats.modMagazine = 74.25;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 160 || stats.modMultishot > 195.5))
                    {
                        newStats.modMultishot = 177.75;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 66.8 || stats.modReloadTime > 81.7))
                    {
                        newStats.modReloadTime = 74.25;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 120.3 || stats.modStatusChance > 147))
                    {
                        newStats.modStatusChance = 133.5;
                        changedStats++;
                    }

                    // penalized stat

                    if (stats.modReserveAmmo < 0 && (stats.modReserveAmmo < -58.8 || stats.modReserveAmmo > -48.1))
                    {
                        newStats.modReserveAmmo = -53.45;
                        changedStats++;
                    }

                    if (stats.modCriticalChance < 0 && (stats.modCriticalChance < -98 || stats.modCriticalChance > -80.2))
                    {
                        newStats.modCriticalChance = -89.1;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage < 0 && (stats.modCriticalDamage < -58.8 || stats.modCriticalDamage > -48.1))
                    {
                        newStats.modCriticalDamage = -53.45;
                        changedStats++;
                    }

                    if (stats.modDamage < 0 && (stats.modDamage < -143.5 || stats.modDamage > -117.4))
                    {
                        newStats.modDamage = -130.45;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed < 0 && (stats.modAttackSpeed < -48.8 || stats.modAttackSpeed > -39.9))
                    {
                        newStats.modAttackSpeed = -44.35;
                        changedStats++;
                    }

                    if (stats.modMagazine < 0 && (stats.modMagazine < -32.7 || stats.modMagazine > -26.7))
                    {
                        newStats.modMagazine = -29.65;
                        changedStats++;
                    }

                    if (stats.modMultishot < 0 && (stats.modMultishot < -78.2 || stats.modMultishot > -64))
                    {
                        newStats.modMultishot = -71.1;
                        changedStats++;
                    }

                    if (stats.modReloadTime < 0 && (stats.modReloadTime < -32.7 || stats.modReloadTime > -26.7))
                    {
                        newStats.modReloadTime = -29.65;
                        changedStats++;
                    }

                    if (stats.modStatusChance < 0 && (stats.modStatusChance < -58.8 || stats.modStatusChance > -48.1))
                    {
                        newStats.modStatusChance = -53.45;
                        changedStats++;
                    }

                }
                else if (mode == 4)
                {
                    // archgun

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 133.5 || stats.modReserveAmmo > 163.2))
                    {
                        newStats.modReserveAmmo = 148.35;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 133.5 || stats.modCriticalChance > 163.2))
                    {
                        newStats.modCriticalChance = 148.35;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 107.1 || stats.modCriticalDamage > 130.8))
                    {
                        newStats.modCriticalDamage = 118.95;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 133.5 || stats.modDamage > 163.2))
                    {
                        newStats.modDamage = 148.35;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 80.2 || stats.modAttackSpeed > 98.1))
                    {
                        newStats.modAttackSpeed = 89.15;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 80.6 || stats.modMagazine > 98.5))
                    {
                        newStats.modMagazine = 89.55;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 80.6 || stats.modMultishot > 98.5))
                    {
                        newStats.modMultishot = 89.55;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 133.5 || stats.modReloadTime > 163.2))
                    {
                        newStats.modReloadTime = 148.35;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 80.6 || stats.modStatusChance > 98.5))
                    {
                        newStats.modStatusChance = 89.55;
                        changedStats++;
                    }

                    // penalized stat

                    if (stats.modReserveAmmo < 0 && (stats.modReserveAmmo < -65.3 || stats.modReserveAmmo > -53.4))
                    {
                        newStats.modReserveAmmo = -59.35;
                        changedStats++;
                    }

                    if (stats.modCriticalChance < 0 && (stats.modCriticalChance < -65.3 || stats.modCriticalChance > -53.4))
                    {
                        newStats.modCriticalChance = -59.35;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage < 0 && (stats.modCriticalDamage < -52.3 || stats.modCriticalDamage > -42.8))
                    {
                        newStats.modCriticalDamage = -47.55;
                        changedStats++;
                    }

                    if (stats.modDamage < 0 && (stats.modDamage < -65.3 || stats.modDamage > -53.4))
                    {
                        newStats.modDamage = -59.35;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed < 0 && (stats.modAttackSpeed < -39.2 || stats.modAttackSpeed > -32.1))
                    {
                        newStats.modAttackSpeed = -35.65;
                        changedStats++;
                    }

                    if (stats.modMagazine < 0 && (stats.modMagazine < -39.4 || stats.modMagazine > -32.2))
                    {
                        newStats.modMagazine = -35.8;
                        changedStats++;
                    }

                    if (stats.modMultishot < 0 && (stats.modMultishot < -39.4 || stats.modMultishot > -32.2))
                    {
                        newStats.modMultishot = -35.8;
                        changedStats++;
                    }

                    if (stats.modReloadTime < 0 && (stats.modReloadTime < -65.3 || stats.modReloadTime > -53.4))
                    {
                        newStats.modReloadTime = -59.35;
                        changedStats++;
                    }

                    if (stats.modStatusChance < 0 && (stats.modStatusChance < -39.4 || stats.modStatusChance > -32.2))
                    {
                        newStats.modStatusChance = -35.8;
                        changedStats++;
                    }

                }


                if (stats.punchthrough > 0 && (stats.punchthrough < 3.6 || stats.punchthrough > 4.4))
                {
                    newStats.punchthrough = 4;
                    changedStats++;
                }

                // elements & IPS

                if (mode != 4)
                {

                    if (stats.modCold > 0 && (stats.modCold < 120.3 || stats.modCold > 147))
                    {
                        newStats.modCold = 133.65;
                        changedStats++;
                    }
                    if (stats.modElectric > 0 && (stats.modElectric < 120.3 || stats.modElectric > 147))
                    {
                        newStats.modElectric = 133.65;
                        changedStats++;
                    }
                    if (stats.modHeat > 0 && (stats.modHeat < 120.3 || stats.modHeat > 147))
                    {
                        newStats.modHeat = 133.65;
                        changedStats++;
                    }
                    if (stats.modToxin > 0 && (stats.modToxin < 120.3 || stats.modToxin > 147))
                    {
                        newStats.modToxin = 133.65;
                        changedStats++;
                    }

                }
                else
                {

                    if (stats.modCold > 0 && (stats.modCold < 160 || stats.modCold > 195.5))
                    {
                        newStats.modCold = 177.75;
                        changedStats++;
                    }
                    if (stats.modElectric > 0 && (stats.modElectric < 160 || stats.modElectric > 195.5))
                    {
                        newStats.modElectric = 177.75;
                        changedStats++;
                    }
                    if (stats.modHeat > 0 && (stats.modHeat < 160 || stats.modHeat > 195.5))
                    {
                        newStats.modHeat = 177.75;
                        changedStats++;
                    }
                    if (stats.modToxin > 0 && (stats.modToxin < 160 || stats.modToxin > 195.5))
                    {
                        newStats.modToxin = 177.75;
                        changedStats++;
                    }

                }

                if (stats.modImpact > 0 && (stats.modImpact < 240.6 || stats.modImpact > 294))
                {
                    newStats.modImpact = 267.3;
                    changedStats++;
                }
                if (stats.modPuncture > 0 && (stats.modPuncture < 240.6 || stats.modPuncture > 294))
                {
                    newStats.modPuncture = 267.3;
                    changedStats++;
                }
                if (stats.modSlash > 0 && (stats.modSlash < 240.6 || stats.modSlash > 294))
                {
                    newStats.modSlash = 267.3;
                    changedStats++;
                }

                // penalized IPS

                if (stats.modImpact < 0 && (stats.modImpact < -117.6 || stats.modImpact > -96.2))
                {
                    newStats.modImpact = -106.9;
                    changedStats++;
                }
                if (stats.modPuncture < 0 && (stats.modPuncture < -117.6 || stats.modPuncture > -96.2))
                {
                    newStats.modPuncture = -106.9;
                    changedStats++;
                }
                if (stats.modSlash < 0 && (stats.modSlash < -117.6 || stats.modSlash > -96.2))
                {
                    newStats.modSlash = -106.9;
                    changedStats++;
                }

                // spliced stats

                if (stats.modAmmoEfficiency > 0 && (stats.modAmmoEfficiency < 60.1 || stats.modAmmoEfficiency > 73.5))
                {
                    newStats.modAmmoEfficiency = 66.8;
                    changedStats++;
                }

                if (stats.modBlast > 0 && (stats.modBlast < 120.3 || stats.modBlast > 147))
                {
                    newStats.modBlast = 133.65;
                    changedStats++;
                }
                if (stats.modRadiation > 0 && (stats.modRadiation < 120.3 || stats.modRadiation > 147))
                {
                    newStats.modRadiation = 133.65;
                    changedStats++;
                }
                if (stats.modViral > 0 && (stats.modViral < 120.3 || stats.modViral > 147))
                {
                    newStats.modViral = 133.65;
                    changedStats++;
                }
                if (stats.modCorrosive > 0 && (stats.modCorrosive < 120.3 || stats.modCorrosive > 147))
                {
                    newStats.modCorrosive = 133.65;
                    changedStats++;
                }

                if (stats.modStatusDamage > 0 && (stats.modStatusDamage < 120.3 || stats.modStatusDamage > 147))
                {
                    newStats.modStatusDamage = 133.65;
                    changedStats++;
                }


            }
            else if (positiveAttributes == 3 && negativeAttributes == 1)
            {

                WriteLineIfDebug(stats.name + " is +3 -1");


                if (mode == 1)
                {
                    // rifle

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 50.6 || stats.modReserveAmmo > 61.8))
                    {
                        newStats.modReserveAmmo = 56.2;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 151.9 || stats.modCriticalChance > 185.6))
                    {
                        newStats.modCriticalChance = 168.75;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 121.5 || stats.modCriticalDamage > 148.5))
                    {
                        newStats.modCriticalDamage = 135;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 167.1 || stats.modDamage > 204.2))
                    {
                        newStats.modDamage = 185.65;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 60.8 || stats.modAttackSpeed > 74.3))
                    {
                        newStats.modAttackSpeed = 67.55;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 50.6 || stats.modMagazine > 61.9))
                    {
                        newStats.modMagazine = 56.25;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 91.1 || stats.modMultishot > 111.4))
                    {
                        newStats.modMultishot = 101.25;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 50.6 || stats.modReloadTime > 61.9))
                    {
                        newStats.modReloadTime = 56.25;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 91.1 || stats.modStatusChance > 111.4))
                    {
                        newStats.modStatusChance = 101.25;
                        changedStats++;
                    }

                    // penalized stat

                    if (stats.modReserveAmmo < 0 && (stats.modReserveAmmo < -49.5 || stats.modReserveAmmo > -40.5))
                    {
                        newStats.modReserveAmmo = -45;
                        changedStats++;
                    }

                    if (stats.modCriticalChance < 0 && (stats.modCriticalChance < -148.5 || stats.modCriticalChance > -121.5))
                    {
                        newStats.modCriticalChance = -135;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage < 0 && (stats.modCriticalDamage < -118.8 || stats.modCriticalDamage > -97.2))
                    {
                        newStats.modCriticalDamage = -108.0;
                        changedStats++;
                    }

                    if (stats.modDamage < 0 && (stats.modDamage < -163.3 || stats.modDamage > -133.6))
                    {
                        newStats.modDamage = -148.45;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed < 0 && (stats.modAttackSpeed < -59.4 || stats.modAttackSpeed > -48.6))
                    {
                        newStats.modAttackSpeed = -54.0;
                        changedStats++;
                    }

                    if (stats.modMagazine < 0 && (stats.modMagazine < -49.5 || stats.modMagazine > -40.5))
                    {
                        newStats.modMagazine = -45;
                        changedStats++;
                    }

                    if (stats.modMultishot < 0 && (stats.modMultishot < -89.1 || stats.modMultishot > -72.9))
                    {
                        newStats.modMultishot = -81.0;
                        changedStats++;
                    }

                    if (stats.modReloadTime < 0 && (stats.modReloadTime < -49.5 || stats.modReloadTime > -40.5))
                    {
                        newStats.modReloadTime = -45;
                        changedStats++;
                    }

                    if (stats.modStatusChance < 0 && (stats.modStatusChance < -89.1 || stats.modStatusChance > -72.9))
                    {
                        newStats.modStatusChance = -81.0;
                        changedStats++;
                    }

                }
                else if (mode == 2)
                {
                    // shotgun

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 91.1 || stats.modReserveAmmo > 111.4))
                    {
                        newStats.modReserveAmmo = 101.25;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 91.1 || stats.modCriticalChance > 111.4))
                    {
                        newStats.modCriticalChance = 101.25;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 91.1 || stats.modCriticalDamage > 111.4))
                    {
                        newStats.modCriticalDamage = 101.25;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 166.8 || stats.modDamage > 203.8))
                    {
                        newStats.modDamage = 185.3;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 91.1 || stats.modAttackSpeed > 111.4))
                    {
                        newStats.modAttackSpeed = 101.25;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 50.6 || stats.modMagazine > 61.9))
                    {
                        newStats.modMagazine = 56.25;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 121.2 || stats.modMultishot > 148.1))
                    {
                        newStats.modMultishot = 134.65;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 50.6 || stats.modReloadTime > 61.9))
                    {
                        newStats.modReloadTime = 56.25;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 91.1 || stats.modStatusChance > 111.4))
                    {
                        newStats.modStatusChance = 101.25;
                        changedStats++;
                    }

                    // penalized stat

                    if (stats.modReserveAmmo < 0 && (stats.modReserveAmmo < -89.1 || stats.modReserveAmmo > -72.9))
                    {
                        newStats.modReserveAmmo = -81.0;
                        changedStats++;
                    }

                    if (stats.modCriticalChance < 0 && (stats.modCriticalChance < -89.1 || stats.modCriticalChance > -72.9))
                    {
                        newStats.modCriticalChance = -81.0;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage < 0 && (stats.modCriticalDamage < -89.1 || stats.modCriticalDamage > -72.9))
                    {
                        newStats.modCriticalDamage = -81.0;
                        changedStats++;
                    }

                    if (stats.modDamage < 0 && (stats.modDamage < -163.1 || stats.modDamage > -133.4))
                    {
                        newStats.modDamage = -148.45;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed < 0 && (stats.modAttackSpeed < -89.1 || stats.modAttackSpeed > -72.9))
                    {
                        newStats.modAttackSpeed = -81.0;
                        changedStats++;
                    }

                    if (stats.modMagazine < 0 && (stats.modMagazine < -49.5 || stats.modMagazine > -40.5))
                    {
                        newStats.modMagazine = -45;
                        changedStats++;
                    }

                    if (stats.modMultishot < 0 && (stats.modMultishot < -118.5 || stats.modMultishot > -97))
                    {
                        newStats.modMultishot = -107.75;
                        changedStats++;
                    }

                    if (stats.modReloadTime < 0 && (stats.modReloadTime < -49.5 || stats.modReloadTime > -40.5))
                    {
                        newStats.modReloadTime = -45;
                        changedStats++;
                    }

                    if (stats.modStatusChance < 0 && (stats.modStatusChance < -89.1 || stats.modStatusChance > -72.9))
                    {
                        newStats.modStatusChance = -81.0;
                        changedStats++;
                    }

                }
                else if (mode == 3)
                {
                    // secondary

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 91.1 || stats.modReserveAmmo > 111.4))
                    {
                        newStats.modReserveAmmo = 101.25;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 151.9 || stats.modCriticalChance > 185.6))
                    {
                        newStats.modCriticalChance = 168.75;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 91.1 || stats.modCriticalDamage > 111.4))
                    {
                        newStats.modCriticalDamage = 101.25;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 222.3 || stats.modDamage > 271.8))
                    {
                        newStats.modDamage = 247.05;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 75.6 || stats.modAttackSpeed > 92.4))
                    {
                        newStats.modAttackSpeed = 84.0;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 50.6 || stats.modMagazine > 61.9))
                    {
                        newStats.modMagazine = 56.25;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 121.2 || stats.modMultishot > 148.1))
                    {
                        newStats.modMultishot = 134.65;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 50.6 || stats.modReloadTime > 61.9))
                    {
                        newStats.modReloadTime = 56.25;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 91.1 || stats.modStatusChance > 111.4))
                    {
                        newStats.modStatusChance = 101.25;
                        changedStats++;
                    }

                    // penalized stat

                    if (stats.modReserveAmmo < 0 && (stats.modReserveAmmo < -89.1 || stats.modReserveAmmo > -72.9))
                    {
                        newStats.modReserveAmmo = -81.0;
                        changedStats++;
                    }

                    if (stats.modCriticalChance < 0 && (stats.modCriticalChance < -148.5 || stats.modCriticalChance > -121.5))
                    {
                        newStats.modCriticalChance = -135.0;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage < 0 && (stats.modCriticalDamage < -89.1 || stats.modCriticalDamage > -72.9))
                    {
                        newStats.modCriticalDamage = -81.0;
                        changedStats++;
                    }

                    if (stats.modDamage < 0 && (stats.modDamage < -217.4 || stats.modDamage > -177.9))
                    {
                        newStats.modDamage = -197.65;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed < 0 && (stats.modAttackSpeed < -74 || stats.modAttackSpeed > -60.5))
                    {
                        newStats.modAttackSpeed = -67.25;
                        changedStats++;
                    }

                    if (stats.modMagazine < 0 && (stats.modMagazine < -49.5 || stats.modMagazine > -40.5))
                    {
                        newStats.modMagazine = -45;
                        changedStats++;
                    }

                    if (stats.modMultishot < 0 && (stats.modMultishot < -118.5 || stats.modMultishot > -97))
                    {
                        newStats.modMultishot = -107.75;
                        changedStats++;
                    }

                    if (stats.modReloadTime < 0 && (stats.modReloadTime < -49.5 || stats.modReloadTime > -40.5))
                    {
                        newStats.modReloadTime = -45;
                        changedStats++;
                    }

                    if (stats.modStatusChance < 0 && (stats.modStatusChance < -89.1 || stats.modStatusChance > -72.9))
                    {
                        newStats.modStatusChance = -81.0;
                        changedStats++;
                    }

                }
                else if (mode == 4)
                {
                    // archgun

                    if (stats.modReserveAmmo > 0 && (stats.modReserveAmmo < 101.1 || stats.modReserveAmmo > 123.6))
                    {
                        newStats.modReserveAmmo = 112.35;
                        changedStats++;
                    }

                    if (stats.modCriticalChance > 0 && (stats.modCriticalChance < 101.1 || stats.modCriticalChance > 123.6))
                    {
                        newStats.modCriticalChance = 112.35;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage > 0 && (stats.modCriticalDamage < 81.1 || stats.modCriticalDamage > 99.1))
                    {
                        newStats.modCriticalDamage = 90.1;
                        changedStats++;
                    }

                    if (stats.modDamage > 0 && (stats.modDamage < 101.1 || stats.modDamage > 123.6))
                    {
                        newStats.modDamage = 112.35;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed > 0 && (stats.modAttackSpeed < 60.8 || stats.modAttackSpeed > 74.3))
                    {
                        newStats.modAttackSpeed = 67.55;
                        changedStats++;
                    }

                    if (stats.modMagazine > 0 && (stats.modMagazine < 61.1 || stats.modMagazine > 74.6))
                    {
                        newStats.modMagazine = 67.85;
                        changedStats++;
                    }

                    if (stats.modMultishot > 0 && (stats.modMultishot < 61.1 || stats.modMultishot > 74.6))
                    {
                        newStats.modMultishot = 67.85;
                        changedStats++;
                    }

                    if (stats.modReloadTime > 0 && (stats.modReloadTime < 101.1 || stats.modReloadTime > 123.6))
                    {
                        newStats.modReloadTime = 112.35;
                        changedStats++;
                    }

                    if (stats.modStatusChance > 0 && (stats.modStatusChance < 61.1 || stats.modStatusChance > 74.6))
                    {
                        newStats.modStatusChance = 67.85;
                        changedStats++;
                    }

                    // penalized stat

                    if (stats.modReserveAmmo < 0 && (stats.modReserveAmmo < -98.9 || stats.modReserveAmmo > -80.9))
                    {
                        newStats.modReserveAmmo = -89.9;
                        changedStats++;
                    }

                    if (stats.modCriticalChance < 0 && (stats.modCriticalChance < -98.9 || stats.modCriticalChance > -80.9))
                    {
                        newStats.modCriticalChance = -89.9;
                        changedStats++;
                    }
                    if (stats.modCriticalDamage < 0 && (stats.modCriticalDamage < -79.3 || stats.modCriticalDamage > -64.9))
                    {
                        newStats.modCriticalDamage = -72.1;
                        changedStats++;
                    }

                    if (stats.modDamage < 0 && (stats.modDamage < -98.9 || stats.modDamage > -80.9))
                    {
                        newStats.modDamage = -89.9;
                        changedStats++;
                    }

                    if (stats.modAttackSpeed < 0 && (stats.modAttackSpeed < -59.4 || stats.modAttackSpeed > -48.6))
                    {
                        newStats.modAttackSpeed = -54.0;
                        changedStats++;
                    }

                    if (stats.modMagazine < 0 && (stats.modMagazine < -59.7 || stats.modMagazine > -48.8))
                    {
                        newStats.modMagazine = -54.25;
                        changedStats++;
                    }

                    if (stats.modMultishot < 0 && (stats.modMultishot < -59.7 || stats.modMultishot > -48.8))
                    {
                        newStats.modMultishot = -54.25;
                        changedStats++;
                    }

                    if (stats.modReloadTime < 0 && (stats.modReloadTime < -98.9 || stats.modReloadTime > -80.9))
                    {
                        newStats.modReloadTime = -89.9;
                        changedStats++;
                    }

                    if (stats.modStatusChance < 0 && (stats.modStatusChance < -59.7 || stats.modStatusChance > -48.8))
                    {
                        newStats.modStatusChance = -54.25;
                        changedStats++;
                    }

                }

                if (stats.punchthrough > 0 && (stats.punchthrough < 2.7 || stats.punchthrough > 3.3))
                {
                    newStats.punchthrough = 3;
                    changedStats++;
                }

                // elements & IPS

                if (mode != 4)
                {

                    if (stats.modCold > 0 && (stats.modCold < 91.1 || stats.modCold > 111.4))
                    {
                        newStats.modCold = 101.25;
                        changedStats++;
                    }
                    if (stats.modElectric > 0 && (stats.modElectric < 91.1 || stats.modElectric > 111.4))
                    {
                        newStats.modElectric = 101.25;
                        changedStats++;
                    }
                    if (stats.modHeat > 0 && (stats.modHeat < 91.1 || stats.modHeat > 111.4))
                    {
                        newStats.modHeat = 101.25;
                        changedStats++;
                    }
                    if (stats.modToxin > 0 && (stats.modToxin < 91.1 || stats.modToxin > 111.4))
                    {
                        newStats.modToxin = 101.25;
                        changedStats++;
                    }

                }
                else
                {

                    if (stats.modCold > 0 && (stats.modCold < 121.2 || stats.modCold > 148.1))
                    {
                        newStats.modCold = 134.65;
                        changedStats++;
                    }
                    if (stats.modElectric > 0 && (stats.modElectric < 121.2 || stats.modElectric > 148.1))
                    {
                        newStats.modElectric = 134.65;
                        changedStats++;
                    }
                    if (stats.modHeat > 0 && (stats.modHeat < 121.2 || stats.modHeat > 148.1))
                    {
                        newStats.modHeat = 134.65;
                        changedStats++;
                    }
                    if (stats.modToxin > 0 && (stats.modToxin < 121.2 || stats.modToxin > 148.1))
                    {
                        newStats.modToxin = 134.65;
                        changedStats++;
                    }

                }

                if (stats.modImpact > 0 && (stats.modImpact < 182.2 || stats.modImpact > 222.8))
                {
                    newStats.modImpact = 202.5;
                    changedStats++;
                }
                if (stats.modPuncture > 0 && (stats.modPuncture < 182.2 || stats.modPuncture > 222.8))
                {
                    newStats.modPuncture = 202.5;
                    changedStats++;
                }
                if (stats.modSlash > 0 && (stats.modSlash < 182.2 || stats.modSlash > 222.8))
                {
                    newStats.modSlash = 202.5;
                    changedStats++;
                }

                // penalized IPS

                if (stats.modImpact < 0 && (stats.modImpact < -178.2 || stats.modImpact > -145.8))
                {
                    newStats.modImpact = -162.0;
                    changedStats++;
                }
                if (stats.modPuncture < 0 && (stats.modPuncture < -178.2 || stats.modPuncture > -145.8))
                {
                    newStats.modPuncture = -162.0;
                    changedStats++;
                }
                if (stats.modSlash < 0 && (stats.modSlash < -178.2 || stats.modSlash > -145.8))
                {
                    newStats.modSlash = -162.0;
                    changedStats++;
                }

                // spliced stats

                if (stats.modAmmoEfficiency > 0 && (stats.modAmmoEfficiency < 45.6 || stats.modAmmoEfficiency > 55.7))
                {
                    newStats.modAmmoEfficiency = 50.65;
                    changedStats++;
                }

                if (stats.modBlast > 0 && (stats.modBlast < 91.1 || stats.modBlast > 112.9))
                {
                    newStats.modBlast = 102.0;
                    changedStats++;
                }
                if (stats.modRadiation > 0 && (stats.modRadiation < 91.1 || stats.modRadiation > 112.9))
                {
                    newStats.modRadiation = 102.0;
                    changedStats++;
                }
                if (stats.modViral > 0 && (stats.modViral < 91.1 || stats.modViral > 112.9))
                {
                    newStats.modViral = 102.0;
                    changedStats++;
                }
                if (stats.modCorrosive > 0 && (stats.modCorrosive < 91.1 || stats.modCorrosive > 112.9))
                {
                    newStats.modCorrosive = 102.0;
                    changedStats++;
                }

                if (stats.modStatusDamage > 0 && (stats.modStatusDamage < 91.1 || stats.modStatusDamage > 112.9))
                {
                    newStats.modStatusDamage = 102.0;
                    changedStats++;
                }

            }
            else
            {
                MessageBox.Show("Riven disposition conversion failed for " + stats.name + " - " + stats.id + ".\n\nPositive attributes: " + positiveAttributes + "\nNegative attributes: " + negativeAttributes, "Riven Disposition Conversion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                WriteLineIfDebug("Riven disposition conversion failed for " + stats.name + " - " + stats.id + ".\n\nPositive attributes: " + positiveAttributes + "\nNegative attributes: " + negativeAttributes);
            }
            if (changedStats > 0)
            {
                WriteLineIfDebug("Changed " + changedStats + " stats for " + stats.name + " - " + stats.id + " using mode " + mode);
                WriteLineIfDebug("Positive attributes: " + positiveAttributes + "\nNegative attributes: " + negativeAttributes);
                WriteLineIfDebug("Original stats: \n");
                WriteLineIfDebug(Methods.StatDisplay.generateStatsDescription(stats));
                WriteLineIfDebug("\nNew stats: \n");
                WriteLineIfDebug(Methods.StatDisplay.generateStatsDescription(newStats));
                WriteLineIfDebug();
            } else
            {
                WriteLineIfDebug("No stats were changed for " + stats.name + " - " + stats.id);
            }
            return newStats;
        }
    }
}