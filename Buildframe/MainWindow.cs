using Buildframe.Forms;
using Buildframe.GameData;
using Buildframe.Methods;

namespace Buildframe
{
    public partial class MainWindow : Form
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public List<ComboBox> modBoxes = new();
        public List<ComboBox> miscBoxes = new();
        public List<Label> primaryValueLabels = new();
        public List<Label> radialValueLabels = new();
        public bool pauseHandler = false;

        public List<string> validModIDs = new();
        public List<string> validArcaneIDs = new();
        public List<string> validMiscIDs = new();

        public List<StatsData> selectedStats = new();

        public WeaponData currentWeapon = new();
        public string[] selectedWeaponTags = { "None" };
        public StatsData selectedFiremode = new();
        public StatsData selectedFiremodeRadial = new();
        public StatsData selectedFiremodeWithAppliedStats = new();
        public StatsData selectedFiremodeRadialWithAppliedStats = new();

        public Dictionary<ComboBox, string> boxSelectedEffectsIDs = new();

        public string lastSavedWeaponID = "";
        public string lastSavedBuildName = "";
        public string lastBuildDirectory = "";

        public void loadWeapon(WeaponData weapon)
        {
            currentWeapon = weapon;

            if (weapon.id == "")
            {
                saveToolStripMenuItem.Enabled = false;
                Text = Settings.Default.ToolName + " " + Settings.Default.Version;

                currentWeapon = new WeaponData();
                StatsData Firemode = new StatsData();
                Firemode.name = "[Firemode]";
                currentWeapon.fireModes.Add(Firemode);
                comboBoxFireMode.Items.Clear();
                comboBoxFireMode.Items.Add(Firemode);
                selectedWeaponTags = weapon.tags.Split(' ');
                labelWeaponName.Text = weapon.name;

                setHandlerPause(true);
                loadValidIDs();
                loadArcanesToSelectionBox();
                loadModsToSelectionBox();
                loadMiscsToSelectionBox();

                comboBoxArchgunArcane.Visible = false;
                comboBoxArchgunArcane.SelectedIndex = 0;

                setHandlerPause(false);
                setMainLabels(1);
                comboBoxFireMode.SelectedIndex = 0;
                return;

            }

            saveToolStripMenuItem.Enabled = true;

            Text = Settings.Default.ToolName + " " + Settings.Default.Version + " - " + currentWeapon.name;
            selectedWeaponTags = weapon.tags.Split(' ');

            comboBoxFireMode.Items.Clear();
            foreach (StatsData fm in weapon.fireModes)
            {
                comboBoxFireMode.Items.Add(fm);
            }
            labelWeaponName.Text = weapon.name;
            setHandlerPause(true);
            loadValidIDs();
            loadArcanesToSelectionBox();
            loadModsToSelectionBox();
            loadMiscsToSelectionBox();
            if (selectedWeaponTags.Contains("Archgun"))
            {
                setMainLabels(2);
                comboBoxArchgunArcane.Visible = true;
            }
            else if (selectedWeaponTags.Contains("Amp"))
            {
                setMainLabels(3);
                comboBoxArchgunArcane.Visible = false;
                comboBoxArchgunArcane.SelectedIndex = 0;
            }
            else
            {
                setMainLabels(1);
                comboBoxArchgunArcane.Visible = false;
                comboBoxArchgunArcane.SelectedIndex = 0;
            }
            setHandlerPause(false);
            comboBoxFireMode.SelectedIndex = 0;

        }

        public void setMainLabels(int mode = 1)
        {
            if (mode == 1)
            {
                labelWeaponArcane.Text = "Weapon Arcane";
                labelMods.Text = "Weapon Mods";
                labelMiscEffects.Text = "Warframe Arcanes/Abilities/Misc Effects";
            }
            else if (mode == 2)
            {
                labelWeaponArcane.Text = "Archgun Arcanes";
                labelMods.Text = "Archgun Mods";
                labelMiscEffects.Text = "Warframe Arcanes/Abilities/Misc Effects";
            }
            else if (mode == 3)
            {
                labelWeaponArcane.Text = "Artifact Arcane";
                labelMods.Text = "Artifact Mods";
                labelMiscEffects.Text = "School/Misc Effects";
            }
        }

