// The Gambits screens: where a hero's auto-battle rules (Gambits) are set, FFXII's way, in the game's own menus.
//
//   Gambits      Data/menus/gambits.xml - from the main menu, after the hero is picked. Twelve rules,
//                seven rows on screen (the cursor off the end scrolls), each a window of its own: the
//                number with ON / OFF, the condition (red for a foe, blue for an ally or the hero), the action. A on ON / OFF turns the rule on or off; on the
//                condition or the action it opens the picker. X empties the row, Y moves it up one
//                (the rules are read top to bottom), L / R go to the next hero. B leaves. On the keyboard
//                X is C, Y is V, L / R are Q / E (its own X is B), and the help lines say so.
//   The picker   Data/menus/gambit-pick.xml - the conditions or the actions on the left (L / R turn
//                the pages), the hero's rules on the right with the one being set in yellow. A takes
//                the choice, B goes back to the rules unchanged. The actions are those that suit the
//                condition's side (no Attack on an ally) - every battle spell and item of the game's, what
//                the hero cannot use now greyed, or with Y only the usable ones.
//
// The screens are the client's own, shipped beside it (Data/menus) and built by the same menu system
// as a mod's screens (ModMenus): the game's window art, its hand cursor and its lettering.

using System;
using System.Collections.Generic;
using System.Linq;
using OpenFF;

namespace OpenFF.Client
{
	/// <summary>What the two screens share: the hero, the row being set, what is being picked, where the cursor goes back to.</summary>
	internal static class GambitEditor
	{
		public static int Hero = -1;
		public static int Slot;
		public static bool PickingAction;
		/// <summary>Where the cursor goes back to: the column ("on" | "cond" | "act") and the slot (0..11).</summary>
		public static string ReturnColumn;
		public static int ReturnSlot = -1;
		/// <summary>The slot on the Gambits screen's first row (seven rows show twelve slots).</summary>
		public static int Top;

		/// <summary>The heroes in the party, in its order.</summary>
		public static List<PartyMember> Heroes()
		{
			try { return Game.Party.Members.Where(m => m != null).ToList(); } catch (Exception) { return new List<PartyMember>(); }
		}

		public static string HeroName(int hero)
		{
			try { return Game.Party.Member(hero)?.Name ?? ""; } catch (Exception) { return ""; }
		}

		// ---- the choices ----

		/// <summary>One thing to choose: a condition (with its parameter) or an action (with its spell or item).</summary>
		public sealed class Choice
		{
			public string Key;
			public int Param;
			public string Name;
			public string Help;
			public MenuColour Colour = MenuColour.White;
			public bool Remove;
			/// <summary>Shown greyed and not choosable here (a command that needs a foe, under an ally or self condition).</summary>
			public bool Blocked;
			/// <summary>A spell or item the target's side is not the natural one of (Cure at a foe, Fire at an ally): listed after the others.</summary>
			public bool Cross;
			/// <summary>An entry that opens a list of its own ("magic", "item") instead of being chosen.</summary>
			public string Opens;
		}

		private static readonly (string Key, int[] Params)[] ConditionList =
		{
			("foe.any", null), ("foe.hp-lowest", null), ("foe.hp-highest", null), ("foe.hp-below", new[] { 90, 70, 50, 30, 10 }),
			("ally.any", null), ("ally.hp-below", new[] { 90, 70, 50, 30, 10 }), ("ally.ko", null),
			("ally.status", new[] { (int)GambitStatus.Poison, (int)GambitStatus.Blind, (int)GambitStatus.Silence, (int)GambitStatus.Mini, (int)GambitStatus.Toad, (int)GambitStatus.Stone }),
			("self", null), ("self.hp-below", new[] { 70, 50, 30, 10 }),
			("self.status", new[] { (int)GambitStatus.Poison, (int)GambitStatus.Blind, (int)GambitStatus.Silence, (int)GambitStatus.Mini, (int)GambitStatus.Toad }),
		};

		/// <summary>Every condition to choose from, each parameter its own entry as FFXII lists them ("Ally: HP < 70%").</summary>
		public static List<Choice> Conditions()
		{
			List<Choice> list = new List<Choice> { new Choice { Name = "Remove", Help = "Empties this gambit's slot.", Remove = true, Colour = MenuColour.PaleYellow } };
			foreach ((string key, int[] ps) in ConditionList)
			{
				if (!Gambits.Conditions.TryGetValue(key, out GambitCondition c)) continue;
				foreach (int p in ps ?? new[] { 0 })
				{
					list.Add(new Choice { Key = key, Param = p, Name = c.Describe(p), Help = ConditionHelp(key, p), Colour = SideColour(c.Side) });
				}
			}
			return list;
		}

		public static MenuColour SideColour(GambitSide side) => side == GambitSide.Foe ? MenuColour.PaleRed : MenuColour.PaleBlue;

