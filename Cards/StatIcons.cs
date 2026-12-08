using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using APIPlugin;
using InscryptionAPI.Card;
using DiskCardGame;
using HarmonyLib;
using Pixelplacement;
using UnityEngine;

namespace MagnificusMod
{
    public static class StatIcons
    {

        public class MoxPower : VariableStatBehaviour
        {
            public static SpecialTriggeredAbilityManager.FullSpecialTriggeredAbility FullSpecial;
            public static StatIconManager.FullStatIcon FullStatIcon;
            public static AbilityInfo ability;
            public override SpecialStatIcon IconType => FullStatIcon.Id;


            public override int[] GetStatValues()
            {
                List<CardSlot> source = base.PlayableCard.Slot.IsPlayerSlot ? Singleton<BoardManager>.Instance.PlayerSlotsCopy : Singleton<BoardManager>.Instance.OpponentSlotsCopy;
                int num = (from slot in source
                           where slot.Card != null
                           select slot).Count((CardSlot cardSlot) => cardSlot.Card.Info.HasTrait(Trait.Gem));
                int[] array = new int[2];
                array[0] = num;
                return array;
            }

            public static AbilityInfo MoxPowerBypass;

            public static StatIconManager.FullStatIcon InitStatIconAndAbility()
            {
                MoxPowerBypass = AbilityManager.New(Plugin.PluginGuid, "Mox Power", "The value represented with this sigil will be equal to the number of Mox Cards that the owner has on their side of the table.", typeof(MoxPower), Tools.getImage("mox empowered.png"))
                .SetDefaultPart1Ability()
                .SetIcon(Tools.getImage("mox empowered.png"));
                MoxPowerBypass.powerLevel = 10;
                MoxPower.ability = MoxPowerBypass;

                StatIconInfo info = ScriptableObject.CreateInstance<StatIconInfo>();
                info.appliesToAttack = true;
                info.appliesToHealth = false;
                info.rulebookName = "Mox Power";
                info.metaCategories = new List<AbilityMetaCategory> { AbilityMetaCategory.MagnificusRulebook };
                info.rulebookDescription =
                    "The value represented with this sigil will be equal to the number of Mox Cards that the owner has on their side of the table.";
                info.gbcDescription = MoxPowerBypass.ability.ToString();

                info.iconGraphic = Tools.getImage("mox empowered.png");
                info.pixelIconGraphic = Tools.getSprite("moxempowered_pixel.png");

                FullStatIcon = StatIconManager.Add(Plugin.PluginGuid, info, typeof(MoxPower));
                FullSpecial = SpecialTriggeredAbilityManager.Add(Plugin.PluginGuid, info.rulebookName, typeof(MoxPower));
                return FullStatIcon;
            }

            private static SpecialStatIcon specialStatIcon;
        }

        public class MoxHp : VariableStatBehaviour
        {
            public static AbilityInfo ability;

            public static SpecialTriggeredAbilityManager.FullSpecialTriggeredAbility FullSpecial;
            public static StatIconManager.FullStatIcon FullStatIcon;

            public override SpecialStatIcon IconType => FullStatIcon.Id;
            public override int[] GetStatValues()
            {
                List<CardSlot> source = base.PlayableCard.Slot.IsPlayerSlot ? Singleton<BoardManager>.Instance.PlayerSlotsCopy : Singleton<BoardManager>.Instance.OpponentSlotsCopy;
                int num = (from slot in source
                           where slot.Card != null
                           select slot).Count((CardSlot cardSlot) => cardSlot.Card.Info.HasTrait(Trait.Gem));
                int[] array = new int[2];
                array[1] = num;
                if (!Singleton<TurnManager>.Instance.GameIsOver() && !(Singleton<TurnManager>.Instance.Opponent.Queue.Exists((PlayableCard x) => x != null && x.Info.HasTrait(Trait.Gem)) && Singleton<TurnManager>.Instance.Opponent.Queue.Exists((PlayableCard x) => x != null && x == base.PlayableCard)) && num < 1 && base.PlayableCard.Health <= 0 || (base.PlayableCard.Health <= 0 && base.PlayableCard.MaxHealth > 0))
                {
                    if (!base.PlayableCard.Dead) Singleton<MagnificusGameFlowManager>.Instance.StartCoroutine(base.PlayableCard.Die(false));
                }
                else
                {
                    base.PlayableCard.renderInfo.healthTextColor = new Color(0f, 0.4844f, 0.6415f, 1f);
                }

                return array;
            }

