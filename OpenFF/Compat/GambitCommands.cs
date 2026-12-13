// The job commands a gambit can use besides Attack, Guard, Run Away, Magic and Item: Steal, Jump, Check, Cover and
// the rest. A rule holds the action "cmd" with the command's id as its parameter (the game's own ids: 7 Steal,
// 29 Jump, ...), and the picker offers only the commands the hero really has - the four of their job as the battle
// lists them, the free slot's set ability included. The Guard that fills a free slot with nothing set in it is not
// a command the hero has, so it is not offered either (a rule that already holds Guard is passed over until the
// hero has the command).
//
// A command is committed as the game's own command window would leave it (BattleSetupPlayer.commandSteal and the
// others): the player action's number, and the target the window would have aimed - a foe, every foe, or none.

using System;
using System.Collections.Generic;
using System.Linq;

namespace OpenFF.Client
{
	internal static class GambitCommands
	{
		internal enum Aimed { None, Foe, AllFoes }

		internal sealed class Cmd
		{
			public int Id;          // the command's id (BattleSetupPlayer.commandAction's switch, the ability's id)
			public int Action;      // the player action it sets (what the command's own function passes to setActionId)
			public Aimed Aim;
			public string Help;
		}

		internal static readonly Cmd[] Table =
		{
			new Cmd { Id = 7, Action = 8, Aim = Aimed.Foe, Help = "Try to steal from the target." },
			new Cmd { Id = 8, Action = 9, Aim = Aimed.None, Help = "Try to escape from the battle." },
			new Cmd { Id = 9, Action = 10, Aim = Aimed.Foe, Help = "Attack the target in a berserk fury." },
			new Cmd { Id = 11, Action = 11, Aim = Aimed.Foe, Help = "A stronger attack on the target, with lower defense for the turn." },
			new Cmd { Id = 36, Action = 12, Aim = Aimed.None, Help = "Reduce physical damage taken and counter." },
			new Cmd { Id = 21, Action = 13, Aim = Aimed.None, Help = "Reduce physical damage taken for the turn." },
			new Cmd { Id = 26, Action = 14, Aim = Aimed.Foe, Help = "Reveal the target's weaknesses and HP." },
			new Cmd { Id = 27, Action = 15, Aim = Aimed.Foe, Help = "Detect the target." },
			new Cmd { Id = 29, Action = 16, Aim = Aimed.Foe, Help = "Leap out of battle, then strike the target next turn." },
			new Cmd { Id = 30, Action = 18, Aim = Aimed.AllFoes, Help = "Sacrifice some HP to damage every enemy." },
			new Cmd { Id = 35, Action = 21, Aim = Aimed.None, Help = "Build power for the next attack." },
			new Cmd { Id = 45, Action = 23, Aim = Aimed.Foe, Help = "Taunt the target into attacking you." },
			new Cmd { Id = 25, Action = 24, Aim = Aimed.None, Help = "Attack random enemies several times." },
			new Cmd { Id = 32, Action = 19, Aim = Aimed.None, Help = "Cast a random Terrain spell from the surroundings." },
			new Cmd { Id = 18, Action = 20, Aim = Aimed.None, Help = "Play a song with the harp." },
		};

		internal static Cmd Find(int id) => Table.FirstOrDefault(c => c.Id == id);

		/// <summary>The command ids the hero has: their job's, as the battle lists them (a free slot with nothing set is no command). Empty when the hero is not found.</summary>
		internal static List<int> Commands(int hero)
		{
			try { return ProgressionLayer.RealCommands(GlobalScope.pl.PlayerParty.instance().playerForId((byte)hero)); }
			catch (Exception) { return new List<int>(); }
		}

		/// <summary>The command's name as the game's ability table has it ("Steal", "Jump").</summary>
		internal static string Name(int id) => OpenFF.Data.Ff3Abilities.ById(id)?.Name ?? ("Command " + id);

		/// <summary>Whether a rule's action is one the hero has now: Guard and the job commands need the command; the rest are always theirs.</summary>
		internal static bool Allowed(GlobalScope.btl.BattlePlayer player, Gambit rule)
		{
			if (rule.Action != "guard" && rule.Action != "cmd") return true;
			List<int> have = ProgressionLayer.RealCommands(player.player());
			return rule.Action == "guard" ? have.Contains(3) : have.Contains(rule.ActionParam);
		}

		/// <summary>Commits the command on the target if it can be used on it, as the game's command function would leave it; false (nothing changed) when not.</summary>
		internal static bool Commit(GlobalScope.btl.BattlePlayer player, GlobalScope.btl.BattleSystem system, int id, GambitTarget target)
		{
			if (!CommitAction(player, system, id, target)) return false;
			// The turn announces the ability by the hero's highlighted command (createAbilityName): left where the menu last had it, a gambit's Provoke was called Attack, or Provoke only after one chosen by hand.
			GlobalScope.pl.Command command = player.player().jobManager().command();
			for (int i = 0; i < GlobalScope.pl.COMMAND_MAX; i++)
				if (command.commandId(i) == id) { command.setNowCommand((sbyte)i); break; }
			return true;
		}

		private static bool CommitAction(GlobalScope.btl.BattlePlayer player, GlobalScope.btl.BattleSystem system, int id, GambitTarget target)
		{
			Cmd c = Find(id);
			if (c == null) return false;
			if (id == 18 && !player.player().equipParameter().isEquipHarp()) return false;   // a song needs the harp in hand
			switch (c.Aim)
			{
				case Aimed.Foe:
					if (target == null || target.Side != GambitSide.Foe || !target.Alive) return false;
					player.setActionId(c.Action);
					AutoBattle.Aim(player, target);
					return true;
				case Aimed.AllFoes:
					player.setActionId(c.Action);
					player.clearTargetType();
					player.clearTargetId();
					system.characterManager().setMonsterAllTarget(player);
					player.setFlag(GlobalScope.btl.PLAYER_FLAG.PF_TARGET_MONSTER);
					player.setLastTargetId();
					return true;
				default:
					player.setActionId(c.Action);
					player.clearTargetId();
					return true;
			}
		}
	}
}
