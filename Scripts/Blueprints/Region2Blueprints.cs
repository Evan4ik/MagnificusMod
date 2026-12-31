using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using APIPlugin;
using InscryptionAPI.Card;
using InscryptionCommunityPatch.Card;
using BepInEx;
using DiskCardGame;
using HarmonyLib;
using Pixelplacement;
using UnityEngine;
using UnityEngine.UIElements;

namespace MagnificusMod
{

	public class Region2Blueprints
	{
		public class region2blueprint1 : EncounterBlueprintData
		{
			public region2blueprint1()
			{
				base.name = "region2blueprint1";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("ForceMage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_wolf")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_sabesage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_wolf")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_sabesage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_moxlarva")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_crystalworm")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_homunculus")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_wolf")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_wolf")
				}
			});
			}
		}

		public class region2blueprint2 : EncounterBlueprintData
		{
			public region2blueprint2()
			{
				base.name = "region2blueprint2";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_skelejrsage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_almondcookie")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_skelemage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_skelejrsage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_almondcookie")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_gemshield")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_skelemage")
				}
			});
			}
		}

		public class region2blueprint3 : EncounterBlueprintData
		{
			public region2blueprint3()
			{
				base.name = "region2blueprint3";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxSapphire")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_gemdetonator")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxSapphire")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_gemabsorber")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxSapphire")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("OrangeMage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_gemdetonator")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxSapphire")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint()
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("OrangeMage")
				}
			});
			}
		}

		public class region2blueprint4 : EncounterBlueprintData
		{
			public region2blueprint4()
			{
				base.name = "region2blueprint4";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_gemshield")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_gemabsorber")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("OrangeMage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_gemabsorber")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint()
			});
			}
		}

		public class region2blueprint5 : EncounterBlueprintData
		{
			public region2blueprint5()
			{
				base.name = "region2blueprint5";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MuscleMage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("JuniorSage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MuscleMage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_alchemist")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("JuniorSage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_skelejrsage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MuscleMage")
				}
			});
			}
		}

		public class region2blueprint6 : EncounterBlueprintData
		{
			public region2blueprint6()
			{
				base.name = "region2blueprint6";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxSapphire")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GemFiend")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_bunnymage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_wolf")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxSapphire")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GemFiend")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_magimorph")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxSapphire")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GemFiend")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GemFiend")
				}
			});
			}
		}

		public class region2blueprint7 : EncounterBlueprintData
		{
			public region2blueprint7()
			{
				base.name = "region2blueprint7";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_duncemage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_alchemist")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_duncemage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_alchemist")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_alchemist")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_emeraldfiend")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MuscleMage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("JuniorSage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_duncemage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("JuniorSage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_duncemage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_alchemist")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MuscleMage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_duncemage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_duncemage")
				}
			});
			}
		}

		public class region2blueprint8 : EncounterBlueprintData
		{
			public region2blueprint8()
			{
				base.name = "region2blueprint8";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GreenMage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("RubyGolem")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_hpspell")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GreenMage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GreenMage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				}

			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_hpspell")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GreenMage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GreenMage")
				}
			});
			}
		}

		public class region2blueprint9 : EncounterBlueprintData
		{
			public region2blueprint9()
			{
				base.name = "region2blueprint9";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_crystalworm")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MageKnight")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_atkspell")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MageKnight")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("RubyGolem")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_crystalworm")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("OrangeMage")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxRuby")
					},
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_atkspell")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_alchemist")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("RubyGolem")
					}
				});
			}
		}

		public class region2blueprint10 : EncounterBlueprintData
		{
			public region2blueprint10()
			{
				base.name = "region2blueprint10";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxSapphire")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("FlyingMage")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("FlyingMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_magimorph")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_tarflamespell")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("FlyingMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxSapphire")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("GemFiend")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("FlyingMage")
					},
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_hpspell")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_alchemist")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("FlyingMage")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("FlyingMage")
					}
				});
			}
		}

		public class region2blueprint11 : EncounterBlueprintData
		{
			public region2blueprint11()
			{
				base.name = "region2blueprint11";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_whitesmith")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxRuby")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxRuby")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("OrangeMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("GreenMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("GemFiend")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_crystalworm")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("GemFiend")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("GreenMage")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("GreenMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						
					}
				});
			}
		}

		public class region2blueprint12 : EncounterBlueprintData
		{
			public region2blueprint12()
			{
				base.name = "region2blueprint12";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MageKnight")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxRuby")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("RubyGolem")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxRuby")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("OrangeMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxRuby")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_rubymenace")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_rubyfiend")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxRuby")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("RubyGolem")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("RubyGolem")
					}
				});
			}
		}


		public class region2blueprint13 : EncounterBlueprintData
		{
			public region2blueprint13()
			{
				base.name = "region2blueprint13";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_crystalworm")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_bellmage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("RubyGolem")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("FlyingMage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxSapphire")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MageKnight")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("RubyGolem")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint()
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("FlyingMage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxSapphire")
				}
			});
			}
		}

		public class region2blueprint14 : EncounterBlueprintData
		{
			public region2blueprint14()
			{
				base.name = "region2blueprint14";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("FlyingMage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_sapphiremech")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MarrowMage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_skelejrsage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("RubyGolem")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_skelejrsage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_skelemage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_gemboundripper")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_sapphiremech")
				}
			});
			}
		}

		public class region2blueprint15 : EncounterBlueprintData
		{
			public region2blueprint15()
			{
				base.name = "region2blueprint15";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("RubyGolem")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("FlyingMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("PracticeMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_valkyrie")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_valkyrie")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_rubymenace")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("FlyingMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_valkyrie")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("RubyGolem")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("RubyGolem")
					}
				});
			}
		}

		public class region2blueprint16 : EncounterBlueprintData
		{
			public region2blueprint16()
			{
				base.name = "region2blueprint16";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxEmerald")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("JuniorSage")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("OrangeMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MageKnight")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxRuby")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_duncemage")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_duncemage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_orcunderling")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("RubyGolem")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_alchemist")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MuscleMage")
					}
				});
			}
		}

		public class region2blueprint17 : EncounterBlueprintData
		{
			public region2blueprint17()
			{
				base.name = "region2blueprint17";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxSapphire")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_teamage")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_gazer")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_rubyfiend")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxRuby")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MoxRuby")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_rubymenace")
					},
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_coffeemage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("RubyGolem")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("GemFiend")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{

					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_joker")
					}
				});
			}
		}

	}
}