            public static StatIconManager.FullStatIcon InitStatIconAndAbility()
            {


                AbilityInfo MoxHealthBypass = AbilityManager.New(Plugin.PluginGuid, "Mox Power", "The value represented with this sigil will be equal to the number of Mox Cards that the owner has on their side of the table.", typeof(MoxHp), Tools.getImage("mox empowered.png"))
                    .SetDefaultPart1Ability()
                    .SetIcon(Tools.getImage("mox empowered.png"));
                MoxHp.ability = MoxHealthBypass;

                StatIconInfo info = ScriptableObject.CreateInstance<StatIconInfo>();
                info.appliesToAttack = false;
                info.appliesToHealth = true;
                info.rulebookName = "Mox Health";
                info.metaCategories = new List<AbilityMetaCategory> { AbilityMetaCategory.MagnificusRulebook };
                info.rulebookDescription =
                    "The value represented with this sigil will be equal to the number of Mox Cards that the owner has on their side of the table.";
                info.gbcDescription = MoxPower.MoxPowerBypass.ability.ToString();

                info.iconGraphic = Tools.getImage("mox empowered.png");
                info.pixelIconGraphic = Tools.getSprite("moxempowered_pixel.png");

                FullStatIcon = StatIconManager.Add(Plugin.PluginGuid, info, typeof(MoxHp));
                FullSpecial = SpecialTriggeredAbilityManager.Add(Plugin.PluginGuid, info.rulebookName, typeof(MoxHp));
                return FullStatIcon;
            }

            private static SpecialStatIcon specialStatIcon;
        }

        public class KillSquid : VariableStatBehaviour
        {
            public static AbilityInfo ability;
            public static SpecialTriggeredAbilityManager.FullSpecialTriggeredAbility FullSpecial;
            public static StatIconManager.FullStatIcon FullStatIcon;

            public override SpecialStatIcon IconType => FullStatIcon.Id;

            public override int[] GetStatValues()
            {
                List<CardSlot> list = !base.PlayableCard.Slot.IsPlayerSlot ? Singleton<BoardManager>.Instance.PlayerSlotsCopy : Singleton<BoardManager>.Instance.OpponentSlotsCopy;
                int num = 0;
                foreach (CardSlot cardSlot in list)
                {
                    if (cardSlot.Card != null && cardSlot.Card != base.Card && cardSlot.Card.Info.specialAbilities != base.Card.Info.specialAbilities)
                    {
                        num += cardSlot.Card.Attack;
                    }
                }
                int[] array = new int[2];
                array[0] = num;
                return array;
            }

            public static StatIconManager.FullStatIcon InitStatIconAndAbility()
            {
                AbilityInfo KillSquide = AbilityManager.New(Plugin.PluginGuid, "Counter Power", "The value represented with this sigil will be equal the total amount of power on the opponents board.", typeof(KillSquid), Tools.getImage("killsquid_icon.png"))
                    .SetDefaultPart1Ability()
                    .SetIcon(Tools.getImage("killsquid_icon.png"));
                KillSquide.powerLevel = 10;
                KillSquid.ability = KillSquide;

                StatIconInfo info = ScriptableObject.CreateInstance<StatIconInfo>();
                info.appliesToAttack = true;
                info.appliesToHealth = false;
                info.rulebookName = "Counter Power";
                info.metaCategories = new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook };
                info.gbcDescription = KillSquide.ability.ToString();

                info.iconGraphic = Tools.getImage("killsquid_icon.png");

                FullStatIcon = StatIconManager.Add(Plugin.PluginGuid, info, typeof(KillSquid));
                FullSpecial = SpecialTriggeredAbilityManager.Add(Plugin.PluginGuid, info.rulebookName, typeof(KillSquid));
                return FullStatIcon;
            }

            private static SpecialStatIcon specialStatIcon;
        }

