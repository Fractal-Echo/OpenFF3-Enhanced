using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using OpenFF.Platform;
using OpenFF.Resources;

internal static partial class GlobalScope
{
	public static partial class btl
	{
		public class Cursor
		{
			public enum CURSOR_TYPE
			{
				COMMAND,
				TARGET,
				TARGET_0,
				TARGET_1,
				TARGET_2,
				TARGET_3,
				TARGET_4,
				TARGET_5,
				TARGET_6,
				TARGET_7,
				TARGET_8,
				TARGET_9,
				TARGET_10,
				TARGET_11,
				TARGET_12,
				TARGET_W,
				TARGET_W0,
				TARGET_W1,
				TARGET_W2,
				TARGET_W3,
				TARGET_W4,
				TARGET_W5,
				TARGET_W6,
				TARGET_W7,
				TARGET_W8,
				TARGET_W9,
				TARGET_W10,
				TARGET_W11,
				TARGET_W12,
				CURSOR_TYPE_MAX
			}

			public enum CURSOR_STATE
			{
				ACTIVE,
				PASSIVE,
				CURSOR_STATE_MAX
			}

			public const CURSOR_TYPE COMMAND = CURSOR_TYPE.COMMAND;

			public const CURSOR_TYPE TARGET = CURSOR_TYPE.TARGET;

			public const CURSOR_TYPE TARGET_0 = CURSOR_TYPE.TARGET_0;

			public const CURSOR_TYPE TARGET_1 = CURSOR_TYPE.TARGET_1;

			public const CURSOR_TYPE TARGET_2 = CURSOR_TYPE.TARGET_2;

			public const CURSOR_TYPE TARGET_3 = CURSOR_TYPE.TARGET_3;

			public const CURSOR_TYPE TARGET_4 = CURSOR_TYPE.TARGET_4;

			public const CURSOR_TYPE TARGET_5 = CURSOR_TYPE.TARGET_5;

			public const CURSOR_TYPE TARGET_6 = CURSOR_TYPE.TARGET_6;

			public const CURSOR_TYPE TARGET_7 = CURSOR_TYPE.TARGET_7;

			public const CURSOR_TYPE TARGET_8 = CURSOR_TYPE.TARGET_8;

			public const CURSOR_TYPE TARGET_9 = CURSOR_TYPE.TARGET_9;

			public const CURSOR_TYPE TARGET_10 = CURSOR_TYPE.TARGET_10;

			public const CURSOR_TYPE TARGET_11 = CURSOR_TYPE.TARGET_11;

			public const CURSOR_TYPE TARGET_12 = CURSOR_TYPE.TARGET_12;

			public const CURSOR_TYPE TARGET_W = CURSOR_TYPE.TARGET_W;

			public const CURSOR_TYPE TARGET_W0 = CURSOR_TYPE.TARGET_W0;

			public const CURSOR_TYPE TARGET_W1 = CURSOR_TYPE.TARGET_W1;

			public const CURSOR_TYPE TARGET_W2 = CURSOR_TYPE.TARGET_W2;

			public const CURSOR_TYPE TARGET_W3 = CURSOR_TYPE.TARGET_W3;

			public const CURSOR_TYPE TARGET_W4 = CURSOR_TYPE.TARGET_W4;

			public const CURSOR_TYPE TARGET_W5 = CURSOR_TYPE.TARGET_W5;

			public const CURSOR_TYPE TARGET_W6 = CURSOR_TYPE.TARGET_W6;

			public const CURSOR_TYPE TARGET_W7 = CURSOR_TYPE.TARGET_W7;

			public const CURSOR_TYPE TARGET_W8 = CURSOR_TYPE.TARGET_W8;

			public const CURSOR_TYPE TARGET_W9 = CURSOR_TYPE.TARGET_W9;

			public const CURSOR_TYPE TARGET_W10 = CURSOR_TYPE.TARGET_W10;

			public const CURSOR_TYPE TARGET_W11 = CURSOR_TYPE.TARGET_W11;

			public const CURSOR_TYPE TARGET_W12 = CURSOR_TYPE.TARGET_W12;

			public const CURSOR_TYPE CURSOR_TYPE_MAX = CURSOR_TYPE.CURSOR_TYPE_MAX;

			public static ushort MOVE_CURSOR = 0;

			public static ushort STOP_CURSOR = 3;

			private sys2d.Sprite3d[] cursor_ = new sys2d.Sprite3d[29];

			public void setup()
			{
				changeGlobalDirectory();
				cursor_[0].Load2(sys2d.DS2D_OBJ_PLANE.DS2D_OBJ_PLANE_MAIN3D, "icon_yubi");
				for (int i = 1; i < 29; i++)
				{
					cursor_[i].copy(cursor_[0]);
				}
				for (int i = 0; i < 29; i++)
				{
					cursor_[i].IsHand = i >= 1 && i <= 13;   // PORT: the hands on a hero or foe stay where they are; the command and name hands belong to the menus the second screen shows
					cursor_[i].SetShow(show: false);
					sys2d.DS2DManager.d2dGetInstance().d2dAddSprite(cursor_[i]);
				}
			}