        public void updateWeaponStats()
        {
            WriteLineIfDebug("\nUpdating weapon stats for firemode " + selectedFiremode.name + "\n");
            selectedStats.Clear();
            foreach (ComboBox box in modBoxes)
            {
                if (box.SelectedIndex > 0)
                {
                    StatsData stats = (StatsData)box.SelectedItem;
                    selectedStats.Add(stats);
                    WriteLineIfDebug("    Selected stats added mod: " + stats.name, DebuggingMainWindow);
                }
            }

            foreach (ComboBox box in miscBoxes)
            {
                if (box.SelectedIndex > 0)
                {
                    StatsData stats = (StatsData)box.SelectedItem;
                    selectedStats.Add(stats);
                    WriteLineIfDebug("    Selected stats added misc: " + stats.name, DebuggingMainWindow);
                }
            }

            int enervateCeiling = 0;

            if (comboBoxWeaponArcane.SelectedIndex > 0)
            {
                StatsData stats = (StatsData)comboBoxWeaponArcane.SelectedItem;
                selectedStats.Add(stats);
                enervateCeiling = Methods.Calculation.StatMethods.identifyEnervate((StatsData)comboBoxWeaponArcane.SelectedItem);
                WriteLineIfDebug("    Selected stats added arcane: " + stats.name, DebuggingMainWindow);
            }

            if (selectedWeaponTags.Contains("Archgun") && comboBoxArchgunArcane.SelectedIndex > 0)
            {
                StatsData stats = (StatsData)comboBoxArchgunArcane.SelectedItem;
                selectedStats.Add(stats);
                WriteLineIfDebug("    Selected stats added arcane from archgun: " + stats.name, DebuggingMainWindow);
            }

            double summedDamage = 0;
            double summedDPSBurst = 0;
            double summedDPSSustained = 0;
            double totalFireTime = 0;

            if (selectedFiremode.id != "")
            {
                List<StatsData> stats = [selectedFiremode, .. selectedStats];

                selectedFiremodeWithAppliedStats = Methods.Calculation.StatMethods.sumStats(stats);

                if (selectedFiremodeWithAppliedStats.tags.Contains("Devouring_Attrition"))
                {
                    labelAverageCritical.Text = "Average DA/Crit Multiplier";
                }
                else
                {
                    labelAverageCritical.Text = "Average Critical Multiplier";
                }
                if (selectedFiremodeWithAppliedStats.tags.Contains("Semi_Auto_Fire"))
                {
                    labelFireRate.Text = "Fire Rate (Semi)";
                }
                else
                {
                    labelFireRate.Text = "Fire Rate";
                }

                double averageCritMult = Methods.Calculation.Weapon.calculateModAverageCritMultiplier(selectedFiremodeWithAppliedStats);
                double nonCritDamageMult = Methods.Calculation.Weapon.calculateModDamageMultiplier(selectedFiremodeWithAppliedStats);

                double directHitDamage = Methods.Calculation.Weapon.calculateModDamagePreCritPreMultishot(selectedFiremodeWithAppliedStats, true, true) * averageCritMult;
                labelDirectHitDamageValue.Text = directHitDamage.ToString("#,##0");
                double multishot = Methods.Calculation.Weapon.calculateModMultishot(selectedFiremodeWithAppliedStats);
                double Damage = directHitDamage * multishot;
                double DPSBurst = Methods.Calculation.Weapon.calculateModDPS(selectedFiremodeWithAppliedStats);
                double DPSSustained = Methods.Calculation.Weapon.calculateModDPS(selectedFiremodeWithAppliedStats, true);


                double statusChance = Methods.Calculation.Weapon.calculateModStatusChance(selectedFiremodeWithAppliedStats);
                double speed = Methods.Calculation.Weapon.calculateModSpeed(selectedFiremodeWithAppliedStats);

                double magazine = Methods.Calculation.Weapon.calculateModMagazine(selectedFiremodeWithAppliedStats);

                double effectiveStatusDamage = Methods.Calculation.Weapon.calculateEffectiveStatusDamage(selectedFiremodeWithAppliedStats);
                labelDirectHitStatusDamageValue.Text = Math.Round(effectiveStatusDamage, 2).ToString("#,##0");

                labelAverageCriticalValue.Text = Math.Round(averageCritMult, 2).ToString() + "x";
                labelCriticalChanceValue.Text = Math.Round(Methods.Calculation.Weapon.calculateModCritChance(selectedFiremodeWithAppliedStats), 2).ToString() + "%";
                labelCriticalDamageValue.Text = Math.Round(Methods.Calculation.Weapon.calculateModCritDamage(selectedFiremodeWithAppliedStats), 2).ToString() + "x";
                labelStatusProjectileValue.Text = Math.Round(Methods.Calculation.Weapon.calculateModStatusChance(selectedFiremodeWithAppliedStats), 2).ToString() + "%";
                labelFireRateValue.Text = Math.Round(speed, 2).ToString();
                if (magazine == 0)
                {
                    labelMagazineValue.Text = double.PositiveInfinity.ToString();
                }
                else
                {
                    labelMagazineValue.Text = Math.Round(magazine).ToString();
                }
                labelDirectHitsPerSecondValue.Text = Math.Round(speed * multishot, 2).ToString();

                double directHitStatusDPS = multishot * statusChance / 100 * speed * effectiveStatusDamage;
                labelDirectHitStatusDPSValue.Text = directHitStatusDPS.ToString("#,##0");
                labelDirectForcedStatusDPSValue.Text = (multishot * speed * effectiveStatusDamage).ToString("#,##0");

                labelMultishotValue.Text = Math.Round(multishot, 2).ToString();
                labelStatusPerSecondValue.Text = Math.Round(multishot * statusChance / 100 * speed, 2).ToString();

                double moddedSlashDamage = Methods.Calculation.Physical.getBaseAndModSlash(selectedFiremodeWithAppliedStats) * nonCritDamageMult * averageCritMult;
                double slashWeight = 1 / (directHitDamage / moddedSlashDamage) * 100;
                if (slashWeight > 0)
                {
                    labelSlashWeightValue.Text = Math.Round(slashWeight, 2).ToString() + "%";
                    labelSlashDPSValue.Text = ((slashWeight / 100 * directHitStatusDPS) * 0.35).ToString("#,##0");
                }
                else
                {
                    labelSlashWeightValue.Text = "N/A";
                    labelSlashDPSValue.Text = "N/A";
                }

                double moddedHeatDamage = Methods.Calculation.Elemental.getBaseAndModHeat(selectedFiremodeWithAppliedStats) * nonCritDamageMult * averageCritMult;
                double heatWeight = 1 / (directHitDamage / moddedHeatDamage) * 100;
                if (heatWeight > 0)
                {
                    labelHeatWeightDamageValue.Text = Math.Round(heatWeight, 2).ToString() + "% (" + (selectedFiremodeWithAppliedStats.modDoTHeat).ToString() + "%)";
                    labelHeatDPSValue.Text = (heatWeight / 100 * directHitStatusDPS * (selectedFiremodeWithAppliedStats.modDoTHeat / 100 + 1) * 0.5).ToString("#,##0");
                }
                else
                {
                    labelHeatWeightDamageValue.Text = "N/A";
                    labelHeatDPSValue.Text = "N/A";
                }

                double moddedToxinDamage = Methods.Calculation.Elemental.getBaseAndModToxin(selectedFiremodeWithAppliedStats) * nonCritDamageMult * averageCritMult;
                double toxinWeight = 1 / (directHitDamage / moddedToxinDamage) * 100;
                if (toxinWeight > 0)
                {
                    labelToxinWeightDamageValue.Text = Math.Round(toxinWeight, 2).ToString() + "% (" + (selectedFiremodeWithAppliedStats.modDoTToxin).ToString() + "%)";
                    labelToxinDPSValue.Text = (toxinWeight / 100 * directHitStatusDPS * (selectedFiremodeWithAppliedStats.modDoTToxin / 100 + 1) * 0.5).ToString("#,##0");
                }
                else
                {
                    labelToxinWeightDamageValue.Text = "N/A";
                    labelToxinDPSValue.Text = "N/A";
                }

                double moddedElectricDamage = Methods.Calculation.Elemental.getBaseAndModElectric(selectedFiremodeWithAppliedStats) * nonCritDamageMult * averageCritMult;
                double electricWeight = 1 / (directHitDamage / moddedElectricDamage) * 100;
                if (electricWeight > 0)
                {
                    labelElectricWeightDamageValue.Text = Math.Round(electricWeight, 2).ToString() + "% (" + (selectedFiremodeWithAppliedStats.modDoTElectric).ToString() + "%)";
                    labelElectricDPSValue.Text = (electricWeight / 100 * directHitStatusDPS * (selectedFiremodeWithAppliedStats.modDoTElectric / 100 + 1) * 0.5).ToString("#,##0");
                }
                else
                {
                    labelElectricWeightDamageValue.Text = "N/A";
                    labelElectricDPSValue.Text = "N/A";
                }

                if (selectedFiremodeWithAppliedStats.extraHit > 0)
                {
                    double extraHitDPS = speed * multishot * directHitDamage * selectedFiremodeWithAppliedStats.extraHit;
                    labelExtraHitDamageValue.Text = (directHitDamage * selectedFiremodeWithAppliedStats.extraHit).ToString("#,##0");
                    labelExtraHitDPSValue.Text = extraHitDPS.ToString("#,##0");
                    labelExtraHitStatusDPSValue.Text = (extraHitDPS * (selectedFiremodeWithAppliedStats.modDamageFaction / 100 + 1) * (selectedFiremodeWithAppliedStats.modStatusDamage / 100 + 1)).ToString("#,##0");
                }
                else
                {
                    labelExtraHitDamageValue.Text = "N/A";
                    labelExtraHitDPSValue.Text = "N/A";
                    labelExtraHitStatusDPSValue.Text = "N/A";
                }

                double fireTime = Methods.Calculation.Weapon.calculateModFireTime(selectedFiremodeWithAppliedStats);
                if (fireTime != double.PositiveInfinity)
                {
                    labelFireTimeValue.Text = Math.Round(fireTime, 2).ToString() + "s";
                }
                else
                {
                    labelFireTimeValue.Text = fireTime.ToString();
                }

                double reserveAmmo = Methods.Calculation.Weapon.calculateModReserveAmmo(selectedFiremodeWithAppliedStats);

                if (selectedFiremodeWithAppliedStats.tags.Contains("Multishot_Consumes_Reserve_Ammo"))
                {
                    reserveAmmo /= multishot;
                }

                if (reserveAmmo > 0 && fireTime != double.PositiveInfinity)
                {
                    totalFireTime = reserveAmmo / magazine * fireTime + fireTime;
                    labelTotalFireTimeValue.Text = Math.Round(totalFireTime, 1).ToString() + "s";
                }
                else if (selectedFiremodeWithAppliedStats.incarnon)
                {
                    totalFireTime = fireTime;
                    labelTotalFireTimeValue.Text = Math.Round(totalFireTime, 2).ToString() + "s";
                }
                else
                {
                    labelTotalFireTimeValue.Text = "N/A";
                }
                double reloadTime = Math.Round(Methods.Calculation.Weapon.calculateModReloadTime(selectedFiremodeWithAppliedStats), 2);
                if (reloadTime == 0)
                {
                    labelReloadValue.Text = "N/A";
                }
                else
                {
                    labelReloadValue.Text = reloadTime.ToString() + "s";
                }
                labelAmmoEfficiencyValue.Text = Math.Round(Methods.Calculation.Weapon.calculateModAmmoEfficiency(selectedFiremodeWithAppliedStats), 2).ToString() + "%";

                labelDamageValue.Text = Damage.ToString("#,##0");
                labelDPSBurstValue.Text = DPSBurst.ToString("#,##0");
                if (DPSBurst != DPSSustained)
                    labelDPSSustainedValue.Text = DPSSustained.ToString("#,##0");
                else
                    labelDPSSustainedValue.Text = "N/A";

                labelPunchthroughValue.Text = Math.Round(selectedFiremodeWithAppliedStats.punchthrough, 1).ToString();

                summedDamage = Damage;
                summedDPSBurst = DPSBurst;
                summedDPSSustained = DPSSustained;

                if (DebuggingMainWindow)
                {
                    WriteLineIfDebug("\nGenerated stats for " + selectedFiremode.name);
                    WriteLineIfDebug(StatDisplay.generateStatsDescription(selectedFiremodeWithAppliedStats));
                }
            }
            else
            {
                foreach (Label lbl in primaryValueLabels)
                {
                    lbl.Text = "N/A";
                }
                labelAverageCritical.Text = "Average Critical Multiplier";
                labelFireRate.Text = "Fire Rate";
            }
            if (selectedFiremodeRadial.id != "")
            {
                List<StatsData> stats = [selectedFiremodeRadial, .. selectedStats];
                bool overrideRadial = false;
                if (selectedFiremodeRadial.name.Contains("Radial"))
                {
                    overrideRadial = true;
                }
                selectedFiremodeRadialWithAppliedStats = Methods.Calculation.StatMethods.sumStats(stats, overrideRadial);


                double averageCritMult = Methods.Calculation.Weapon.calculateModAverageCritMultiplier(selectedFiremodeRadialWithAppliedStats);
                double nonCritDamageMult = Methods.Calculation.Weapon.calculateModDamageMultiplier(selectedFiremodeRadialWithAppliedStats);

                double hitDamage = Methods.Calculation.Weapon.calculateModDamagePreCritPreMultishot(selectedFiremodeRadialWithAppliedStats, true, true) * averageCritMult;

                double effectiveStatusDamage = Methods.Calculation.Weapon.calculateEffectiveStatusDamage(selectedFiremodeRadialWithAppliedStats);
                labelRadialStatusDamageValue.Text = Math.Round(effectiveStatusDamage, 2).ToString("#,##0");

                double multishot = Methods.Calculation.Weapon.calculateModMultishot(selectedFiremodeRadialWithAppliedStats);
                double statusChance = Methods.Calculation.Weapon.calculateModStatusChance(selectedFiremodeRadialWithAppliedStats);
                double speed = Methods.Calculation.Weapon.calculateModSpeed(selectedFiremodeRadialWithAppliedStats);

                double radialStatusDPS = multishot * statusChance / 100 * speed * effectiveStatusDamage;
                labelRadialStatusDPSValue.Text = radialStatusDPS.ToString("#,##0");
                labelRadialForcedStatusDPSValue.Text = (multishot * speed * effectiveStatusDamage).ToString("#,##0");


                double moddedSlashDamage = Methods.Calculation.Physical.getBaseAndModSlash(selectedFiremodeWithAppliedStats) * nonCritDamageMult * averageCritMult;
                double slashWeight = 1 / (hitDamage / moddedSlashDamage) * 100;
                if (slashWeight > 0)
                {
                    labelRadialSlashWeightValue.Text = Math.Round(slashWeight, 2).ToString() + "%";
                    labelRadialSlashDPSValue.Text = ((slashWeight / 100 * radialStatusDPS) * 0.35).ToString("#,##0");
                }
                else
                {
                    labelRadialSlashWeightValue.Text = "N/A";
                    labelRadialSlashDPSValue.Text = "N/A";
                }

                double moddedHeatDamage = Methods.Calculation.Elemental.getBaseAndModHeat(selectedFiremodeRadialWithAppliedStats) * nonCritDamageMult * averageCritMult;
                double heatWeight = 1 / (hitDamage / moddedHeatDamage) * 100;
                if (heatWeight > 0)
                {
                    labelRadialHeatWeightDamageValue.Text = Math.Round(heatWeight, 2).ToString() + "% (" + selectedFiremodeRadialWithAppliedStats.modHeat.ToString() + "%)";
                    labelRadialHeatDPSValue.Text = (heatWeight / 100 * radialStatusDPS * (selectedFiremodeRadialWithAppliedStats.modHeat / 100 + 1) * 0.5).ToString("#,##0");
                }
                else
                {
                    labelRadialHeatWeightDamageValue.Text = "N/A";
                    labelRadialHeatDPSValue.Text = "N/A";
                }

                double moddedToxinDamage = Methods.Calculation.Elemental.getBaseAndModToxin(selectedFiremodeRadialWithAppliedStats) * nonCritDamageMult * averageCritMult;
                double toxinWeight = 1 / (hitDamage / moddedToxinDamage) * 100;
                if (toxinWeight > 0)
                {
                    labelRadialToxinWeightDamageValue.Text = Math.Round(toxinWeight, 2).ToString() + "% (" + selectedFiremodeRadialWithAppliedStats.modToxin.ToString() + "%)";
                    labelRadialToxinDPSValue.Text = (toxinWeight / 100 * radialStatusDPS * (selectedFiremodeRadialWithAppliedStats.modToxin / 100 + 1) * 0.5).ToString("#,##0");
                }
                else
                {
                    labelRadialToxinWeightDamageValue.Text = "N/A";
                    labelRadialToxinDPSValue.Text = "N/A";
                }

                double moddedElectricDamage = Methods.Calculation.Elemental.getBaseAndModElectric(selectedFiremodeRadialWithAppliedStats) * nonCritDamageMult * averageCritMult;
                double electricWeight = 1 / (hitDamage / moddedElectricDamage) * 100;
                if (electricWeight > 0)
                {
                    labelRadialElectricWeightDamageValue.Text = Math.Round(electricWeight, 2).ToString() + "% (" + selectedFiremodeRadialWithAppliedStats.modElectric.ToString() + "%)";
                    labelRadialElectricDPSValue.Text = (electricWeight / 100 * radialStatusDPS * (selectedFiremodeRadialWithAppliedStats.modElectric / 100 + 1) * 0.5).ToString("#,##0");
                }
                else
                {
                    labelRadialElectricWeightDamageValue.Text = "N/A";
                    labelRadialElectricDPSValue.Text = "N/A";
                }

                double DPSBurst = Methods.Calculation.Weapon.calculateModDPS(selectedFiremodeRadialWithAppliedStats);
                double DPSSustained = Methods.Calculation.Weapon.calculateModDPS(selectedFiremodeRadialWithAppliedStats, true);

                labelRadialStatusPerSecondValue.Text = Math.Round(multishot * statusChance / 100 * speed, 2).ToString();
                labelRadialAverageCritMultValue.Text = Math.Round(Methods.Calculation.Weapon.calculateModAverageCritMultiplier(selectedFiremodeRadialWithAppliedStats), 2).ToString() + "x";
                labelRadialCriticalChanceValue.Text = Math.Round(Methods.Calculation.Weapon.calculateModCritChance(selectedFiremodeRadialWithAppliedStats), 2).ToString() + "%";
                labelRadialCriticalMultiplierValue.Text = Math.Round(Methods.Calculation.Weapon.calculateModCritDamage(selectedFiremodeRadialWithAppliedStats), 2).ToString() + "x";
                labelRadialStatusValue.Text = Math.Round(Methods.Calculation.Weapon.calculateModStatusChance(selectedFiremodeRadialWithAppliedStats), 2).ToString() + "%";
                labelRadialDamageValue.Text = Math.Round(Methods.Calculation.Weapon.calculateModDamagePreCritPreMultishot(selectedFiremodeRadialWithAppliedStats) * Methods.Calculation.Weapon.calculateModAverageCritMultiplier(selectedFiremodeRadialWithAppliedStats) * Methods.Calculation.Weapon.calculateModMultishot(selectedFiremodeRadialWithAppliedStats), 2).ToString("#,##0");

                labelRadialDPSBurstValue.Text = DPSBurst.ToString("#,##0");

                if (DPSBurst != DPSSustained)
                    labelRadialDPSSustainedValue.Text = DPSSustained.ToString("#,##0");
                else
                    labelRadialDPSSustainedValue.Text = "N/A";

                if (selectedFiremodeRadialWithAppliedStats.extraHit > 0)
                {
                    double extraHitDPS = speed * multishot * hitDamage * selectedFiremodeRadialWithAppliedStats.extraHit;
                    labelRadialExtraHitDPSValue.Text = extraHitDPS.ToString("#,##0");
                    labelRadialExtraHitStatusDPSValue.Text = (extraHitDPS * (selectedFiremodeRadialWithAppliedStats.modDamageFaction / 100 + 1) * (selectedFiremodeRadialWithAppliedStats.modStatusDamage / 100 + 1)).ToString("#,##0");
                }
                else
                {
                    labelRadialExtraHitDPSValue.Text = "N/A";
                    labelRadialExtraHitStatusDPSValue.Text = "N/A";
                }

                summedDamage += Methods.Calculation.Weapon.calculateModDamagePreCritPreMultishot(selectedFiremodeRadialWithAppliedStats) * Methods.Calculation.Weapon.calculateModAverageCritMultiplier(selectedFiremodeRadialWithAppliedStats) * Methods.Calculation.Weapon.calculateModMultishot(selectedFiremodeRadialWithAppliedStats);
                summedDPSBurst += DPSBurst;
                summedDPSSustained += DPSSustained;

                labelSummedDamageValue.Text = summedDamage.ToString("#,##0");
                labelSummedDPSBurstValue.Text = summedDPSBurst.ToString("#,##0");
                if (summedDPSBurst != summedDPSSustained)
                    labelSummedDPSSustainedValue.Text = summedDPSSustained.ToString("#,##0");
                else
                    labelSummedDPSSustainedValue.Text = "N/A";

                if (DebuggingMainWindow)
                {
                    WriteLineIfDebug("\nGenerated stats for radial " + selectedFiremodeRadial.name);
                    WriteLineIfDebug(StatDisplay.generateStatsDescription(selectedFiremodeRadialWithAppliedStats));
                }
            }
            else
            {
                foreach (Label lbl in radialValueLabels)
                {
                    lbl.Text = "N/A";
                }
            }
            if (totalFireTime > 0)
            {
                labelTotalDamageValue.Text = (totalFireTime * summedDPSBurst).ToString("#,##0");
            }
            else
            {
                labelTotalDamageValue.Text = "N/A";
            }
            WriteLineIfDebug("Finished updating weapon stats\n");
        }