		public static string ConditionHelp(string key, int p)
		{
			string status = ((GambitStatus)p).ToString();
			switch (key)
			{
				case "foe.any": return "Target any foe, the front row first.";
				case "foe.hp-lowest": return "Target the foe with the lowest HP.";
				case "foe.hp-highest": return "Target the foe with the highest HP.";
				case "foe.hp-below": return "Target a foe whose HP is below " + p + "%.";
				case "ally.any": return "Target any ally, the hero included.";
				case "ally.hp-below": return "Target an ally whose HP is below " + p + "%, the lowest first.";
				case "ally.ko": return "Target an ally who is KO'd.";
				case "ally.status": return "Target an ally with " + status + ".";
				case "self": return "Target the hero themself.";
				case "self.hp-below": return "Target the hero when their HP is below " + p + "%.";
				case "self.status": return "Target the hero when they have " + status + ".";
			}
			return "";
		}

		/// <summary>The picker's filter: only the spells the hero has set and the items in the bag (Y), or everything the game has.</summary>
		public static bool OnlyUsable;

		/// <summary>
		/// The actions for the hero on the condition's side (null: any). The first list (list null): Remove, Attack (foes
		/// only), Guard, Run Away, and Use Magic / Use Item, each opening its own. "magic" / "item": the game's battle
		/// spells or battle items that can be used on that side - all of them, what the hero cannot use now greyed (a rule
		/// can be set before the spell is learnt or the item bought; the battle passes over it until then), or only the
		/// usable ones.
		/// </summary>
		public static List<Choice> Actions(int hero, GambitSide? side, bool onlyUsable, string list = null)
		{
			string name = HeroName(hero);
			if (list == null)
			{
				List<Choice> first = new List<Choice> { new Choice { Name = "Remove", Help = "Empties this gambit's slot.", Remove = true, Colour = MenuColour.PaleYellow } };
				first.Add(new Choice { Key = "attack", Name = "Attack", Help = "Attack the target with what is in hand (an ally too, to cure its confusion, say)." });
				List<int> has = GambitCommands.Commands(hero);
				if (has.Contains(3)) first.Add(new Choice { Key = "guard", Name = "Guard", Help = "Guard for the round; the target does not matter." });
				first.Add(new Choice { Key = "run", Name = "Run Away", Help = "Flee the battle." });
				first.Add(new Choice { Opens = "magic", Name = "Use Magic", Help = "Cast a spell on the target - the ones " + name + " has not set shown greyed." });
				first.Add(new Choice { Opens = "item", Name = "Use Item", Help = "Use an item on the target - the ones not in the bag shown greyed." });
				// The commands of the hero's job (Steal, Jump, Check ...): the ones that need a foe only under a foe condition.
				foreach (GambitCommands.Cmd c in GambitCommands.Table)
				{
					if (!has.Contains(c.Id)) continue;
					bool needsFoe = c.Aim == GambitCommands.Aimed.Foe && side.HasValue && side.Value != GambitSide.Foe;
					// Greyed, not left out: a command that needs a foe is still the hero's, it just cannot go under this condition.
					first.Add(new Choice { Key = "cmd", Param = c.Id, Name = GambitCommands.Name(c.Id), Colour = needsFoe ? MenuColour.Disabled : MenuColour.White, Blocked = needsFoe,
						Help = needsFoe ? c.Help + "   (needs a foe condition)" : c.Help + (c.Aim == GambitCommands.Aimed.Foe ? " (on a foe)" : "") });
				}
				return first;
			}
			List<Choice> result = new List<Choice>();
			// What the hero can use now first, then the greyed rest.
			List<Choice> spellsUsable = new List<Choice>(), spellsNot = new List<Choice>(), itemsUsable = new List<Choice>(), itemsNot = new List<Choice>();
			try
			{
				HashSet<int> known = new HashSet<int>(Game.Party.Member(hero)?.Spells ?? new List<int>());
				IEnumerable<Spell> spells = Game.Magic.All.Where(s => s != null && s.InBattle && s.School != MagicSchool.Enemy && !string.IsNullOrEmpty(s.Name))
					.OrderBy(s => s.Level).ThenBy(s => s.School).ThenBy(s => s.Id);
				foreach (Spell spell in spells)
				{
					bool have = known.Contains(spell.Id);
					if (onlyUsable && !have) continue;
					GlobalScope.itm.MagicParameter p = GlobalScope.itm.ItemManager.instance().magicParameter((short)spell.Id);
					if (p == null || !Fits(side, p.targetPosition(), p.targetPossible())) continue;
					(have ? spellsUsable : spellsNot).Add(new Choice
					{
						Key = "magic", Param = spell.Id, Name = spell.Name, Cross = !Natural(side, p.targetPosition()),
						Help = (spell.Caption ?? "") + (have ? "" : "   (" + name + " has not set it)"),
						Colour = have ? MenuColour.White : MenuColour.Disabled
					});
				}
			}
			catch (Exception) { }
			try
			{
				GlobalScope.itm.ItemUse use = new GlobalScope.itm.ItemUse();
				foreach (Item item in Game.Items.All)
				{
					if (item == null || string.IsNullOrEmpty(item.Name)) continue;
					int id = item.Id;
					if (!use.isUseInBattle(id) || GlobalScope.itm.ItemManager.instance().consumptionParameter((short)id) == null) continue;
					GlobalScope.itm.ItemBaseParameter p = GlobalScope.itm.ItemManager.instance().itemParameter((short)id);
					if (p == null || !Fits(side, p.targetPosition(), p.targetPossible())) continue;
					int count = Held(id);
					if (onlyUsable && count <= 0) continue;
					(count > 0 ? itemsUsable : itemsNot).Add(new Choice
					{
						Key = "item", Param = id, Cross = !Natural(side, p.targetPosition()), Name = item.Name + (count > 0 ? "  x" + count : ""),
						Help = (item.Caption ?? "") + (count > 0 ? "" : "   (none in the bag)"),
						Colour = count > 0 ? MenuColour.PaleYellow : MenuColour.Disabled
					});
				}
			}
			catch (Exception) { }
			// The ones that suit the side first, then those that can be aimed at it as well; what the hero can use before what is greyed.
			if (list == "magic") { result.AddRange(spellsUsable.OrderBy(c => c.Cross)); result.AddRange(spellsNot.OrderBy(c => c.Cross)); }
			else { result.AddRange(itemsUsable.OrderBy(c => c.Cross)); result.AddRange(itemsNot.OrderBy(c => c.Cross)); }
			return result;
		}

