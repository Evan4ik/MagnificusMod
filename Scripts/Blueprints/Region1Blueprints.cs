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

	public class Region1Blueprints
	{
		public class region1blueprint1 : EncounterBlueprintData
		{
			public region1blueprint1()
			{
				base.name = "region1blueprint1";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("JuniorSage")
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
						card = CardLoader.GetCardByName("JuniorSage")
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
						card = CardLoader.GetCardByName("MuscleMage")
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
						card = CardLoader.GetCardByName("StimMage")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("mag_BOSSstimmage")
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
						card = CardLoader.GetCardByName("JuniorSage")
					}
				});
			}
		}

		public class region1blueprint2 : EncounterBlueprintData
		{
			public region1blueprint2()
			{
				base.name = "region1blueprint2";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				},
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
					card = CardLoader.GetCardByName("MoxEmerald")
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
					card = CardLoader.GetCardByName("MoxEmerald")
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
					card = CardLoader.GetCardByName("GreenMage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				}
			});
			}
		}
		public class region1blueprint3 : EncounterBlueprintData
		{
			public region1blueprint3()
			{
				base.name = "region1blueprint3";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("StimMage")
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
					card = CardLoader.GetCardByName("mag_BOSSstimmage")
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
					card = CardLoader.GetCardByName("MoxEmerald")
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
					card = CardLoader.GetCardByName("StimMage")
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
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_BOSSstimmage")
				}
			});
			}
		}

		public class region1blueprint4 : EncounterBlueprintData
		{
			public region1blueprint4()
			{
				base.name = "region1blueprint4";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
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
					card = CardLoader.GetCardByName("mag_alchemist")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("JuniorSage")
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

		public class region1blueprint5 : EncounterBlueprintData
		{
			public region1blueprint5()
			{
				base.name = "region1blueprint5";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("OrangeMage")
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
					card = CardLoader.GetCardByName("JuniorSage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("OrangeMage")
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
					card = CardLoader.GetCardByName("OrangeMage")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_crystalworm")
				}
			});
			}
		}

		public class region1blueprint6 : EncounterBlueprintData
		{
			public region1blueprint6()
			{
				base.name = "region1blueprint6";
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

				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("OrangeMage")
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
					card = CardLoader.GetCardByName("OrangeMage")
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
					card = CardLoader.GetCardByName("MageKnight")
				}
			});
			}
		}

		public class region1blueprint7 : EncounterBlueprintData
		{
			public region1blueprint7()
			{
				base.name = "region1blueprint7";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("PracticeMage")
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
					card = CardLoader.GetCardByName("JuniorSage")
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
					card = CardLoader.GetCardByName("mag_alchemist")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("StimMage")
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
					card = CardLoader.GetCardByName("mag_alchemist")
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
					card = CardLoader.GetCardByName("mag_alchemist")
				}
			});
			}
		}

		public class region1blueprint8 : EncounterBlueprintData
		{
			public region1blueprint8()
			{
				base.name = "region1blueprint8";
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
					card = CardLoader.GetCardByName("mag_astralprojector")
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
					card = CardLoader.GetCardByName("mag_magimorph")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("FlyingMage")
				}
			});
			}
		}

		public class region1blueprint9 : EncounterBlueprintData
		{
			public region1blueprint9()
			{
				base.name = "region1blueprint9";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_crystalworm")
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
					card = CardLoader.GetCardByName("mag_crystalworm")
				},
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxRuby")
				},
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
					card = CardLoader.GetCardByName("OrangeMage")
				}
			});
			}
		}

		public class region1blueprint10 : EncounterBlueprintData
		{
			public region1blueprint10()
			{
				base.name = "region1blueprint10";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GreenMage")
				},
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_emeraldfiend")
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
					card = CardLoader.GetCardByName("mag_gemshield")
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
					card = CardLoader.GetCardByName("OrangeMage")
				}
			});
			}
		}
		public class region1blueprint11 : EncounterBlueprintData
		{
			public region1blueprint11()
			{
				base.name = "region1blueprint11";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("PracticeMage")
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
					card = CardLoader.GetCardByName("mag_sabesage")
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
					card = CardLoader.GetCardByName("mag_moxlarva")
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
					card = CardLoader.GetCardByName("MageKnight")
				}
			});
			}
		}

		public class region1blueprint12 : EncounterBlueprintData
		{
			public region1blueprint12()
			{
				base.name = "region1blueprint12";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_crystalworm")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_erraticscholar")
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
					card = CardLoader.GetCardByName("mag_crystalworm")
				},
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
					card = CardLoader.GetCardByName("mag_gemboundripper")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_almondcookie")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>());
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_crystalsage")
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_crystalsage")
				}
			});
			}
		}

		public class region1blueprint13 : EncounterBlueprintData
		{
			public region1blueprint13()
			{
				base.name = "region1blueprint13";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MuscleMage")
					},
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("MarrowMage")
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
						card = CardLoader.GetCardByName("StimMage")
					}
				});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
				{
					new EncounterBlueprintData.CardBlueprint
					{
						card = CardLoader.GetCardByName("PracticeMage")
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
						card = CardLoader.GetCardByName("StimMage")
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
						card = CardLoader.GetCardByName("JuniorSage")
					}
				});
			}
		}

		public class region1blueprint14 : EncounterBlueprintData
		{
			public region1blueprint14()
			{
				base.name = "region1blueprint14";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("GreenMage")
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
					card = CardLoader.GetCardByName("MoxRuby")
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
					card = CardLoader.GetCardByName("mag_crystalsage")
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
			}
		}

		public class region1blueprint15 : EncounterBlueprintData
		{
			public region1blueprint15()
			{
				base.name = "region1blueprint15";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxSapphire")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_bunnymage")
				},
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_erraticscholar")
				},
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
					
				}
			});
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_erraticscholar")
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
					card = CardLoader.GetCardByName("mag_emeraldfiend")
				}
			});
			}
		}

		public class region1blueprint16 : EncounterBlueprintData
		{
			public region1blueprint16()
			{
				base.name = "region1blueprint16";
				this.turns = new List<List<EncounterBlueprintData.CardBlueprint>>();
				this.turns.Add(new List<EncounterBlueprintData.CardBlueprint>
			{
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_gemdetonator")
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
					card = CardLoader.GetCardByName("GreenMage")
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
					card = CardLoader.GetCardByName("mag_gemabsorber")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("MoxEmerald")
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
					card = CardLoader.GetCardByName("MoxEmerald")
				},
				new EncounterBlueprintData.CardBlueprint
				{
					card = CardLoader.GetCardByName("mag_gemdetonator")
				}
			});
			}
		}

		public class region1blueprint17 : EncounterBlueprintData
		{
			public region1blueprint17()
			{
				base.name = "region1blueprint17";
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
					card = CardLoader.GetCardByName("MageKnight")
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
					card = CardLoader.GetCardByName("JuniorSage")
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
					card = CardLoader.GetCardByName("mag_hpspell")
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
					card = CardLoader.GetCardByName("OrangeMage")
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
					card = CardLoader.GetCardByName("RubyGolem")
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
					card = CardLoader.GetCardByName("MageKnight")
				}
			});
			}
		}
	}
}