        #region Validation

        public bool hasTag(StatsData stat)
        {
            if (selectedWeaponTags.Contains("None"))
            {
                return false;
            }
            bool weaponTagMatch = false;

            if (stat.tags.Contains("-Any") == false && selectedWeaponTags.Contains("-Any") == false)
            {
                if (stat.tags.Contains("Any") || selectedWeaponTags.Contains("Any"))
                {
                    weaponTagMatch = true;
                }
            }

            string[] statTags = stat.tags.Split(' ');

            foreach (string tag in statTags)
            {
                if (tag.StartsWith("WeaponName_"))
                {
                    string name = tag.Replace("WeaponName_", "").Replace("_", " ");
                    if (currentWeapon.name.StartsWith(name))
                    {
                        weaponTagMatch = true;
                    }
                }
                foreach (string weaponTag in selectedWeaponTags)
                {
                    if (weaponTag.StartsWith("-"))
                    {
                        if (weaponTag.Substring(1) == tag)
                        {
                            weaponTagMatch = false;
                            break;
                        }
                    }
                    if (tag.StartsWith("-"))
                    {
                        if (tag.Substring(1) == weaponTag)
                        {
                            weaponTagMatch = false;
                            break;
                        }
                    }
                    if (tag == weaponTag)
                    {
                        weaponTagMatch = true;
                    }
                }
            }

            return weaponTagMatch;
        }