		/// <summary>How many of an item the party holds.</summary>
		private static int Held(int id)
		{
			try { return GlobalScope.pl.PlayerParty.instance().item().serchNormalItem((short)id)?.itemNumber() ?? 0; } catch (Exception) { return 0; }
		}

		/// <summary>
		/// Whether a spell's or item's side suits the condition's (any for none): its targetPosition, where the game's
		/// target cursor starts - 0/1 on the foes, 2 on the user, 3/4 on an ally; the user's is the allies' side
		/// (Potion, Cure: any ally). Its targetPossible would not do: most spells can be aimed either way (Cure at
		/// the undead, Fire at a friend).
		/// </summary>
		private static bool Natural(GambitSide? side, short position)
		{
			switch (side)
			{
				case GambitSide.Foe: return position == 0 || position == 1;
				case GambitSide.Ally:
				case GambitSide.Self: return position >= 2 && position <= 4;
			}
			return true;
		}

		/// <summary>
		/// Whether a spell or item can be aimed at the condition's side at all: its natural side, or - as the game's own target window lets
		/// the cursor move over - the other when its targetPossible has it (foes 2 / 4 / 8, allies 0x80 / 0x100 / 0x200): Cure at the undead,
		/// a Potion thrown at a foe, Fire at a friend.
		/// </summary>
		private static bool Fits(GambitSide? side, short position, short possible)
		{
			if (Natural(side, position)) return true;
			switch (side)
			{
				case GambitSide.Foe: return (possible & 0xE) != 0;
				case GambitSide.Ally:
				case GambitSide.Self: return (possible & 0x380) != 0;
			}
			return true;
		}

		/// <summary>A button's name as the player presses it: the pad's, or the keyboard's key for it (DesktopInput).</summary>
		public static string Button(MenuKey key)
		{
			// The label of the button the game's function is on, as the Button icons setting draws it (a PlayStation pad's marks, an Xbox pad's letters, the keyboard's key).
			InputHints h = InputHints.Current;
			switch (key)
			{
				case MenuKey.X: return h.X;
				case MenuKey.Y: return h.Y;
				case MenuKey.L: return h.L;
				case MenuKey.R: return h.R;
			}
			return key.ToString();
		}

		/// <summary>A piece of a prompt line: words, or a button of the game (1 confirm, 2 X, 3 Y, 4 L, 5 R).</summary>
		internal struct Seg { public string Text; public int Btn; }
		internal static Seg W(string text) => new Seg { Text = text };
		internal static Seg B(int button) => new Seg { Btn = button };
		internal static List<Seg> Line(params Seg[] parts) => new List<Seg>(parts);

		private static string Label(int button)
		{
			switch (button)
			{
				case 1: return Confirm;
				case 2: return Button(MenuKey.X);
				case 3: return Button(MenuKey.Y);
				case 4: return Button(MenuKey.L);
				default: return Button(MenuKey.R);
			}
		}

		/// <summary>The prompt as plain words, the buttons by their labels.</summary>
		internal static string Join(List<Seg> line) => string.Concat(line.Select(s => s.Btn == 0 ? s.Text : Label(s.Btn)));

		/// <summary>Whether the prompts are drawn as the pad's buttons: a pad in use, in the style of Settings > Button icons (PlayStation pictures, Xbox or Switch letter discs); the keyboard's keys stay words.</summary>
		internal static bool Pictures => Ui.PadConnected;

		private static OpenFF.Texture _disc, _pill;

