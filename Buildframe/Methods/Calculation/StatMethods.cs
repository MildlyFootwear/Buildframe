using Buildframe.GameData;

namespace Buildframe.Methods.Calculation
{
    public class StatMethods
    {
        public static int summedCnt = 0;

        static void appendTagIfValid(StatsData s, StatsData stats, string tag)
        {
            if (s.tags.Contains(tag) && !stats.tags.Contains(tag))
            {
                WriteLineIfDebug("  Tag \"" + tag + "\" found on " + s, DebuggingStatManip);
                stats.tags += " " + tag;
            }
        }

        public static StatsData sumStats(List<StatsData> statsList, bool radialOverride = false)
        {
            if (statsList.Count == 0)
            {
                return new StatsData();
            }
            StatsData stats = new StatsData();
            summedCnt++;
            stats.name = "";
            stats.id = "summedTransient" + summedCnt;

            WriteLineIfDebug("Starting stats sum for " + statsList.Count + " stats");
            bool isRadial = radialOverride;
            if (radialOverride)
            {
                WriteLineIfDebug(" Radial fire mode forced by override.", DebuggingStatManip);
            }
            foreach (StatsData s in statsList)
            {
                if (s.incarnon)
                {
                    stats.incarnon = true;
                    stats.baseMagazine = s.baseMagazine;
                }
                if (!isRadial && s.tags.Contains("RadialFireMode"))
                {
                    WriteLineIfDebug(" Detected radial fire mode stat: " + s.id + "/" + s.name, DebuggingStatManip);
                    isRadial = true;
                }
            }
            int index = 0;
            foreach (StatsData s in statsList)
            {
                if (isRadial && s.tags.Contains("ExcludeRadialFire"))
                {
                    WriteLineIfDebug(" Skipping: " + s.id + "/" + s.name + " from stats (radial fire mode exclusion).", DebuggingStatManip);
                    continue;
                }

                bool skip = false;
                if (index != 0)
                {
                    foreach (string tag in s.tags.Split(' '))
                    {
                        if (tag.StartsWith("-"))
                        {
                            WriteLineIfDebug("  Exclusion tag \"" + tag + "\" found on " + s, DebuggingStatManip);
                            if (statsList[0].tags.Split(' ').Contains(tag.Substring(1)))
                            {
                                skip = true;
                                WriteLineIfDebug(" Skipping: " + s.id + "/" + s.name + " from stats (exclusion tag " + tag + " found).", DebuggingStatManip);
                                break;
                            }
                        }
                    }

                    if (skip)
                    {
                        continue;
                    }
                }

                if (stats.incarnon && s.tags.Contains("NoIncarnonMode"))
                {
                    WriteLineIfDebug(" Skipping: " + s.id + "/" + s.name + " from stats (incarnon mode exclusion).", DebuggingStatManip);
                    continue;
                }

                WriteLineIfDebug(" Adding: " + s.id + "/" + s.name + " to stats.", DebuggingStatManip);

                stats.name += s.name + ", ";

                appendTagIfValid(s, stats, "Devouring_Attrition");
                appendTagIfValid(s, stats, "Multishot_Consumes_Reserve_Ammo");
                appendTagIfValid(s, stats, "Multishot_Locked");
                appendTagIfValid(s, stats, "Firerate_Locked");
                appendTagIfValid(s, stats, "Secondary_Enervate_Rank_0");
                appendTagIfValid(s, stats, "Secondary_Enervate_Rank_1");
                appendTagIfValid(s, stats, "Secondary_Enervate_Rank_2");
                appendTagIfValid(s, stats, "Secondary_Enervate_Rank_3");
                appendTagIfValid(s, stats, "Secondary_Enervate_Rank_4");
                appendTagIfValid(s, stats, "Secondary_Enervate_Rank_5");
                appendTagIfValid(s, stats, "Semi_Auto_Fire");
                appendTagIfValid(s, stats, "Held_Beam_Fire");
                appendTagIfValid(s, stats, "Volt_Shield_Double_Crit_Damage");

                stats.punchthrough += s.punchthrough;

                stats.baseDamage += s.baseDamage;
                stats.baseDamagePercentage += s.baseDamagePercentage;

                stats.baseAttackSpeed += s.baseAttackSpeed;

                stats.baseReloadTime += s.baseReloadTime;
                if (!stats.incarnon)
                {
                    stats.baseMagazine += s.baseMagazine;
                }
                stats.baseChargeTime += s.baseChargeTime;

                stats.baseSlash += s.baseSlash;
                stats.baseImpact += s.baseImpact;
                stats.basePuncture += s.basePuncture;

                stats.baseHeat += s.baseHeat;
                stats.baseCold += s.baseCold;
                stats.baseElectric += s.baseElectric;
                stats.baseToxin += s.baseToxin;
                stats.baseTau += s.baseTau;

                stats.baseBlast += s.baseBlast;
                stats.baseRadiation += s.baseRadiation;
                stats.baseViral += s.baseViral;
                stats.baseCorrosive += s.baseCorrosive;
                stats.baseMagnetic += s.baseMagnetic;
                stats.baseGas += s.baseGas;

                stats.baseMultishot += s.baseMultishot;

                stats.baseCriticalChance += s.baseCriticalChance;
                stats.baseCriticalDamage += s.baseCriticalDamage;
                if (s.tags.Contains("Divide_Status_By_Base_Multishot"))
                {
                    stats.baseStatusChance += s.baseStatusChance / stats.baseMultishot;
                } else
                {
                    stats.baseStatusChance += s.baseStatusChance;
                }
                stats.baseStatusDamage += s.baseStatusDamage;

                stats.baseReserveAmmo += s.baseReserveAmmo;



                stats.modDamage += s.modDamage;
                stats.modDamagePercentage += s.modDamagePercentage;
                stats.modDamageFaction += s.modDamageFaction;

                stats.modAttackSpeed += s.modAttackSpeed;

                stats.modReloadTime += s.modReloadTime;
                if (!stats.incarnon)
                {
                    stats.modMagazine += s.modMagazine;
                    stats.modAmmoEfficiency += s.modAmmoEfficiency;
                }
                stats.modChargeTime += s.modChargeTime;

                stats.modSlash += s.modSlash;
                stats.modImpact += s.modImpact;
                stats.modPuncture += s.modPuncture;

                stats.modTau += s.modTau;

                if (!s.tags.Contains("No_Combine"))
                {
                    if (stats.combinedBlast)
                    {
                        stats.modBlast += s.modHeat + s.modCold;
                    }
                    if (stats.combinedRadiation)
                    {
                        stats.modRadiation += s.modElectric + s.modHeat;
                    }
                    if (stats.combinedViral)
                    {
                        stats.modViral += s.modToxin + s.modCold;
                    }
                    if (stats.combinedCorrosive)
                    {
                        stats.modCorrosive += s.modToxin + s.modElectric;
                    }
                    if (stats.combinedMagnetic)
                    {
                        stats.modMagnetic += s.modElectric + s.modCold;
                    }
                    if (stats.combinedGas)
                    {
                        stats.modGas += s.modToxin + s.modHeat;
                    }

                    if (stats.combinedGas == false && stats.combinedBlast == false && stats.combinedRadiation == false)
                    {
                        stats.modHeat += s.modHeat;
                    }
                    if (stats.combinedBlast == false && stats.combinedMagnetic == false && stats.combinedRadiation == false)
                    {
                        stats.modCold += s.modCold;
                    }
                    if (stats.combinedRadiation == false && stats.combinedCorrosive == false && stats.combinedMagnetic == false)
                    {
                        stats.modElectric += s.modElectric;
                    }
                    if (stats.combinedViral == false && stats.combinedCorrosive == false && stats.combinedGas == false)
                    {
                        stats.modToxin += s.modToxin;
                    }
                } else
                {
                    stats.modNoCombineHeat += s.modHeat;
                    stats.modNoCombineCold += s.modCold;
                    stats.modNoCombineElectric += s.modElectric;
                    stats.modNoCombineToxin += s.modToxin;
                }

                stats.modNoCombineHeat += s.modNoCombineHeat;
                stats.modNoCombineCold += s.modNoCombineCold;
                stats.modNoCombineElectric += s.modNoCombineElectric;
                stats.modNoCombineToxin += s.modNoCombineToxin;


                stats.modBlast += s.modBlast;
                stats.modRadiation += s.modRadiation;
                stats.modViral += s.modViral;
                stats.modCorrosive += s.modCorrosive;
                stats.modMagnetic += s.modMagnetic;
                stats.modGas += s.modGas;

                stats.modDoTHeat += s.modHeat;
                stats.modDoTElectric += s.modElectric;
                stats.modDoTToxin += s.modToxin;
                stats.modDoTGas += s.modGas;


                stats.modDoTHeat += s.modDoTHeat;
                stats.modDoTElectric += s.modDoTElectric;
                stats.modDoTToxin += s.modDoTToxin;
                stats.modDoTGas += s.modDoTGas;

                stats.modMultishot += s.modMultishot;

                stats.modCriticalChance += s.modCriticalChance;
                stats.modCriticalDamage += s.modCriticalDamage;

                stats.modStatusChance += s.modStatusChance;
                stats.modStatusDamage += s.modStatusDamage;

                stats.modReserveAmmo += s.modReserveAmmo;

                stats.finalDamage += s.finalDamage;

                stats.finalReloadTime += s.finalReloadTime;
                if (!stats.incarnon)
                {
                    stats.finalMagazine += s.finalMagazine;
                    stats.finalAmmoEfficiency += s.finalAmmoEfficiency;

                }
                stats.finalChargeTime += s.finalChargeTime;

                stats.finalSlash += s.finalSlash;
                stats.finalImpact += s.finalImpact;
                stats.finalPuncture += s.finalPuncture;

                stats.finalHeat += s.finalHeat;
                stats.finalCold += s.finalCold;
                stats.finalElectric += s.finalElectric;
                stats.finalToxin += s.finalToxin;

                stats.finalBlast += s.finalBlast;
                stats.finalRadiation += s.finalRadiation;
                stats.finalViral += s.finalViral;
                stats.finalCorrosive += s.finalCorrosive;
                stats.finalMagnetic += s.finalMagnetic;
                stats.finalGas += s.finalGas;

                stats.finalMultishot += s.finalMultishot;

                stats.finalCriticalChance += s.finalCriticalChance;
                stats.finalCriticalDamage += s.finalCriticalDamage;
                if (s.tags.Contains("Divide_Status_By_Base_Multishot"))
                {
                    stats.finalStatusChance += s.finalStatusChance / stats.baseMultishot;
                }
                else
                {
                    stats.finalStatusChance += s.finalStatusChance;
                }
                stats.finalStatusDamage += s.finalStatusDamage;

                stats.ammoRegen += s.ammoRegen;

                if (s.multishotDamageMultiplier != 1)
                {
                    stats.multishotDamageMultiplier *= s.multishotDamageMultiplier;
                }

                if (s.finalAttackSpeed != 0)
                {
                    stats.speedMultiplier *= 1 + (s.finalAttackSpeed / 100);
                }

                stats.extraHit += s.extraHit;

                if (s.tags.Contains("Multishot_Exclusive_Damage_Mult"))
                {
                    stats.multishotDamageMultiplier *= 1 + (s.finalDamagePercentage / 100);
                }
                else if (s.tags.Contains("Extra_Hit"))
                {
                    if (!stats.incarnon || s.tags.Contains("Extra_Hit_For_Incarnon"))
                    {
                        stats.extraHit += s.finalDamagePercentage / 100;
                    }
                }
                else
                {
                    stats.damageMultiplier *= 1 + (s.finalDamagePercentage / 100);
                }

                stats.damageMultiplier *= s.damageMultiplier;
                stats.speedMultiplier *= s.speedMultiplier;
                index++;
            }


            if (stats.baseDamage > 0)
            {
                double dmgTotal = stats.baseImpact + stats.basePuncture + stats.baseSlash + stats.baseHeat + stats.baseCold + stats.baseElectric + stats.baseToxin + stats.baseBlast + stats.baseRadiation + stats.baseViral + stats.baseCorrosive + stats.baseMagnetic + stats.baseGas;
                if (dmgTotal > 0)
                {
                    stats.baseImpact += stats.baseImpact / dmgTotal * stats.baseDamage;
                    stats.basePuncture += stats.basePuncture / dmgTotal * stats.baseDamage;
                    stats.baseSlash += stats.baseSlash / dmgTotal * stats.baseDamage;
                    stats.baseHeat += stats.baseHeat / dmgTotal * stats.baseDamage;
                    stats.baseCold += stats.baseCold / dmgTotal * stats.baseDamage;
                    stats.baseElectric += stats.baseElectric / dmgTotal * stats.baseDamage;
                    stats.baseToxin += stats.baseToxin / dmgTotal * stats.baseDamage;
                    stats.baseBlast += stats.baseBlast / dmgTotal * stats.baseDamage;
                    stats.baseRadiation += stats.baseRadiation / dmgTotal * stats.baseDamage;
                    stats.baseViral += stats.baseViral / dmgTotal * stats.baseDamage;
                    stats.baseCorrosive += stats.baseCorrosive / dmgTotal * stats.baseDamage;
                    stats.baseMagnetic += stats.baseMagnetic / dmgTotal * stats.baseDamage;
                    stats.baseGas += stats.baseGas / dmgTotal * stats.baseDamage;
                    stats.baseDamage = 0;
                }
            }

            // Floor damage so it doesn't go negative.
            stats.modSlash = Math.Max(stats.modSlash, -100);
            stats.modImpact = Math.Max(stats.modImpact, -100);
            stats.modPuncture = Math.Max(stats.modPuncture, -100);

            stats.name = stats.name.Trim().TrimEnd(',');

            return stats;
        }