        public void loadValidIDs()
        {
            WriteLineIfDebug("Loading valid IDs for weapon with tags: " + string.Join(", ", selectedWeaponTags), DebuggingMainWindow);
            validModIDs.Clear();
            validArcaneIDs.Clear();
            validMiscIDs.Clear();
            foreach (StatsData stat in CommonVars.modStats.Values)
            {
                if (hasTag(stat))
                    validModIDs.Add(stat.id);
            }
            foreach (StatsData stat in CommonVars.arcaneStats.Values)
            {
                if (hasTag(stat))
                    validArcaneIDs.Add(stat.id);
            }
            foreach (StatsData stat in CommonVars.miscStats.Values)
            {
                if (hasTag(stat))
                    validMiscIDs.Add(stat.id);
            }
        }

        #endregion

        #region SelectionBoxEffects

        public void loadArcanesToSelectionBox()
        {
            if (selectedWeaponTags.Contains("Archgun"))
            {
                loadArchgunArcanesToBoxes();
                return;
            }
            WriteLineIfDebug("\nLoading valid arcanes\n", DebuggingMainWindow);


            string statID = "";
            if (boxSelectedEffectsIDs.ContainsKey(comboBoxWeaponArcane))
            {
                statID = boxSelectedEffectsIDs[comboBoxWeaponArcane];
            }
            comboBoxWeaponArcane.Items.Clear();
            comboBoxWeaponArcane.Items.Add("None");
            comboBoxArchgunArcane.Items.Clear();
            comboBoxArchgunArcane.Items.Add("None");

            comboBoxArchgunArcane.Visible = false;
            comboBoxArchgunArcane.SelectedIndex = 0;

            foreach (string id in validArcaneIDs)
            {
                comboBoxWeaponArcane.Items.Add(arcaneStats[id]);
            }
            if (boxSelectedEffectsIDs.ContainsKey(comboBoxWeaponArcane) && validArcaneIDs.Contains(statID))
            {
                int index = validArcaneIDs.IndexOf(statID) + 1;
                comboBoxWeaponArcane.SelectedIndex = index;
            }
            else
            {
                WriteLineIfDebug("    No previous arcane selected, defaulting to None");
                comboBoxWeaponArcane.SelectedIndex = 0;
            }
        }