		/// <summary>A white filled shape, anti-aliased, drawn tinted: a round disc (w = h) or a pill (w = 2 h).</summary>
		private static OpenFF.Texture Shape(bool pill)
		{
			OpenFF.Texture have = pill ? _pill : _disc;
			if (have != null) return have;
			int h = 64, w = pill ? 128 : 64;
			OpenFF.Texture t = ModDraw.CreateDynamic(w, h);
			if (t == null) return null;
			byte[] px = new byte[w * h * 4];
			float r = h / 2f - 1f;
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					float cx = Math.Min(Math.Max(x + 0.5f, h / 2f), w - h / 2f), dx = x + 0.5f - cx, dy = y + 0.5f - h / 2f;
					float d = (float)Math.Sqrt(dx * dx + dy * dy);
					byte a = (byte)(Math.Min(1f, Math.Max(0f, r + 0.5f - d)) * 255f);
					int i = (y * w + x) * 4;
					px[i] = 255; px[i + 1] = 255; px[i + 2] = 255; px[i + 3] = a;
				}
			ModDraw.SetPixels(t, px);
			if (pill) _pill = t; else _disc = t;
			return t;
		}

		private static Ui.PadButton GameButton(int button) => button == 1 ? Ui.PadButton.A : button == 2 ? Ui.PadButton.X : button == 3 ? Ui.PadButton.Y : button == 4 ? Ui.PadButton.L : Ui.PadButton.R;

		/// <summary>Draws a prompt line over a frame (its text left empty): the words in the game's font, the buttons as the pad's own pictures (PlayStation) or letter discs (Xbox, Switch). Right: against the frame's right edge.</summary>
		internal static void DrawPrompt(OpenFF.DrawList d, IMenuWidget frame, List<Seg> line, bool right, OpenFF.Color colour)
		{
			if (frame == null || line == null) return;
			(float X, float Y, float Width, float Height) r = frame.ScreenRect;
			int size = Math.Max(8, frame.FontSize);
			float disc = size * 1.45f;
			// Each part: words, or a button (a picture, or a disc / pill with its letter).
			var parts = new List<(string Text, OpenFF.Texture Pic, bool Pill, OpenFF.Color Face, OpenFF.Color Ink, float W, float H)>();
			float total = 0f;
			foreach (Seg s in line)
			{
				if (s.Btn == 0) { float w = OpenFF.Game.Draw.MeasureText(s.Text, size); parts.Add((s.Text, null, false, default, default, w, 0f)); total += w; continue; }
				Ui.PadButton shown = QuestLogScreen.Shown(GameButton(s.Btn));
				string file = Ui.PadIconPath(shown);
				if (file != null)
				{
					OpenFF.Texture pic = OpenFF.Game.Draw.LoadTexture(file);
					if (pic != null)
					{
						float h = pic.Height >= pic.Width * 0.8f ? disc : disc * 0.8f;
						float pw = h * pic.Width / Math.Max(1, pic.Height);
						parts.Add((null, pic, false, default, default, pw, h)); total += pw;
						continue;
					}
				}
				(string mark, Microsoft.Xna.Framework.Color face, Microsoft.Xna.Framework.Color ink) = Ui.Glyph(shown);
				OpenFF.Texture shape = Ui.PlayStationPad ? null : Shape(mark.Length > 1);
				if (shape == null) { string t = Label(s.Btn); float w = OpenFF.Game.Draw.MeasureText(t, size); parts.Add((t, null, false, default, default, w, 0f)); total += w; continue; }
				bool pill = mark.Length > 1;
				float dw = pill ? disc * 1.9f : disc;
				parts.Add((mark, shape, pill, new OpenFF.Color(face.R, face.G, face.B), new OpenFF.Color(ink.R, ink.G, ink.B), dw, disc)); total += dw;
			}
			float x = right ? r.X + r.Width - total - 6f : r.X;
			float y = r.Y + (r.Height - size * 1.25f) / 2f;
			float mid = y + size * 0.88f;
			foreach (var p in parts)
			{
				if (p.Pic != null && p.Text == null) d.Sprite(p.Pic, x, mid - p.H / 2f, p.W, p.H);
				else if (p.Pic != null)
				{
					// a letter disc: the coloured shape, the letter centred on it
					d.Sprite(p.Pic, x, mid - p.H / 2f, p.W, p.H, p.Face);
					int ms = Math.Max(8, p.Text.Length > 1 ? size - 4 : size - 3);
					float tw = OpenFF.Game.Draw.MeasureText(p.Text, ms);
					d.Text(p.Text, x + (p.W - tw) / 2f, mid - ms * 0.78f, p.Ink, ms);
				}
				else
				{
					d.Text(p.Text, x + 1f, y + 1f, OpenFF.Color.Black, size);
					d.Text(p.Text, x, y, colour, size);
				}
				x += p.W + (p.Pic != null ? 3f : 0f);
			}
		}

		/// <summary>The confirm button's name: the pad's A, or the keyboard's Z.</summary>
		public static string Confirm => InputHints.Current.Ok;

		/// <summary>What an action does, for the help line.</summary>
		public static string ActionHelp(Gambit rule)
		{
			switch (rule.Action)
			{
				case "attack": return "Attack the target with what is in hand.";
				case "guard": return "Guard for the round.";
				case "run": return "Flee the battle.";
				case "cmd": return GambitCommands.Find(rule.ActionParam)?.Help ?? "";
				case "magic": try { return Game.Magic.Find(rule.ActionParam)?.Caption ?? ""; } catch (Exception) { return ""; }
				case "item": try { return Game.Items.Find(rule.ActionParam)?.Caption ?? ""; } catch (Exception) { return ""; }
			}
			return "";
		}