        public static int identifyEnervate(StatsData stats)
        {
            string arcaneTags = stats.tags;
            int returnValue = 0;
            if (!arcaneTags.Contains("Secondary_Enervate_Rank"))
            {
                return 0;
            }
            if (arcaneTags.Contains("Secondary_Enervate_Rank_0"))
            {
                returnValue = 1;
            }
            else if (arcaneTags.Contains("Secondary_Enervate_Rank_1"))
            {
                returnValue = 2;
            }
            else if (arcaneTags.Contains("Secondary_Enervate_Rank_2"))
            {
                returnValue = 3;
            }
            else if (arcaneTags.Contains("Secondary_Enervate_Rank_3"))
            {
                returnValue = 4;
            }
            else if (arcaneTags.Contains("Secondary_Enervate_Rank_4"))
            {
                returnValue = 5;
            }
            else if (arcaneTags.Contains("Secondary_Enervate_Rank_5"))
            {
                returnValue = 6;
            }
            WriteLineIfDebug("Identified Enervate level " + returnValue + " from arcane " + stats + " - " + stats.id, DebuggingStatManip);
            return returnValue;
        }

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
                } else if (mode == 2)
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

            } else if (positiveAttributes == 3 && negativeAttributes == 0)
            {

                WriteLineIfDebug(stats.name + " is +3");

            } else if(positiveAttributes == 2 && negativeAttributes == 1)
            {

                WriteLineIfDebug(stats.name + " is +2 -1");

            } else if (positiveAttributes == 3 && negativeAttributes == 1)
            {

                WriteLineIfDebug(stats.name + " is +3 -1");

            } else
            {
                MessageBox.Show("Riven disposition conversion failed for " + stats.name + " - " + stats.id + ".\n\nPositive attributes: " + positiveAttributes + "\nNegative attributes: " + negativeAttributes, "Riven Disposition Conversion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                WriteLineIfDebug("Riven disposition conversion failed for " + stats.name + " - " + stats.id + ".\n\nPositive attributes: " + positiveAttributes + "\nNegative attributes: " + negativeAttributes);
            }

            return newStats;
        }
    }

}