        public void loadArchgunArcanesToBoxes()
        {
            WriteLineIfDebug("\nLoading archgun arcanes\n", DebuggingMainWindow);
            List<ComboBox> arcaneBoxes = new();
            arcaneBoxes.Add(comboBoxWeaponArcane);
            arcaneBoxes.Add(comboBoxArchgunArcane);
            comboBoxArchgunArcane.Visible = true;

            comboBoxWeaponArcane.Items.Clear();
            comboBoxWeaponArcane.Items.Add("None");
            comboBoxArchgunArcane.Items.Clear();
            comboBoxArchgunArcane.Items.Add("None");

            foreach (StatsData stat in CommonVars.arcaneStats.Values)
            {
                if (stat.tags.Contains("Any") || stat.tags.Contains("Archgun"))
                {
                    comboBoxArchgunArcane.Items.Add(stat);
                    comboBoxWeaponArcane.Items.Add(stat);
                }
                if (stat.tags.Contains("Rifle") || stat.tags.Contains("Primary"))
                {
                    comboBoxArchgunArcane.Items.Add(stat);
                }
                if (stat.tags.Contains("Pistol") || stat.tags.Contains("Secondary"))
                {
                    comboBoxWeaponArcane.Items.Add(stat);
                }
            }

            foreach (ComboBox box in arcaneBoxes)
            {

                if (boxSelectedEffectsIDs.ContainsKey(box) && box.Items.Contains(arcaneStats[boxSelectedEffectsIDs[box]]))
                {
                    box.SelectedItem = arcaneStats[boxSelectedEffectsIDs[box]];
                }
                else
                {
                    box.SelectedIndex = 0;
                }
            }
        }

        public void loadModsToSelectionBox()
        {
            WriteLineIfDebug("\nLoading valid mods\n", DebuggingMainWindow);
            foreach (ComboBox box in modBoxes)
            {
                box.Items.Clear();
                box.Items.Add("None");
            }

            foreach (string id in validModIDs)
            {
                foreach (ComboBox box in modBoxes)
                {
                    box.Items.Add(modStats[id]);

                }
            }

            setHandlerPause(true);

            foreach (ComboBox box in modBoxes)
            {
                if (boxSelectedEffectsIDs.ContainsKey(box) && box.Items.Contains(modStats[boxSelectedEffectsIDs[box]]))
                {
                    box.SelectedItem = modStats[boxSelectedEffectsIDs[box]];
                }
                else
                {
                    box.SelectedIndex = 0;
                }
            }
            setHandlerPause(false);
        }

        public void loadMiscsToSelectionBox()
        {
            WriteLineIfDebug("\nLoading valid misc effects\n", DebuggingMainWindow);
            foreach (ComboBox box in miscBoxes)
            {
                box.Items.Clear();
                box.Items.Add("None");
            }

            foreach (string id in validMiscIDs)
            {
                foreach (ComboBox box in miscBoxes)
                {
                    box.Items.Add(miscStats[id]);
                }
            }

            setHandlerPause(true);

            foreach (ComboBox box in miscBoxes)
            {
                if (boxSelectedEffectsIDs.ContainsKey(box) && box.Items.Contains(miscStats[boxSelectedEffectsIDs[box]]))
                {
                    box.SelectedItem = miscStats[boxSelectedEffectsIDs[box]];
                }
                else
                {
                    box.SelectedIndex = 0;
                }
            }
            setHandlerPause(false);
        }

        public void stashBoxEffects()
        {
            boxSelectedEffectsIDs.Clear();
            foreach (ComboBox box in modBoxes)
            {
                if (box.SelectedIndex > 0)
                {
                    boxSelectedEffectsIDs.Add(box, ((StatsData)box.SelectedItem).id);
                }
                else
                {
                    boxSelectedEffectsIDs.Remove(box);
                }
            }
            foreach (ComboBox box in miscBoxes)
            {
                if (box.SelectedIndex > 0)
                {
                    boxSelectedEffectsIDs.Add(box, ((StatsData)box.SelectedItem).id);
                }
                else
                {
                    boxSelectedEffectsIDs.Remove(box);
                }
            }
            if (comboBoxWeaponArcane.SelectedIndex > 0)
            {
                boxSelectedEffectsIDs.Add(comboBoxWeaponArcane, ((StatsData)comboBoxWeaponArcane.SelectedItem).id);
            }
            else
            {
                boxSelectedEffectsIDs.Remove(comboBoxWeaponArcane);
            }
            if (comboBoxArchgunArcane.SelectedIndex > 0)
            {
                boxSelectedEffectsIDs.Add(comboBoxArchgunArcane, ((StatsData)comboBoxArchgunArcane.SelectedItem).id);
            }
            else
            {
                boxSelectedEffectsIDs.Remove(comboBoxArchgunArcane);
            }
        }

        public void restoreFromStash()
        {
            foreach (ComboBox box in modBoxes)
            {
                if (!boxSelectedEffectsIDs.ContainsKey(box))
                {
                    box.SelectedIndex = 0;
                    continue;
                }
                StatsData stat = modStats[boxSelectedEffectsIDs[box]];
                if (validModIDs.Contains(stat.id))
                {
                    box.SelectedItem = stat;
                }
            }
            if (boxSelectedEffectsIDs.ContainsKey(comboBoxWeaponArcane))
            {
                StatsData stat = arcaneStats[boxSelectedEffectsIDs[comboBoxWeaponArcane]];
                if (validArcaneIDs.Contains(stat.id))
                {
                    comboBoxWeaponArcane.SelectedItem = stat;
                }
            }
            else
            {
                comboBoxWeaponArcane.SelectedIndex = 0;
            }
        }