		public static string ConditionText(Gambit rule) => string.IsNullOrEmpty(rule.Condition) ? "-" : Gambits.Conditions.TryGetValue(rule.Condition, out GambitCondition c) ? c.Describe(rule.ConditionParam) : rule.Condition;

		public static string ActionText(Gambit rule) => string.IsNullOrEmpty(rule.Action) ? "-" : Gambits.Actions.TryGetValue(rule.Action, out GambitAction a) ? a.Describe(rule.ActionParam) : rule.Action;

		public static MenuColour ConditionColour(Gambit rule)
		{
			if (rule.IsEmpty || !rule.On) return MenuColour.Disabled;
			return Gambits.Conditions.TryGetValue(rule.Condition ?? "", out GambitCondition c) ? SideColour(c.Side) : MenuColour.Disabled;
		}
	}

	/// <summary>The Gambits screen: a hero's twelve rules.</summary>
	public sealed class GambitsScreen : MenuBehaviour
	{
		private const int Rows = 7;
		private List<Gambit> _slots = new List<Gambit>();
		// The menu tells a direction after the cursor has taken it: set when this key moved the cursor, so only a key
		// that could not (the top or the bottom row's neighbour that way is "dummy") scrolls.
		private bool _moved;
		// The prompt lines drawn with the pad's pictures (null: they are words in the frames' own text).
		private List<GambitEditor.Seg> _prompt, _hint;
		private bool _hintApart;

		private Action<OpenFF.DrawList> _paint;

		// Drawn every display frame (ModDraw.Overlay): a menu's tick does not run on every step, and the list a tick fills is cleared each step.
		private void Paint(OpenFF.DrawList d)
		{
			if (_prompt != null) GambitEditor.DrawPrompt(d, Menu.Widget("help"), _prompt, false, OpenFF.Color.White);
			if (_hint != null) GambitEditor.DrawPrompt(d, Menu.Widget(_hintApart ? "hero_hint" : "hero"), _hint, !_hintApart, new OpenFF.Color(150, 150, 255));
		}

		public override void OnClose()
		{
			if (ModDraw.Overlay == _paint) ModDraw.Overlay = null;
		}

		public override void OnOpen()
		{
			_paint = Paint;
			ModDraw.Overlay = _paint;
			// The hero the main menu chose, when the screen opens from it; coming back from the pick screen it is the hero the player switched to (L / R) that stays.
			if (Menu.Hero >= 0 && GambitEditor.ReturnSlot < 0) GambitEditor.Hero = Menu.Hero;
			if (GambitEditor.Hero < 0) GambitEditor.Hero = GambitEditor.Heroes().FirstOrDefault()?.Id ?? 0;
			Menu.Portrait = GambitEditor.Hero;
			string column = GambitEditor.ReturnColumn ?? "cond";
			int slot = GambitEditor.ReturnSlot >= 0 ? GambitEditor.ReturnSlot : 0;
			if (GambitEditor.ReturnSlot < 0) GambitEditor.Top = 0;
			GambitEditor.ReturnColumn = null;
			GambitEditor.ReturnSlot = -1;
			FocusSlot(column, slot);
		}

		/// <summary>The cursor on a slot's column, the rows scrolled so that it shows.</summary>
		private void FocusSlot(string column, int slot)
		{
			if (slot < GambitEditor.Top) GambitEditor.Top = slot;
			if (slot >= GambitEditor.Top + Rows) GambitEditor.Top = slot - Rows + 1;
			GambitEditor.Top = Math.Clamp(GambitEditor.Top, 0, Gambits.Slots - Rows);
			Fill();
			Menu.Focus(column + (slot - GambitEditor.Top));
			_moved = false;
			Describe();
		}

		private void Fill()
		{
			int hero = GambitEditor.Hero;
			_slots = Gambits.Slotted(hero);
			// A layout with a hero_hint frame has the L / R hint there, and one with num0.. the rules' numbers apart from ON / OFF
			// (a pill of its own); the cells carry their rule's state as a class, rule-on, rule-off or rule-empty.
			List<GambitEditor.Seg> hintLine = GambitEditor.Line(GambitEditor.W("( "), GambitEditor.B(4), GambitEditor.W(" / "), GambitEditor.B(5), GambitEditor.W(": another hero )"));
			string hint = GambitEditor.Join(hintLine);
			bool hintApart = Menu.Widget("hero_hint") != null;
			bool pictures = GambitEditor.Pictures;
			_hint = pictures ? hintLine : null;
			_hintApart = hintApart;
			if (pictures)
			{
				Menu.SetText("hero", "Gambits  -  " + GambitEditor.HeroName(hero));
				if (hintApart) Menu.SetText("hero_hint", "");
			}
			else
			{
				Menu.SetText("hero", "Gambits  -  " + GambitEditor.HeroName(hero) + (hintApart ? "" : "      " + hint));
				if (hintApart) Menu.SetText("hero_hint", hint);
			}
			for (int r = 0; r < Rows; r++)
			{
				int i = GambitEditor.Top + r;
				Gambit rule = _slots[i];
				string state = rule.IsEmpty ? "-" : rule.On ? "ON" : "OFF";
				if (Menu.Widget("num" + r) != null)
				{
					Menu.SetText("num" + r, (i + 1).ToString());
					Menu.SetText("on" + r, state);
				}
				else Menu.SetText("on" + r, (i + 1).ToString().PadLeft(2) + "   " + state);
				IMenuWidget cell = Menu.Widget("on" + r);
				cell?.ToggleClass("rule-on", !rule.IsEmpty && rule.On);
				cell?.ToggleClass("rule-off", !rule.IsEmpty && !rule.On);
				cell?.ToggleClass("rule-empty", rule.IsEmpty);
				Menu.SetText("cond" + r, GambitEditor.ConditionText(rule));
				Menu.SetText("act" + r, GambitEditor.ActionText(rule));
				Colour("on" + r, rule.IsEmpty || !rule.On ? MenuColour.Disabled : MenuColour.Yellow);
				Colour("cond" + r, GambitEditor.ConditionColour(rule));
				Colour("act" + r, rule.IsEmpty || !rule.On || string.IsNullOrEmpty(rule.Action) ? MenuColour.Disabled : MenuColour.White);
			}
			// Seven rows of the twelve slots: the scroll arrows at the rows' right, lit the ways there are more.
			Menu.ScrollArrows("w_row0", "w_row" + (Rows - 1), true, GambitEditor.Top > 0, GambitEditor.Top + Rows < Gambits.Slots);
		}

		private void Colour(string id, MenuColour colour)
		{
			IMenuWidget w = Menu.Widget(id);
			if (w != null) w.Colour = colour;
		}

		/// <summary>The column and the slot (not the row) the cursor is on: ("on" | "cond" | "act", 0..11), or (null, -1).</summary>
		private (string Column, int Row) At()
		{
			string id = Menu.Focused ?? "";
			foreach (string column in new[] { "cond", "act", "on" })
			{
				if (id.StartsWith(column, StringComparison.Ordinal) && int.TryParse(id.Substring(column.Length), out int row)) return (column, GambitEditor.Top + row);
			}
			return (null, -1);
		}

		private void Describe()
		{
			(string column, int row) = At();
			if (row < 0 || row >= _slots.Count) { _prompt = null; Menu.SetText("help", ""); return; }
			Gambit rule = _slots[row];
			string text;
			// The buttons by the names the player presses: the pad's, or the keyboard's (C and V - its X is the pad's B, back).
			// A line with buttons in it: the pad's pictures when the Button icons setting has them, else the buttons' names in the words.
			List<GambitEditor.Seg> line = null;
			if (column == "on") line = rule.IsEmpty
				? GambitEditor.Line(GambitEditor.W("An empty slot.   "), GambitEditor.B(1), GambitEditor.W(": choose a condition."))
				: GambitEditor.Line(GambitEditor.W((rule.On ? "On" : "Off") + " - "), GambitEditor.B(1), GambitEditor.W(": turn it " + (rule.On ? "off" : "on") + ".   "), GambitEditor.B(2), GambitEditor.W(": remove   "), GambitEditor.B(3), GambitEditor.W(": move up"));
			else if (column == "cond") { if (rule.IsEmpty || string.IsNullOrEmpty(rule.Condition)) line = GambitEditor.Line(GambitEditor.B(1), GambitEditor.W(": choose the target this gambit looks for.")); }
			else if (string.IsNullOrEmpty(rule.Action)) line = GambitEditor.Line(GambitEditor.B(1), GambitEditor.W(": choose what to do to the target."));
			if (line != null) text = GambitEditor.Join(line);
			else if (column == "cond") text = GambitEditor.ConditionHelp(rule.Condition, rule.ConditionParam);
			else text = GambitEditor.ActionHelp(rule);
			_prompt = line != null && GambitEditor.Pictures ? line : null;
			Menu.SetText("help", _prompt != null ? "" : text);
		}

		public override void OnFocus()
		{
			_moved = true;
			Describe();
		}

		public override bool OnPress()
		{
			(string column, int row) = At();
			if (row < 0) return false;
			Gambit rule = _slots[row];
			if (column == "on")
			{
				if (rule.IsEmpty) { Pick(row, action: false); return true; }
				rule.On = !rule.On;
				Save();
				Menu.SoundDecide();
				Fill();
				Describe();
				return true;
			}
			Pick(row, column == "act");
			return true;
		}

		private void Pick(int row, bool action)
		{
			GambitEditor.Slot = row;
			GambitEditor.PickingAction = action;
			GambitEditor.ReturnColumn = action ? "act" : "cond";
			GambitEditor.ReturnSlot = row;
			Menu.SoundDecide();
			Menu.Open("gambit-pick");
		}

		private void Save() => Gambits.Set(GambitEditor.Hero, _slots);

		public override bool OnKey(MenuKey key)
		{
			(string column, int row) = At();
			switch (key)
			{
				case MenuKey.L:
				case MenuKey.R:
				{
					List<PartyMember> heroes = GambitEditor.Heroes();
					if (heroes.Count < 2) { Menu.SoundBeep(); return true; }
					int at = Math.Max(0, heroes.FindIndex(m => m.Id == GambitEditor.Hero));
					at = (at + (key == MenuKey.R ? 1 : heroes.Count - 1)) % heroes.Count;
					GambitEditor.Hero = heroes[at].Id;
					Menu.Portrait = GambitEditor.Hero;   // the face follows: a portrait frame of the layout's, or the game's own
					Menu.SoundDecide();
					Fill();
					Describe();
					return true;
				}
				case MenuKey.X:
					if (row < 0 || _slots[row].IsEmpty) { Menu.SoundBeep(); return true; }
					_slots[row] = Gambit.Empty();
					Save();
					Menu.SoundCancel();
					Fill();
					Describe();
					return true;
				case MenuKey.Y:
					if (row <= 0 || _slots[row].IsEmpty) { Menu.SoundBeep(); return true; }
					(_slots[row - 1], _slots[row]) = (_slots[row], _slots[row - 1]);
					Save();
					Menu.SoundDecide();
					FocusSlot(column, row - 1);
					return true;
				case MenuKey.Up:
				case MenuKey.Down:
				{
					// Off the top or the bottom row (its neighbour that way is "dummy"): the rows scroll, and past the ends wrap round.
					bool moved = _moved;
					_moved = false;
					if (row < 0 || moved) return false;
					int onRow = row - GambitEditor.Top;
					if (key == MenuKey.Down && onRow == Rows - 1) { FocusSlot(column, (row + 1) % Gambits.Slots); return true; }
					if (key == MenuKey.Up && onRow == 0) { FocusSlot(column, (row + Gambits.Slots - 1) % Gambits.Slots); return true; }
					return false;
				}
			}
			return false;
		}
	}

	/// <summary>The picker: the conditions or the actions for the row being set.</summary>
	public sealed class GambitPickScreen : MenuBehaviour
	{
		private const int Rows = 10;
		private MenuList _list;
		private List<GambitEditor.Choice> _choices = new List<GambitEditor.Choice>();
		/// <summary>The actions' own list open: "magic" or "item" (Use Magic / Use Item); null for the first list.</summary>
		private string _sub;

		public override void OnOpen()
		{
			_paint = Paint;
			ModDraw.Overlay = _paint;
			int hero = GambitEditor.Hero, slot = GambitEditor.Slot;
			Menu.SetText("rules_title", GambitEditor.HeroName(hero) + " - Gambits");
			List<Gambit> slots = Gambits.Slotted(hero);
			for (int i = 0; i < Gambits.Slots; i++)
			{
				Gambit r = slots[i];
				Menu.SetText("rule" + i, (i + 1) + "  " + (r.IsEmpty ? "-" : GambitEditor.ConditionText(r) + "  >  " + GambitEditor.ActionText(r)));
				IMenuWidget w = Menu.Widget("rule" + i);
				if (w != null) w.Colour = i == slot ? MenuColour.Yellow : r.IsEmpty || !r.On ? MenuColour.Disabled : MenuColour.White;
			}
			_list = new MenuList(Menu, "opt", Rows, "page") { ColourOf = i => _choices[i].Colour, Wrap = true };
			_sub = null;
			// The cursor on what the row has now: a spell or an item on its list's entry.
			Gambit current = slots[slot];
			_choices = Choices();
			int at = GambitEditor.PickingAction
				? _choices.FindIndex(c => current.Action == "magic" || current.Action == "item" ? c.Opens == current.Action : !c.Remove && c.Opens == null && c.Key == current.Action && (current.Action != "cmd" || c.Param == current.ActionParam))
				: _choices.FindIndex(c => !c.Remove && c.Key == current.Condition && c.Param == current.ConditionParam);
			ShowList(at);
		}

		/// <summary>The conditions, or the actions that suit the rule's condition (its side) - the first list or Magic's / Item's, as the filter has them.</summary>
		private List<GambitEditor.Choice> Choices()
		{
			if (!GambitEditor.PickingAction) return GambitEditor.Conditions();
			Gambit rule = Gambits.Slotted(GambitEditor.Hero)[GambitEditor.Slot];
			GambitSide? side = Gambits.Conditions.TryGetValue(rule.Condition ?? "", out GambitCondition c) ? c.Side : null;
			return GambitEditor.Actions(GambitEditor.Hero, side, GambitEditor.OnlyUsable, _sub);
		}

		/// <summary>The choices on the rows, the cursor on one (the second - past Remove - when it is not there).</summary>
		private void ShowList(int at)
		{
			Menu.SetText("title", !GambitEditor.PickingAction ? "Conditions" : _sub == "magic" ? "Actions  >  Magic" : _sub == "item" ? "Actions  >  Item" : "Actions");
			_list.Items = _choices.Select(c => c.Name).ToList();
			if (at < 0) at = _sub != null ? 0 : Math.Min(1, _choices.Count - 1);
			at = Math.Max(0, at);
			_list.Top = at / Rows * Rows;
			_list.Show();
			Menu.Focus("opt" + (at % Rows));
			Describe();
		}

		// The prompt lines drawn with the pad's pictures (null: words in the frames' own text).
		private List<GambitEditor.Seg> _helpLine, _pageLine;

		private Action<OpenFF.DrawList> _paint;

		private void Paint(OpenFF.DrawList d)
		{
			if (_helpLine != null) GambitEditor.DrawPrompt(d, Menu.Widget("help"), _helpLine, false, OpenFF.Color.White);
			if (_pageLine != null) GambitEditor.DrawPrompt(d, Menu.Widget("page"), _pageLine, false, OpenFF.Color.White);
		}

		public override void OnClose()
		{
			if (ModDraw.Overlay == _paint) ModDraw.Overlay = null;
		}

		private void Describe()
		{
			int index = _list.IndexAt(Menu.Focused);
			string help = index >= 0 ? _choices[index].Help : "";
			bool pictures = GambitEditor.Pictures;
			_helpLine = null;
			if (_choices.Count == 0)
			{
				string nothing = "Nothing " + GambitEditor.HeroName(GambitEditor.Hero) + " can use here yet.   ";
				List<GambitEditor.Seg> none = GambitEditor.Line(GambitEditor.W(nothing), GambitEditor.B(3), GambitEditor.W(": show all"));
				help = GambitEditor.Join(none);
				if (pictures) _helpLine = none;
			}
			Menu.SetText("help", _helpLine != null ? "" : help);
			// The page (the list writes "2 / 5" there), with the pages' keys, and the filter of Magic's and Item's lists.
			var pageLine = new List<GambitEditor.Seg>();
			if (_sub != null) { pageLine.Add(GambitEditor.B(3)); pageLine.Add(GambitEditor.W(": " + (GambitEditor.OnlyUsable ? "show all" : "only usable") + (_list.Pages > 1 ? "     " : ""))); }
			if (_list.Pages > 1) { pageLine.Add(GambitEditor.B(4)); pageLine.Add(GambitEditor.W(" / ")); pageLine.Add(GambitEditor.B(5)); pageLine.Add(GambitEditor.W(":  " + (_list.Top / _list.Rows + 1) + " / " + _list.Pages)); }
			_pageLine = pictures && pageLine.Count > 0 ? pageLine : null;
			Menu.SetText("page", _pageLine != null ? "" : GambitEditor.Join(pageLine));
		}

		public override void OnFocus()
		{
			_list.OnFocus();
			Describe();
		}

		public override bool OnKey(MenuKey key)
		{
			if (key == MenuKey.Y && _sub != null)
			{
				// The filter: everything the game has (what the hero cannot use now greyed), or only the usable. The cursor stays on its choice if it is still there.
				int index = _list.IndexAt(Menu.Focused);
				GambitEditor.Choice was = index >= 0 ? _choices[index] : null;
				GambitEditor.OnlyUsable = !GambitEditor.OnlyUsable;
				_choices = Choices();
				Menu.SoundDecide();
				ShowList(was == null ? -1 : _choices.FindIndex(c => c.Key == was.Key && c.Param == was.Param));
				return true;
			}
			if (!_list.OnKey(key)) return false;
			Describe();
			return true;
		}

		public override bool OnPress()
		{
			int index = _list.IndexAt(Menu.Focused);
			if (index < 0) { Menu.SoundBeep(); return true; }
			GambitEditor.Choice choice = _choices[index];
			if (choice.Blocked) { Menu.SoundBeep(); return true; }
			List<Gambit> slots = Gambits.Slotted(GambitEditor.Hero);
			Gambit rule = slots[GambitEditor.Slot];
			if (choice.Opens != null)
			{
				// Use Magic / Use Item: its own list, the cursor on the rule's spell or item if it has one.
				_sub = choice.Opens;
				_choices = Choices();
				Menu.SoundDecide();
				ShowList(rule.Action == _sub ? _choices.FindIndex(c => c.Param == rule.ActionParam) : -1);
				return true;
			}
			if (choice.Remove) rule = Gambit.Empty();
			else
			{
				if (rule.IsEmpty) rule = new Gambit { On = true, Condition = "", Action = "" };
				if (GambitEditor.PickingAction) { rule.Action = choice.Key; rule.ActionParam = choice.Param; }
				else { rule.Condition = choice.Key; rule.ConditionParam = choice.Param; }
			}
			slots[GambitEditor.Slot] = rule;
			Gambits.Set(GambitEditor.Hero, slots);
			Menu.SoundDecide();
			// A new rule's condition set, the cursor goes on to its action; otherwise back where it was.
			if (!GambitEditor.PickingAction && !choice.Remove && string.IsNullOrEmpty(rule.Action)) GambitEditor.ReturnColumn = "act";
			else if (choice.Remove) GambitEditor.ReturnColumn = "on";
			Menu.Open("gambits");
			return true;
		}

		public override bool OnCancel()
		{
			Menu.SoundCancel();
			if (_sub != null)
			{
				// Out of Magic's or Item's list: back to the first, on its entry.
				string was = _sub;
				_sub = null;
				_choices = Choices();
				ShowList(_choices.FindIndex(c => c.Opens == was));
				return true;
			}
			Menu.Open("gambits");
			return true;
		}
	}
}