        public class SpellPower : VariableStatBehaviour
        {
            public static AbilityInfo ability;
            public static SpecialTriggeredAbilityManager.FullSpecialTriggeredAbility FullSpecial;
            public static StatIconManager.FullStatIcon FullStatIcon;

            public override SpecialStatIcon IconType => FullStatIcon.Id;

            public override int[] GetStatValues()
            {
                int[] array = new int[2];
		int maxSpells = SaveManager.saveFile.ascensionActive && Generation.challenges.Contains("SmallSpellbook") ? 2 : 4;
		int spellCount = RunState.Run.playerDeck.Cards.FindAll((CardInfo x) => x.HasTrait(Trait.EatsWarrens)).Count;
                array[0] = Convert.ToInt32(maxSpells - spellCount);
                return array;
            }

            public static StatIconManager.FullStatIcon InitStatIconAndAbility()
            {
                AbilityInfo SpellPowere = AbilityManager.New(Plugin.PluginGuid, "Spell Power", "The value represented with this sigil will be equal to the amount of empty slots in your spellbook.", typeof(SpellPower), Tools.getImage("spellpower.png"))
                .SetDefaultPart1Ability()
                .SetIcon(Tools.getImage("spellpower.png"));
                SpellPowere.powerLevel = 10;
                SpellPower.ability = SpellPowere;
                StatIconInfo info = ScriptableObject.CreateInstance<StatIconInfo>();
                info.appliesToAttack = true;
                info.appliesToHealth = false;
                info.rulebookName = "Spell Power";
                info.metaCategories = new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook };
                info.gbcDescription = SpellPowere.ability.ToString();

                info.iconGraphic = Tools.getImage("spellpower.png");

                FullStatIcon = StatIconManager.Add(Plugin.PluginGuid, info, typeof(SpellPower));
                FullSpecial = SpecialTriggeredAbilityManager.Add(Plugin.PluginGuid, info.rulebookName, typeof(SpellPower));

                return FullStatIcon;
            }

            private static SpecialStatIcon specialStatIcon;
        }

        public class CounterBatteryPower : VariableStatBehaviour
        {
            public static AbilityInfo ability;
            public static SpecialTriggeredAbilityManager.FullSpecialTriggeredAbility FullSpecial;
            public static StatIconManager.FullStatIcon FullStatIcon;

            public override SpecialStatIcon IconType => FullStatIcon.Id;

            public override int[] GetStatValues()
            { 
                int[] array = new int[2];
		bool isPlayer = base.PlayableCard.slot.IsPlayerSlot;
                int hp = isPlayer ? Singleton<MagnificusLifeManager>.Instance.playerLife : Singleton<MagnificusLifeManager>.Instance.opponentLife;
                array[0] = MagnificusMod.Plugin.lastHealth[isPlayer ? 0 : 1] - hp;
                return array;
            }

            public static StatIconManager.FullStatIcon InitStatIconAndAbility()
            {
                AbilityInfo BPowere = AbilityManager.New(Plugin.PluginGuid, "Retaliation Power", "The value represented with this sigil will be equal to the amount of damage taken by this card's owner last turn.", typeof(CounterBatteryPower), Tools.getImage("spellpower.png"))
                .SetDefaultPart1Ability()
                .SetIcon(Tools.getImage("batterypower.png"));
                BPowere.powerLevel = 10;
                CounterBatteryPower.ability = BPowere;

                StatIconInfo info = ScriptableObject.CreateInstance<StatIconInfo>();
                info.appliesToAttack = true;
                info.appliesToHealth = false;
                info.rulebookName = "Retaliation Power";
                info.metaCategories = new List<AbilityMetaCategory> { AbilityMetaCategory.Part1Rulebook };
                info.rulebookDescription =
                    "The value represented with this sigil will be equal to the amount of damage taken by this card's owner last turn.";
                info.gbcDescription = BPowere.ability.ToString();

                info.iconGraphic = Tools.getImage("batterypower.png");

                FullStatIcon = StatIconManager.Add(Plugin.PluginGuid, info, typeof(CounterBatteryPower));
                FullSpecial = SpecialTriggeredAbilityManager.Add(Plugin.PluginGuid, info.rulebookName, typeof(CounterBatteryPower));

                return FullStatIcon;
            }

            private static SpecialStatIcon specialStatIcon;
        }
    }
}