			public void cleanup()
			{
				for (int i = 0; i < 29; i++)
				{
					sys2d.DS2DManager.d2dGetInstance().d2dDeleteSprite(cursor_[i]);
					cursor_[i].Release();
				}
			}

			/// <summary>PORT: how far left (480-wide screen units) the hand stands from a party member's own spot, so its fingertip lands on the character instead of past them.</summary>
			private const int PlayerHandShift = 10;

			public void setPosition3Dto2D(int type, VecFx32 pos, int shiftX = 0)
			{
				NNS_G3dWorldPosToScrPos(pos, out var px, out var py);
				px -= shiftX;
				px = MATH_MAX(px, 240 - LCD_WIDTH / 2 + 16);
				px = MATH_MIN(px, 240 + LCD_WIDTH / 2);
				py = MATH_MAX(py, 160 - LCD_HEIGHT / 2 + 8);
				py = MATH_MIN(py, 160 + LCD_HEIGHT / 2 - 8);
				setPosition(type, px, py);
			}

			public void setPositionCommand(int type, int line)
			{
				setPosition(type, CommandCursorPosition(line));
			}

			/// <summary>PORT: the name hands that are kept hidden (Reduce clutter in battle, aimed at a foe, whose own hand is the pointer).</summary>
			private readonly bool[] quiet_ = new bool[29];

			/// <summary>PORT: the foe's name in the help bar at the top (Reduce clutter in battle), in place of a name list.</summary>
			/// <summary>PORT: how wide the name bar is (screen units at the game's size): wide enough for any foe's name, and well clear of the buttons along the top.</summary>
			private const int NameBarWidth = 220;

			/// <summary>PORT: the wider bar used while any foe has been scanned, for "name  HP n/n".</summary>
			private const int ScannedBarWidth = 330;

			private static string _scannedText;

			private static bool _barWide;

			/// <summary>PORT: the width the name bar was made at, so a longer or shorter name makes it again.</summary>
			private static int _barWidth;

			/// <summary>PORT: the name bar only as wide as its words need (at the game's size, before the menu size), never wider than max.</summary>
			private static int FitWidth(string text, int max)
			{
				try
				{
					float k = OpenFF.Client.BattleSizing.Letters / OpenFF.Client.BattleSizing.Box;
					int w = (int)Math.Ceiling(getStringWidth(text ?? "", 12) * k) + 28;
					return Math.Max(60, Math.Min(max, w));
				}
				catch (Exception) { return max; }
			}

			private static void showTargetName(BattleMonster monster)
			{
				int nameId = monster.monster().nameId();
				string hp = monster.ScannedHp();
				if (hp == null) { _scannedText = null; showTargetName(nameId); return; }
				// A foe read with Libra: its name and its HP, on the one bar.
				string text = (dgs.msg.CMessageSys.getInstance().Main().getMessage((uint)nameId) ?? "") + "  HP " + hp;
				HelpWindow help = Battle2DManager.instance().helpWindow();
				int width = FitWidth(text, ScannedBarWidth);
				if (_scannedText == text && help.messageId() == 0 && help.isActive() && _barWidth == width) return;
				if (help.isActive() && (!_barWide || _barWidth != width)) help.releaseHelpWindow();   // made at another width: made again to fit
				if (help.isActive())
				{
					if (help.isCreate()) { help.updateMessage(text); _scannedText = text; }   // else the window is still opening: the next frame
				}
				else
				{
					help.setMsdHandle(0);
					help.createNameWindow(text, width);
					_scannedText = text;
					_barWide = true;
					_barWidth = width;
				}
			}

			private static void showTargetName(int nameId)
			{
				HelpWindow help = Battle2DManager.instance().helpWindow();
				int width = FitWidth(dgs.msg.CMessageSys.getInstance().Main().getMessage((uint)nameId) ?? "", NameBarWidth);
				if (help.messageId() == nameId && help.isActive() && _barWidth == width) return;
				if (help.isActive() && (_barWide || _barWidth != width)) help.releaseHelpWindow();   // made for another name's length: made again to fit
				if (help.isActive())
				{
					if (help.isCreate()) help.updateMessage(nameId, 0);   // else the window is still opening: the next frame
				}
				else
				{
					help.setMsdHandle(0);
					help.createNameWindow(nameId, width);
					_barWide = false;
					_barWidth = width;
				}
			}

			private static void clearTargetName()
			{
				HelpWindow help = Battle2DManager.instance().helpWindow();
				if (help.isActive()) help.releaseHelpWindow();
			}