        #endregion

        #region Load/Save

        public void saveSelectedToFile(string path = "lastbuild.cfg")
        {
            if (currentWeapon.id == "")
            {
                return;
            }
            string s = "";
            s += "weapon=" + currentWeapon.id + "\n";
            if (comboBoxWeaponArcane.SelectedIndex > 0)
            {
                string statID = ((StatsData)comboBoxWeaponArcane.SelectedItem).id;
                s += "arcane=" + statID + "\n";
            }
            else
            {
                s += "arcane=\n";
            }

            if (selectedWeaponTags.Contains("Archgun") && comboBoxArchgunArcane.SelectedIndex > 0)
            {
                StatsData stat = (StatsData)comboBoxArchgunArcane.SelectedItem;

                string statID = stat.id;

                s += "archgunarcane=" + statID + "\n";
            }
            else if (selectedWeaponTags.Contains("Archgun"))
            {
                s += "archgunarcane=\n";
            }

            s += "mods=";
            foreach (ComboBox box in modBoxes)
            {
                if (box.SelectedIndex > 0)
                {
                    int idIndex = box.SelectedIndex - 1;
                    string statID = validModIDs[idIndex];
                    s += statID + ":";
                }
                else
                {
                    s += ":";
                }
            }
            s += "\n";
            s += "misc=";
            foreach (ComboBox box in miscBoxes)
            {
                if (box.SelectedIndex > 0)
                {
                    int idIndex = box.SelectedIndex - 1;
                    string statID = validMiscIDs[idIndex];
                    s += statID + ":";
                }
                else
                {
                    s += ":";
                }
            }
            File.WriteAllText(path, s);
            WriteLineIfDebug("Saved build to " + path);
        }
        public void loadSelectedFromFile(string path = "lastbuild.cfg")
        {
            if (!File.Exists(path))
            {
                return;
            }
            WriteLineIfDebug("Loading build from " + path);
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] parts = line.Split('=');
                if (parts.Length != 2)
                    continue;
                string key = parts[0];
                string value = parts[1];
                if (key == "weapon")
                {
                    if (CommonVars.weaponStats.ContainsKey(value))
                    {
                        loadWeapon(CommonVars.weaponStats[value]);
                        setHandlerPause(true);
                        if (selectedWeaponTags.Contains("Archgun"))
                        {
                            comboBoxArchgunArcane.SelectedIndex = 0;
                        }
                        comboBoxWeaponArcane.SelectedIndex = 0;
                        foreach (ComboBox box in modBoxes)
                        {
                            box.SelectedIndex = 0;
                        }
                        foreach (ComboBox box in miscBoxes)
                        {
                            box.SelectedIndex = 0;
                        }
                    }
                    else
                    {
                        WriteLineIfDebug("Weapon ID in save file not found: " + value);
                        return;
                    }
                }
                else if (key == "arcane")
                {
                    if (value != "" && CommonVars.arcaneStats.ContainsKey(value) && comboBoxWeaponArcane.Items.Contains(arcaneStats[value]))
                    {
                        WriteLineIfDebug("Setting arcane to " + value);
                        StatsData stat = CommonVars.arcaneStats[value];
                        comboBoxWeaponArcane.SelectedItem = stat;
                    }
                    else
                    {
                        WriteLineIfDebug("Arcane ID in file not found or not valid for weapon: " + value);
                    }
                }
                else if (key == "archgunarcane")
                {
                    if (value != "" && CommonVars.arcaneStats.ContainsKey(value) && selectedWeaponTags.Contains("Archgun"))
                    {
                        WriteLineIfDebug("Setting archgun arcane to " + value);
                        StatsData stat = CommonVars.arcaneStats[value];
                        comboBoxArchgunArcane.SelectedItem = stat;
                    }
                    else if (value != "" && selectedWeaponTags.Contains("Archgun"))
                    {
                        WriteLineIfDebug("Archgun Arcane ID in file not found or not valid for weapon: " + value);
                    }
                }
                else if (key == "mods")
                {
                    string[] modIDs = value.Split(':');
                    for (int i = 0; i < modIDs.Length && i < modBoxes.Count; i++)
                    {
                        string modID = modIDs[i];
                        if (CommonVars.modStats.ContainsKey(modID))
                        {
                            WriteLineIfDebug("Setting mod box " + (i + 1) + " to " + modID);
                            int index = validModIDs.IndexOf(modID) + 1;
                            modBoxes[i].SelectedIndex = index;
                        }
                        else if (modID.Length > 2)
                        {
                            WriteLineIfDebug("Mod ID " + modID + " for slot " + (i + 1) + " not found.");
                        }
                    }
                }
                else if (key == "misc")
                {
                    string[] miscIDs = value.Split(':');
                    for (int i = 0; i < miscIDs.Length && i < miscBoxes.Count; i++)
                    {
                        string miscID = miscIDs[i];
                        if (CommonVars.miscStats.ContainsKey(miscID))
                        {
                            WriteLineIfDebug("Setting misc box " + (i + 1) + " to " + miscID);
                            int index = validMiscIDs.IndexOf(miscID) + 1;
                            miscBoxes[i].SelectedIndex = index;
                        }
                        else if (miscID.Length > 2)
                        {
                            WriteLineIfDebug("miscID " + miscID + " for slot " + (i + 1) + " not found.");
                        }
                    }
                }
            }
            setHandlerPause(false);
            updateWeaponStats();
            WriteLineIfDebug("Loaded build from " + path);
        }

        #endregion

        public void setHandlerPause(bool pause)
        {
            if (!pause && pauseHandler)
            {
                WriteLineIfDebug("Resumed weapon updates.");
            }
            pauseHandler = pause;
            if (pauseHandler)
            {
                WriteLineIfDebug("Paused weapon updates.");
            }
        }
        private void MainWindow_Load(object sender, EventArgs e)
        {
            Text = Settings.Default.ToolName + " " + Settings.Default.Version;

            if (Settings.Default.SavedPosition != new Point(1, 1))
                this.Location = Settings.Default.SavedPosition; WriteLineIfDebug("    Set position to " + this.Location);
            if (Settings.Default.SavedSize != new Size(1, 1))
                this.Size = Settings.Default.SavedSize; WriteLineIfDebug("    Set size to " + this.Size);

            comboBoxFireMode.Width = tableLayoutPanel1.Width;

            modBoxes.Add(comboBoxMod1);
            modBoxes.Add(comboBoxMod2);
            modBoxes.Add(comboBoxMod3);
            modBoxes.Add(comboBoxMod4);
            modBoxes.Add(comboBoxMod5);
            modBoxes.Add(comboBoxMod6);
            modBoxes.Add(comboBoxMod7);
            modBoxes.Add(comboBoxMod8);

            miscBoxes.Add(comboBoxMiscEffect1);
            miscBoxes.Add(comboBoxMiscEffect2);
            miscBoxes.Add(comboBoxMiscEffect3);
            miscBoxes.Add(comboBoxMiscEffect4);
            miscBoxes.Add(comboBoxMiscEffect5);
            miscBoxes.Add(comboBoxMiscEffect6);
            miscBoxes.Add(comboBoxMiscEffect7);
            miscBoxes.Add(comboBoxMiscEffect8);
            miscBoxes.Add(comboBoxMiscEffect9);
            miscBoxes.Add(comboBoxMiscEffect10);
            miscBoxes.Add(comboBoxMiscEffect11);
            miscBoxes.Add(comboBoxMiscEffect12);

            primaryValueLabels.Add(labelDamageValue);
            primaryValueLabels.Add(labelFireRateValue);
            primaryValueLabels.Add(labelMagazineValue);
            primaryValueLabels.Add(labelReloadValue);
            primaryValueLabels.Add(labelAmmoEfficiencyValue);
            primaryValueLabels.Add(labelMultishotValue);
            primaryValueLabels.Add(labelAverageCriticalValue);
            primaryValueLabels.Add(labelCriticalChanceValue);
            primaryValueLabels.Add(labelCriticalDamageValue);
            primaryValueLabels.Add(labelStatusProjectileValue);
            primaryValueLabels.Add(labelStatusPerSecondValue);
            primaryValueLabels.Add(labelDPSBurstValue);
            primaryValueLabels.Add(labelDPSSustainedValue);
            primaryValueLabels.Add(labelFireTimeValue);

            primaryValueLabels.Add(labelTotalFireTimeValue);
            primaryValueLabels.Add(labelPunchthroughValue);
            primaryValueLabels.Add(labelDirectHitStatusDamageValue);
            primaryValueLabels.Add(labelDirectHitStatusDPSValue);
            primaryValueLabels.Add(labelTotalDamageValue);
            primaryValueLabels.Add(labelDirectHitsPerSecondValue);
            primaryValueLabels.Add(labelDirectHitDamageValue);
            primaryValueLabels.Add(labelExtraHitDamageValue);
            primaryValueLabels.Add(labelExtraHitDPSValue);
            primaryValueLabels.Add(labelExtraHitStatusDPSValue);


            primaryValueLabels.Add(labelSlashWeightValue);
            primaryValueLabels.Add(labelSlashDPSValue);

            primaryValueLabels.Add(labelHeatWeightDamageValue);
            primaryValueLabels.Add(labelHeatDPSValue);

            primaryValueLabels.Add(labelToxinWeightDamageValue);
            primaryValueLabels.Add(labelToxinDPSValue);

            primaryValueLabels.Add(labelElectricWeightDamageValue);
            primaryValueLabels.Add(labelElectricDPSValue);

            primaryValueLabels.Add(labelDirectHitStatusDamageValue);
            primaryValueLabels.Add(labelDirectHitStatusDPSValue);
            primaryValueLabels.Add(labelDirectForcedStatusDPSValue);

            radialValueLabels.Add(labelRadialAverageCritMultValue);
            radialValueLabels.Add(labelRadialCriticalChanceValue);
            radialValueLabels.Add(labelRadialCriticalMultiplierValue);
            radialValueLabels.Add(labelRadialDPSBurstValue);
            radialValueLabels.Add(labelRadialDPSSustainedValue);
            radialValueLabels.Add(labelRadialStatusPerSecondValue);
            radialValueLabels.Add(labelRadialStatusValue);
            radialValueLabels.Add(labelRadialDamageValue);
            radialValueLabels.Add(labelSummedDamageValue);
            radialValueLabels.Add(labelSummedDPSBurstValue);
            radialValueLabels.Add(labelSummedDPSSustainedValue);

            radialValueLabels.Add(labelRadialSlashWeightValue);
            radialValueLabels.Add(labelRadialSlashDPSValue);

            radialValueLabels.Add(labelRadialHeatWeightDamageValue);
            radialValueLabels.Add(labelRadialHeatDPSValue);

            radialValueLabels.Add(labelRadialToxinWeightDamageValue);
            radialValueLabels.Add(labelRadialToxinDPSValue);

            radialValueLabels.Add(labelRadialElectricWeightDamageValue);
            radialValueLabels.Add(labelRadialElectricDPSValue);

            radialValueLabels.Add(labelRadialStatusDamageValue);
            radialValueLabels.Add(labelRadialStatusDPSValue);
            radialValueLabels.Add(labelRadialForcedStatusDPSValue);

            radialValueLabels.Add(labelRadialExtraHitDPSValue);
            radialValueLabels.Add(labelRadialExtraHitStatusDPSValue);
            if (File.Exists("lastbuild.cfg"))
            {
                WriteLineIfDebug("Loading last session from file");
                loadSelectedFromFile();
            }
            else
            {
                loadWeapon(new WeaponData());
            }

            Padding newMargin = tableLayoutPanel1.Margin;
            newMargin.Bottom = tableLayoutPanel1.Location.X;
            newMargin.Right = tableLayoutPanel1.Location.X;
            tableLayoutPanel1.Margin = newMargin;
            tableLayoutPanel2.Margin = newMargin;

            tableLayoutPanel2.Location = new Point(tableLayoutPanel1.Size.Width + tableLayoutPanel1.Margin.Right * 2,comboBoxFireMode.Location.Y);

            tabControlMiscStats.Location = new Point(tableLayoutPanel2.Location.X + 1, tableLayoutPanel1.Location.Y + tableLayoutPanel1.Height - tabControlMiscStats.Height + (tabControlMiscStats.Height / 151 * 4));

        }

        private void MainWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            Settings.Default.SavedPosition = this.Location;
            Settings.Default.SavedSize = this.Size;
            Settings.Default.Save();
            saveSelectedToFile();
        }

        #region Selection Box Events

        private void comboBoxMod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (pauseHandler)
                return;
            if ((ComboBox)sender != null && ((ComboBox)sender).DroppedDown)
            {
                comboBoxTooltipShow_Event(sender, e);
            }
            updateWeaponStats();
        }
        private void comboBoxMisc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (pauseHandler)
                return;
            if ((ComboBox)sender != null && ((ComboBox)sender).DroppedDown)
            {
                comboBoxTooltipShow_Event(sender, e);
            }
            updateWeaponStats();
        }

        private void comboBoxWeaponArcane_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (pauseHandler)
                return;
            if ((ComboBox)sender != null && ((ComboBox)sender).DroppedDown)
            {
                comboBoxTooltipShow_Event(sender, e);
            }
            updateWeaponStats();
        }

        private void comboBoxFireMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedFiremode = currentWeapon.fireModes[comboBoxFireMode.SelectedIndex];
            WriteLineIfDebug("Selected fire mode: " + selectedFiremode.id + " : " + selectedFiremode.name);
            if (currentWeapon.fireModesRadials.ContainsKey(selectedFiremode.id))
            {
                selectedFiremodeRadial = currentWeapon.fireModesRadials[selectedFiremode.id];
            }
            else
            {
                selectedFiremodeRadial = new StatsData();
            }
            if (comboBoxFireMode.DroppedDown)
            {
                comboBoxFireModeTooltipShow_Event(sender, e);
            }

            if (pauseHandler)
                return;
            updateWeaponStats();
        }


        private void comboBoxTooltipShow_Event(object sender, EventArgs e)
        {
            ComboBox box = (ComboBox)sender;
            Point p = box.Location;
            p.X += box.Width;
            p.X += 10 * this.DeviceDpi / 100;
            p.Y += box.Height / 2;
            p.X += tableLayoutPanel2.Location.X;
            p.Y += tableLayoutPanel2.Location.Y;
            p.Y += toolStrip1.Height;
            if (box.SelectedItem is StatsData)
            {
                int enervate = Methods.Calculation.StatMethods.identifyEnervate((StatsData)box.SelectedItem);
                if (box == comboBoxWeaponArcane && enervate > 0)
                {
                    toolTipEffectInfo.Show(StatDisplay.generateStatsDescription((StatsData)box.SelectedItem, Methods.Calculation.StatMethods.sumStats([selectedFiremode, .. selectedStats])), this, p);
                    return;
                }
                toolTipEffectInfo.Show(StatDisplay.generateStatsDescription((StatsData)box.SelectedItem), this, p);
            }
            else
            {
                toolTipEffectInfo.Hide(this);
            }
        }

        private void comboBoxFireModeTooltipShow_Event(object sender, EventArgs e)
        {
            ComboBox box = (ComboBox)sender;
            Point p = box.Location;
            p.X += box.Width;
            p.X += 10 * this.DeviceDpi / 100;
            p.Y += box.Height / 2;
            p.Y += toolStrip1.Height;

            if (box.SelectedItem is StatsData)
            {
                string tooltip = Methods.StatDisplay.generateStatsDescription((StatsData)box.SelectedItem);
                if (selectedFiremodeRadial.id != "")
                {
                    tooltip += "\nRadial:\n";
                    tooltip += Methods.StatDisplay.generateStatsDescription(selectedFiremodeRadial);
                }

                toolTipEffectInfo.Show(tooltip, this, p);
            }
            else
            {
                toolTipEffectInfo.Hide(this);
            }
        }

        private void comboBoxTooltipHide_Event(object sender, EventArgs e)
        {
            toolTipEffectInfo.Hide(this);
        }

        private void comboBoxModDropDownClose_Event(object sender, EventArgs e)
        {
            List<StatsData> list = new List<StatsData>();
            foreach (ComboBox box in modBoxes)
            {
                if (box.SelectedIndex > 0)
                {
                    if (list.Contains((StatsData)box.SelectedItem))
                    {
                        MessageBox.Show("A duplicate mod has been selected. Ensure this is not in error.", ToolName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    }
                    list.Add((StatsData)box.SelectedItem);
                }
            }
            comboBoxTooltipHide_Event(sender, e);
        }

        #endregion


        #region Toolstrip Events
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory, "Builds"));
            if (currentWeapon.id == "")
                return;
            if (lastBuildDirectory != "")
            {
                saveFileDialog1.InitialDirectory = lastBuildDirectory;
            }
            else
            {
                saveFileDialog1.InitialDirectory = Path.Combine(Environment.CurrentDirectory, "Builds");
            }


            if (currentWeapon.id == lastSavedWeaponID)
            {
                saveFileDialog1.FileName = lastSavedBuildName;
            }
            else
            {
                saveFileDialog1.FileName = currentWeapon.name + " build.cfg";
            }



            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (!saveFileDialog1.FileName.EndsWith(".cfg"))
                    saveFileDialog1.FileName += ".cfg";

                lastSavedWeaponID = currentWeapon.id;
                lastSavedBuildName = Path.GetFileName(saveFileDialog1.FileName);
                lastBuildDirectory = Directory.GetParent(saveFileDialog1.FileName).FullName;
                saveSelectedToFile(saveFileDialog1.FileName);
            }
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory, "Builds"));

            if (lastBuildDirectory != "")
            {
                openFileDialog1.InitialDirectory = lastBuildDirectory;
            }
            else
            {
                openFileDialog1.InitialDirectory = Path.Combine(Environment.CurrentDirectory, "Builds");
            }
            openFileDialog1.FileName = "";
            if (openFileDialog1.ShowDialog() == DialogResult.OK && openFileDialog1.FileName != "")
            {
                loadSelectedFromFile(openFileDialog1.FileName);
                lastSavedBuildName = Path.GetFileName(openFileDialog1.FileName);
                lastBuildDirectory = Directory.GetParent(openFileDialog1.FileName).FullName;
                lastSavedWeaponID = currentWeapon.id;
            }
        }

        private void createFireModeOrBuffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stashBoxEffects();

            FormStatEditor form = new FormStatEditor();
            form.ShowDialog();

            LoadAndSave.loadFireModeFiles();
            LoadAndSave.loadModFiles();
            LoadAndSave.loadArcaneFiles();
            LoadAndSave.loadMiscFiles();
            LoadAndSave.loadWeaponFiles();
            if (currentWeapon.id != "")
            {
                loadWeapon(weaponStats[currentWeapon.id]);
            }
        }

        private void createRivenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stashBoxEffects();

            FormStatEditor form = new FormStatEditor();
            if (currentWeapon.name.EndsWith(" Incarnon") || currentWeapon.name.EndsWith(" Incarnon Multishot") || currentWeapon.name.EndsWith(" Incarnon Channel"))
            {
                form.setEffectName("Riven - " + currentWeapon.name.Replace(" Incarnon Multishot", "").Replace(" Incarnon Channel", "").Replace(" Incarnon", ""));
                form.setEffectTags("WeaponName_" + currentWeapon.name.Replace(" Incarnon Multishot", "").Replace(" Incarnon Channel", "").Replace(" Incarnon", "").Replace(" ", "_"));
            }
            else
            {
                form.setEffectName("Riven - " + currentWeapon.name);
                form.setEffectTags("WeaponName_" + currentWeapon.name.Replace(" Incarnon", "").Replace(" ", "_"));
            }
            form.ShowDialog();

            LoadAndSave.loadFireModeFiles();
            LoadAndSave.loadModFiles();
            LoadAndSave.loadArcaneFiles();
            LoadAndSave.loadMiscFiles();
            LoadAndSave.loadWeaponFiles();
            if (currentWeapon.id != "")
            {
                loadWeapon(weaponStats[currentWeapon.id]);
            }
        }

        private void createWeaponToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stashBoxEffects();

            FormWeaponEditor form = new FormWeaponEditor();
            form.ShowDialog();
            LoadAndSave.loadWeaponFiles();
            if (currentWeapon.id != "")
            {
                loadWeapon(weaponStats[currentWeapon.id]);
            }
        }

        private void toolStripButtonSelectWeapon_Click(object sender, EventArgs e)
        {
            stashBoxEffects();

            FormWeaponSelection form = new FormWeaponSelection();
            form.mainWindow = this;
            form.ShowDialog();
            loadWeapon(currentWeapon);
        }

        private void toolStripButtonInfo_Click(object sender, EventArgs e)
        {
            Info form = new Info();
            form.ShowDialog();
        }

        #endregion

    }
}