			public void setPositionTargetMonster(int type, BattleMonster monster)
			{
				OpenFF.Client.TurnOrder.Aim(type, monster);   // PORT: the turn order bar points at who the hand is on
				if (OpenFF.Client.Qol.BattleDeclutter)
				{
					quiet_[type] = true;
					cursor_[type].SetShow(false);
					if (type == 15) showTargetName(monster);
					return;
				}
				quiet_[type] = false;
				sys2d.Window window = monster.targetWindow();
				NNSG2dFVec2 pos = new NNSG2dFVec2(4096 * NameHandX(type, window.GetPositionUL().vx), 4096 * window.GetPositionCC().vy);
				setPosition(type, pos);
			}

			public void setPositionTargetPlayer(int type, BaseBattleCharacter player)
			{
				OpenFF.Client.TurnOrder.Aim(type, player);
				BattlePlayer battlePlayer = static_cast<BattlePlayer>(player);
				quiet_[type] = false;
				if (OpenFF.Client.Qol.BattleDeclutter)
				{
					// No list of names: the hand stands on the hero's line of the party menu.
					if (type == 15) clearTargetName();
					int back = OpenFF.Client.SteamLayout.Active ? OpenFF.Client.SteamCells.CellRight(cursor_[type], STOP_CURSOR, 8) + OpenFF.Client.SteamLayout.MENU_GAP : 0;
					(int px, int py) = OpenFF.Client.BattleHud.PartyHand(battlePlayer.battleCharacterId(), back);
					setPosition(type, px, py);
					cursor_[type].SetShow(true);
					return;
				}
				sys2d.Window window = battlePlayer.targetWindow();
				NNSG2dFVec2 pos = new NNSG2dFVec2(4096 * NameHandX(type, window.GetPositionUL().vx), 4096 * window.GetPositionCC().vy);
				setPosition(type, pos);
			}

			/// <summary>PORT: where the hand stands on a target's name window (menu.TargetWindow writes the name 8 in): the phone's 8,
			/// its fingertip on the name's first letter with Steam's wider hand - on Steam's layouts the hand ends a gap before the
			/// name, as the menus' hands do.</summary>
			private int NameHandX(int type, int windowLeft)
			{
				if (!OpenFF.Client.SteamLayout.Active)
				{
					return windowLeft + OpenFF.Client.BattleSizing.TargetTextX;
				}
				return windowLeft + OpenFF.Client.BattleSizing.TargetTextX - OpenFF.Client.SteamCells.CellRight(cursor_[type], STOP_CURSOR, 8) - OpenFF.Client.SteamLayout.MENU_GAP;
			}

			/// <summary>PORT: the hand that stands on the All / Group button along the top has no button to stand on when the menu's Touch buttons is off (the buttons are not drawn), so it is kept hidden - the heroes' or foes' own hands show who is aimed at.</summary>
			private void HideCornerHand(int type)
			{
				quiet_[type] = !OpenFF.Client.Qol.TouchButtons;
				if (quiet_[type]) cursor_[type].SetShow(false);
			}

			public void setPositionTargetAll(int type)
			{
				if (OpenFF.Client.Qol.BattleDeclutter && type == 15) clearTargetName();
				(int ax, int ay) = OpenFF.Client.BattleSizing.TargetCornerHand(320);
				setPosition(type, ax, ay);
				HideCornerHand(type);
			}

			public void setPositionTargetGroup(int type)
			{
				(int gx, int gy) = OpenFF.Client.BattleSizing.TargetCornerHand(240);
				setPosition(type, gx, gy);
				HideCornerHand(type);
			}

			/// <summary>PORT: how far left (screen units) the hand stands from a foe when there is no name list, so it is not over the foe.</summary>
			private const int FoeHandShift = 14;

			/// <summary>PORT: with the camera behind the party the hand on a hero is left off: the heroes stand in a row across the screen, so left / right would seem to be the keys to move between them, but it is up / down (the party menu's hand and the turn order bar, which stay, point the same way).</summary>
			private void HeroHand(int type)
			{
				quiet_[type] = OpenFF.Client.AutoBattle.BehindParty;
				if (quiet_[type]) cursor_[type].SetShow(false);
			}

			public void setPositionMonster(int type, BattleMonster monster)
			{
				quiet_[type] = false;
				VecFx32 vecFx = new VecFx32();
				VecFx32 vecFx2 = new VecFx32();
				characterMng.getPosition(monster.characterMngId(), vecFx2);
				vecFx.x = 4096 * mon.MonsterManager.instance().offset(monster.monsterId()).cursorPosition()
					.x;
				vecFx.y = 4096 * mon.MonsterManager.instance().offset(monster.monsterId()).cursorPosition()
					.y;
				vecFx.z = 4096 * mon.MonsterManager.instance().offset(monster.monsterId()).cursorPosition()
					.z;
				VEC_Add(vecFx2, vecFx, vecFx2);
				setPosition3Dto2D(type, vecFx2, OpenFF.Client.Qol.BattleDeclutter ? FoeHandShift : 0);
			}

			public void setPositionPlayer(int type, BaseBattleCharacter player)
			{
				VecFx32 vecFx = new VecFx32();
				characterMng.getPosition(player.characterMngId(), vecFx);
				VEC_Add(vecFx, CursorOffset, vecFx);
				setPosition3Dto2D(type, vecFx, PlayerHandShift);
				HeroHand(type);
			}

			public void setPositionPlayerAll(BattleParty party, int recover)
			{
				for (int i = 0; i < 4; i++)
				{
					if (recover == 0)
					{
						if (!party.battlePlayer(i).isBattle())
						{
							continue;
						}
					}
					else if (!party.battlePlayer(i).isEnable())
					{
						continue;
					}
					if (!party.battlePlayer(i).flag(PLAYER_FLAG.PF_JUMP))
					{
						VecFx32 vecFx = new VecFx32();
						characterMng.getPosition(party.battlePlayer(i).characterMngId(), vecFx);
						VEC_Add(vecFx, CursorOffset, vecFx);
						int type = 2 + party.battlePlayer(i).battleCharacterId();
						setPosition3Dto2D(type, vecFx, PlayerHandShift);
						HeroHand(type);
						plural(type);
						type = 16 + party.battlePlayer(i).battleCharacterId();
						setPositionTargetPlayer(type, party.battlePlayer(i));
						plural(type);
					}
				}
			}

			public void setPositionMonsterAll(BattleMonsterParty monsterParty)
			{
				for (int i = 0; i < 6; i++)
				{
					if (monsterParty.battleMonster(i).isBattle())
					{
						int type = 2 + monsterParty.battleMonster(i).battleCharacterId();
						setPositionMonster(type, monsterParty.battleMonster(i));
						plural(type);
						type = 16 + monsterParty.battleMonster(i).battleCharacterId();
						setPositionTargetMonster(type, monsterParty.battleMonster(i));
						plural(type);
					}
				}
			}

			public void setPositionMonsterGroup(BattleMonsterParty monsterParty, int monsterId)
			{
				for (int i = 0; i < 6; i++)
				{
					if (monsterParty.battleMonster(i).isBattle() && monsterParty.battleMonster(i).monsterId() == monsterId)
					{
						int type = 2 + monsterParty.battleMonster(i).battleCharacterId();
						setPositionMonster(type, monsterParty.battleMonster(i));
						plural(type);
						type = 16 + monsterParty.battleMonster(i).battleCharacterId();
						setPositionTargetMonster(type, monsterParty.battleMonster(i));
						plural(type);
					}
				}
			}

			public void nondisplayAll()
			{
				for (int i = 0; i < 29; i++)
				{
					hidden(i);
				}
			}

			public void setAnimation(int type, bool flag)
			{
				cursor_[type].SetAnimation(flag);
			}

			public void active(int type)
			{
				cursor_[type].SetCell(MOVE_CURSOR);
				cursor_[type].SetAlpha(31);
				setAnimation(type, flag: true);
				setShow(type, show: true);
			}

			public void passive(int type)
			{
				cursor_[type].SetCell(STOP_CURSOR);
				cursor_[type].SetAlpha(31);
				setAnimation(type, flag: false);
				setShow(type, show: true);
			}

			public void plural(int type)
			{
				cursor_[type].SetCell(MOVE_CURSOR);
				cursor_[type].SetAlpha(16);
				setAnimation(type, flag: false);
				setShow(type, show: true);
			}

			public void hidden(int type)
			{
				OpenFF.Client.TurnOrder.Unaim(type);
				cursor_[type].SetCell(MOVE_CURSOR);
				cursor_[type].SetAlpha(31);
				setAnimation(type, flag: false);
				setShow(type, show: false);
			}

			public Cursor()
			{
				for (int i = 0; i < cursor_.Length; i++)
				{
					cursor_[i] = new sys2d.Sprite3d();
				}
			}

			public sys2d.Sprite3d cell(int type)
			{
				return cursor_[type];
			}

			public void setPosition(int type, int x, int y)
			{
				cursor_[type].SetPositionI(x, y);
			}

			public void setPosition(int type, NNSG2dFVec2 pos)
			{
				cursor_[type].SetPosition(pos);
			}

			public NNSG2dFVec2 position(int type)
			{
				return cursor_[type].GetPosition();
			}

			public void setShow(int type, bool show)
			{
				cursor_[type].SetShow(show && !quiet_[type]);
			}

			public bool isShow(int type)
			{
				return cursor_[type].IsShow();
			}
		}
	}
}
