// The client's own look, for what is not the game's: the menu (PauseMenu), the name entry's
// keys (TextEntry), the mod list. Modern and crisp - the game's window blue so it does not
// feel foreign, TrueType at the window's resolution, rounded key plates, button glyphs in
// the pad's own language (Cross / Circle / Square / Triangle on a PlayStation pad, A / B / X
// / Y on the rest). Everything is laid out in the game's 800x480 text space and scaled to
// the viewport, in two passes: shapes through a SpriteBatch, then text through the game's
// Graphics (which is TrueType when a face is loaded).

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace OpenFF.Client
{
	using Color = Microsoft.Xna.Framework.Color;

	internal static class Ui
	{
		public const float W = 800f, H = 480f;

		// The palette: the game's window blue and its light frame, an amber for what is selected.
		public static readonly Color Dim = new Color(0, 0, 0, 150);
		public static readonly Color Panel = new Color(16, 30, 72, 238);
		public static readonly Color PanelEdge = new Color(205, 214, 236, 255);
		public static readonly Color Plate = new Color(38, 58, 122, 255);
		public static readonly Color PlateEdge = new Color(70, 96, 170, 255);
		public static readonly Color Lit = new Color(238, 206, 96, 255);
		public static readonly Color LitEdge = new Color(255, 240, 190, 255);
		public static readonly Color Text = Color.White;
		public static readonly Color TextOnLit = new Color(28, 24, 10, 255);
		public static readonly Color Muted = new Color(168, 180, 208, 255);
		public static readonly Color Accent = new Color(255, 220, 120, 255);

		private static Texture2D _pixel, _disc, _round;
		private static GraphicsDevice _device;

		/// <summary>A text-space rectangle in viewport pixels.</summary>
		public static Rectangle Scale(Rectangle r, Viewport v)
		{
			float sx = v.Width / W, sy = v.Height / H;
			return new Rectangle((int)Math.Round(r.X * sx), (int)Math.Round(r.Y * sy), (int)Math.Round(r.Width * sx), (int)Math.Round(r.Height * sy));
		}

		public static void Ensure(GraphicsDevice device)
		{
			if (_device != device || _pixel == null || _pixel.IsDisposed)
			{
				_device = device;
				_pixel = new Texture2D(device, 1, 1);
				_pixel.SetData(new[] { Color.White });
				_disc = MakeDisc(device, 64);
				_round = MakeRound(device, 128, 32);
			}
		}

		/// <summary>A filled, anti-aliased disc (a pad button's face).</summary>
		private static Texture2D MakeDisc(GraphicsDevice device, int size)
		{
			Color[] px = new Color[size * size];
			float c = (size - 1) / 2f, r = size / 2f - 1.5f;
			for (int y = 0; y < size; y++)
				for (int x = 0; x < size; x++)
				{
					float d = (float)Math.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
					float a = Math.Clamp(r + 0.5f - d, 0f, 1f);
					px[y * size + x] = Color.White * a;
				}
			Texture2D t = new Texture2D(device, size, size);
			t.SetData(px);
			return t;
		}

		/// <summary>A rounded square of which the corners are drawn: nine-sliced into a plate with soft corners. Large, anti-aliased by
		/// 4 x 4 samples a texel, with mipmaps - drawn small (a button's corner) or large (a window's) its edge stays smooth.</summary>
		private static Texture2D MakeRound(GraphicsDevice device, int size, int radius)
		{
			Color[] px = new Color[size * size];
			for (int y = 0; y < size; y++)
				for (int x = 0; x < size; x++)
				{
					float cover = 0f;
					for (int sy = 0; sy < 4; sy++)
						for (int sx = 0; sx < 4; sx++)
						{
							float fx = x + (sx + 0.5f) / 4f, fy = y + (sy + 0.5f) / 4f;
							float dx = Math.Max(Math.Max(radius - fx, fx - (size - radius)), 0);
							float dy = Math.Max(Math.Max(radius - fy, fy - (size - radius)), 0);
							if (dx * dx + dy * dy <= (float)radius * radius) cover += 1f / 16f;
						}
					px[y * size + x] = Color.White * cover;
				}
			int levels = 1;
			for (int n = size; n > 1; n >>= 1) levels++;
			Texture2D t = new Texture2D(device, size, size, true, SurfaceFormat.Color);
			t.SetData(0, null, px, 0, px.Length);
			Color[] prev = px;
			for (int level = 1, n = size / 2; level < levels; level++, n /= 2)
			{
				Color[] next = new Color[n * n];
				int pn = n * 2;
				for (int y = 0; y < n; y++)
					for (int x = 0; x < n; x++)
					{
						Color c0 = prev[(2 * y) * pn + 2 * x], c1 = prev[(2 * y) * pn + 2 * x + 1], c2 = prev[(2 * y + 1) * pn + 2 * x], c3 = prev[(2 * y + 1) * pn + 2 * x + 1];
						next[y * n + x] = new Color((c0.R + c1.R + c2.R + c3.R + 2) / 4, (c0.G + c1.G + c2.G + c3.G + 2) / 4, (c0.B + c1.B + c2.B + c3.B + 2) / 4, (c0.A + c1.A + c2.A + c3.A + 2) / 4);
					}
				t.SetData(level, null, next, 0, next.Length);
				prev = next;
			}
			return t;
		}

		// ---- shapes (inside a SpriteBatch.Begin/End) ----

		public static void Fill(SpriteBatch b, Rectangle r, Color colour) => b.Draw(_pixel, r, colour);

		public static void Frame(SpriteBatch b, Rectangle r, Color colour, int t = 1)
		{
			b.Draw(_pixel, new Rectangle(r.X, r.Y, r.Width, t), colour);
			b.Draw(_pixel, new Rectangle(r.X, r.Bottom - t, r.Width, t), colour);
			b.Draw(_pixel, new Rectangle(r.X, r.Y, t, r.Height), colour);
			b.Draw(_pixel, new Rectangle(r.Right - t, r.Y, t, r.Height), colour);
		}

		/// <summary>A plate with rounded corners: the middle and the four edges as plain fills, the corners from the round texture.</summary>
		public static void RoundPlate(SpriteBatch b, Rectangle r, Color colour, Viewport v, float radius = 8f)
			=> RoundPlatePx(b, r, colour, Math.Max(2, (int)Math.Round(radius * v.Width / W)));

		/// <summary>The same with the corner's radius in screen pixels, so plates drawn one inside another can keep their corners concentric.</summary>
		public static void RoundPlatePx(SpriteBatch b, Rectangle r, Color colour, int cr)
		{
			cr = Math.Max(1, Math.Min(cr, Math.Min(r.Width, r.Height) / 2));
			int s = _round.Width, q = s / 4;   // the texture's corner is a quarter of it
			// Corners.
			b.Draw(_round, new Rectangle(r.X, r.Y, cr, cr), new Rectangle(0, 0, q, q), colour);
			b.Draw(_round, new Rectangle(r.Right - cr, r.Y, cr, cr), new Rectangle(s - q, 0, q, q), colour);
			b.Draw(_round, new Rectangle(r.X, r.Bottom - cr, cr, cr), new Rectangle(0, s - q, q, q), colour);
			b.Draw(_round, new Rectangle(r.Right - cr, r.Bottom - cr, cr, cr), new Rectangle(s - q, s - q, q, q), colour);
			// Edges and the middle.
			b.Draw(_pixel, new Rectangle(r.X + cr, r.Y, r.Width - 2 * cr, cr), colour);
			b.Draw(_pixel, new Rectangle(r.X + cr, r.Bottom - cr, r.Width - 2 * cr, cr), colour);
			b.Draw(_pixel, new Rectangle(r.X, r.Y + cr, r.Width, r.Height - 2 * cr), colour);
		}

		/// <summary>A key or button plate, lit or not.</summary>
		public static void Key(SpriteBatch b, Rectangle textSpace, bool lit, Viewport v)
		{
			Rectangle r = Scale(textSpace, v);
			RoundPlate(b, new Rectangle(r.X, r.Y + 1, r.Width, r.Height), lit ? LitEdge : PlateEdge, v);
			RoundPlate(b, new Rectangle(r.X + 1, r.Y, r.Width - 2, r.Height - 2), lit ? Lit : Plate, v);
		}

		/// <summary>The whole panel: a dim over the game, the plate, its frame.</summary>
		public static void PanelPlate(SpriteBatch b, Rectangle textSpace, Viewport v, bool dim = true)
		{
			if (dim) { Fill(b, new Rectangle(0, 0, v.Width, v.Height), Dim); WideScreen.DimAlpha = 150; }   // WideScreen.Leave dims the sides of a wide window too
			Rectangle r = Scale(textSpace, v);
			RoundPlate(b, new Rectangle(r.X - 2, r.Y - 2, r.Width + 4, r.Height + 4), PanelEdge, v);
			RoundPlate(b, r, Panel, v);
		}

		/// <summary>The disc of a pad button's glyph at a text-space point (its centre) and size.</summary>
		public static void GlyphDisc(SpriteBatch b, float cx, float cy, float size, Color colour, Viewport v)
		{
			float sx = v.Width / W, sy = v.Height / H;
			Rectangle r = new Rectangle((int)Math.Round((cx - size / 2) * sx), (int)Math.Round((cy - size / 2) * sy), (int)Math.Round(size * sx), (int)Math.Round(size * sy));
			b.Draw(_disc, r, colour);
		}

		// ---- text (between Graphics.DrawStringStart / End) ----

		/// <summary>The height a line of text at a nominal size takes, in text space (the face is drawn at twice the nominal size).</summary>
		public static float LineHeight(int size) => size * TrueTypeText.SizeFactor * 1.15f;

		public static float Width(GlobalScope.Graphics g, string text, int size) => TrueTypeText.Enabled ? TrueTypeText.Width(text, size) : g.StringWidth(text, size);

		/// <summary>Text centred in a text-space rectangle.</summary>
		public static void Centred(GlobalScope.Graphics g, string text, Rectangle r, int size, Color colour)
		{
			float w = Width(g, text, size), h = LineHeight(size);
			g.SetColor(colour.R, colour.G, colour.B, colour.A);
			g.DrawString(text, r.X + (r.Width - w) / 2f, r.Y + (r.Height - h) / 2f + size * 0.1f, size);
		}

		/// <summary>Text at a point, its left edge there, vertically centred on a line of the given height.</summary>
		public static void Left(GlobalScope.Graphics g, string text, float x, float top, float height, int size, Color colour)
		{
			g.SetColor(colour.R, colour.G, colour.B, colour.A);
			g.DrawString(text, x, top + (height - LineHeight(size)) / 2f + size * 0.1f, size);
		}

		// ---- icons, drawn from geometry at the pixel size asked (crisp at any window size) ----
		//
		// What an SVG set would give, without a parser: each icon is a few anti-aliased strokes
		// or a filled polygon, rasterised once per size and kept. Add one by adding a case.

		public enum Icon { Cross, Circle, Square, Triangle, Menu, Up, Down, Left, Right, Shift, Backspace, Check }

		private static readonly System.Collections.Generic.Dictionary<(Icon, int), Texture2D> _icons = new System.Collections.Generic.Dictionary<(Icon, int), Texture2D>();

		/// <summary>The icon as a white texture of the given pixel size (tint it when drawing).</summary>
		public static Texture2D IconTexture(Icon icon, int px)
		{
			px = Math.Max(8, px);
			if (_icons.TryGetValue((icon, px), out Texture2D have) && !have.IsDisposed) return have;
			float[] a = new float[px * px];
			float s = px, c = (px - 1) / 2f, t = Math.Max(1.2f, px * 0.11f), mt = Math.Max(1.4f, px * 0.14f);   // stroke width; the PlayStation marks are drawn bolder
			switch (icon)
			{
				case Icon.Cross:
					Stroke(a, px, c - s * 0.22f, c - s * 0.22f, c + s * 0.22f, c + s * 0.22f, mt);
					Stroke(a, px, c + s * 0.22f, c - s * 0.22f, c - s * 0.22f, c + s * 0.22f, mt);
					break;
				case Icon.Circle:
					Ring(a, px, c, c, s * 0.25f, mt);
					break;
				case Icon.Square:
					Stroke(a, px, c - s * 0.22f, c - s * 0.22f, c + s * 0.22f, c - s * 0.22f, mt);
					Stroke(a, px, c + s * 0.22f, c - s * 0.22f, c + s * 0.22f, c + s * 0.22f, mt);
					Stroke(a, px, c + s * 0.22f, c + s * 0.22f, c - s * 0.22f, c + s * 0.22f, mt);
					Stroke(a, px, c - s * 0.22f, c + s * 0.22f, c - s * 0.22f, c - s * 0.22f, mt);
					break;
				case Icon.Triangle:
					Stroke(a, px, c, c - s * 0.31f, c + s * 0.30f, c + s * 0.22f, mt);
					Stroke(a, px, c + s * 0.30f, c + s * 0.22f, c - s * 0.30f, c + s * 0.22f, mt);
					Stroke(a, px, c - s * 0.30f, c + s * 0.22f, c, c - s * 0.31f, mt);
					break;
				case Icon.Menu:
					for (int i = -1; i <= 1; i++) Stroke(a, px, c - s * 0.26f, c + i * s * 0.2f, c + s * 0.26f, c + i * s * 0.2f, t);
					break;
				case Icon.Up: Fill(a, px, (c, c - s * 0.28f), (c + s * 0.3f, c + s * 0.2f), (c - s * 0.3f, c + s * 0.2f)); break;
				case Icon.Down: Fill(a, px, (c, c + s * 0.28f), (c - s * 0.3f, c - s * 0.2f), (c + s * 0.3f, c - s * 0.2f)); break;
				case Icon.Left: Fill(a, px, (c - s * 0.28f, c), (c + s * 0.2f, c - s * 0.3f), (c + s * 0.2f, c + s * 0.3f)); break;
				case Icon.Right: Fill(a, px, (c + s * 0.28f, c), (c - s * 0.2f, c + s * 0.3f), (c - s * 0.2f, c - s * 0.3f)); break;
				case Icon.Shift:
					// An arrow head over a short stem, outlined.
					Fill(a, px, (c, c - s * 0.32f), (c + s * 0.3f, c + s * 0.02f), (c - s * 0.3f, c + s * 0.02f));
					Stroke(a, px, c, c, c, c + s * 0.3f, t * 1.8f);
					break;
				case Icon.Check:
					Stroke(a, px, c - s * 0.28f, c + s * 0.02f, c - s * 0.08f, c + s * 0.24f, t * 1.3f);
					Stroke(a, px, c - s * 0.08f, c + s * 0.24f, c + s * 0.30f, c - s * 0.26f, t * 1.3f);
					break;
				case Icon.Backspace:
					// A tag pointing left with a cross in it.
					Stroke(a, px, c - s * 0.34f, c, c - s * 0.1f, c - s * 0.24f, t);
					Stroke(a, px, c - s * 0.1f, c - s * 0.24f, c + s * 0.34f, c - s * 0.24f, t);
					Stroke(a, px, c + s * 0.34f, c - s * 0.24f, c + s * 0.34f, c + s * 0.24f, t);
					Stroke(a, px, c + s * 0.34f, c + s * 0.24f, c - s * 0.1f, c + s * 0.24f, t);
					Stroke(a, px, c - s * 0.1f, c + s * 0.24f, c - s * 0.34f, c, t);
					Stroke(a, px, c - s * 0.02f, c - s * 0.1f, c + s * 0.2f, c + s * 0.1f, t * 0.8f);
					Stroke(a, px, c + s * 0.2f, c - s * 0.1f, c - s * 0.02f, c + s * 0.1f, t * 0.8f);
					break;
			}
			Color[] pxs = new Color[px * px];
			for (int i = 0; i < pxs.Length; i++) pxs[i] = Color.White * Math.Clamp(a[i], 0f, 1f);
			Texture2D tex = new Texture2D(_device, px, px);
			tex.SetData(pxs);
			_icons[(icon, px)] = tex;
			return tex;
		}

		/// <summary>An anti-aliased stroke from (x0,y0) to (x1,y1), width w, added into the coverage.</summary>
		private static void Stroke(float[] a, int px, float x0, float y0, float x1, float y1, float w)
		{
			float dx = x1 - x0, dy = y1 - y0, len2 = dx * dx + dy * dy;
			int minX = (int)Math.Floor(Math.Min(x0, x1) - w), maxX = (int)Math.Ceiling(Math.Max(x0, x1) + w);
			int minY = (int)Math.Floor(Math.Min(y0, y1) - w), maxY = (int)Math.Ceiling(Math.Max(y0, y1) + w);
			for (int y = Math.Max(0, minY); y <= Math.Min(px - 1, maxY); y++)
				for (int x = Math.Max(0, minX); x <= Math.Min(px - 1, maxX); x++)
				{
					float u = len2 <= 0 ? 0 : Math.Clamp(((x - x0) * dx + (y - y0) * dy) / len2, 0f, 1f);
					float qx = x0 + u * dx - x, qy = y0 + u * dy - y;
					float d = (float)Math.Sqrt(qx * qx + qy * qy);
					a[y * px + x] = Math.Max(a[y * px + x], Math.Clamp(w / 2 + 0.5f - d, 0f, 1f));
				}
		}

		private static void Ring(float[] a, int px, float cx, float cy, float r, float w)
		{
			for (int y = 0; y < px; y++)
				for (int x = 0; x < px; x++)
				{
					float d = Math.Abs((float)Math.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r);
					a[y * px + x] = Math.Max(a[y * px + x], Math.Clamp(w / 2 + 0.5f - d, 0f, 1f));
				}
		}

		/// <summary>A filled, anti-aliased triangle.</summary>
		private static void Fill(float[] a, int px, (float x, float y) p0, (float x, float y) p1, (float x, float y) p2)
		{
			float Edge((float x, float y) u, (float x, float y) v, float x, float y)
			{
				float ex = v.x - u.x, ey = v.y - u.y, len = (float)Math.Sqrt(ex * ex + ey * ey);
				return len <= 0 ? 0 : ((x - u.x) * ey - (y - u.y) * ex) / len;   // signed distance to the edge's line
			}
			// Orientation, so "inside" is positive for all three edges: the centroid is inside.
			float mx = (p0.x + p1.x + p2.x) / 3f, my = (p0.y + p1.y + p2.y) / 3f;
			float sign = Edge(p0, p1, mx, my) >= 0 ? 1 : -1;
			for (int y = 0; y < px; y++)
				for (int x = 0; x < px; x++)
				{
					float d0 = Edge(p0, p1, x, y) * sign, d1 = Edge(p1, p2, x, y) * sign, d2 = Edge(p2, p0, x, y) * sign;
					float d = Math.Min(d0, Math.Min(d1, d2));   // positive inside; the distance to the nearest edge
					a[y * px + x] = Math.Max(a[y * px + x], Math.Clamp(d + 0.5f, 0f, 1f));
				}
		}

		/// <summary>Draws an icon centred on a text-space point at a text-space size, tinted.</summary>
		public static void IconAt(SpriteBatch b, Icon icon, float cx, float cy, float size, Color tint, Viewport v)
		{
			float sx = v.Width / W, sy = v.Height / H;
			int px = Math.Max(8, (int)Math.Round(size * sx));
			Texture2D tex = IconTexture(icon, px);
			b.Draw(tex, new Rectangle((int)Math.Round(cx * sx - px / 2f), (int)Math.Round(cy * sy - px / 2f), px, px), tint);
		}

		// ---- pad glyphs ----

		public enum PadButton { A, B, X, Y, Start, L, R }

		/// <summary>The icon a PlayStation pad's button carries, or null for a lettered one.</summary>
		private static Icon? IconFor(PadButton button, bool ps)
		{
			switch (button)
			{
				case PadButton.A: return ps ? Icon.Cross : (Icon?)null;
				case PadButton.B: return ps ? Icon.Circle : (Icon?)null;
				case PadButton.X: return ps ? Icon.Square : (Icon?)null;
				case PadButton.Y: return ps ? Icon.Triangle : (Icon?)null;
				case PadButton.Start: return Icon.Menu;
				default: return null;
			}
		}

		/// <summary>The button icons the player can pick (Settings > Button icons; settings.json's "padStyle"): auto follows the connected pad's name.</summary>
		public static readonly string[] PadStyles = { "auto", "ps", "xbox", "switch", "keyboard" };

		public static string NormalisePadStyle(string style)
		{
			style = (style ?? "").Trim().ToLowerInvariant();
			if (style == "playstation") return "ps";
			if (style == "nintendo") return "switch";
			if (style == "keys" || style == "keycaps") return "keyboard";
			return Array.IndexOf(PadStyles, style) >= 0 ? style : "auto";
		}

		public static string PadStyleName(string style)
		{
			switch (NormalisePadStyle(style))
			{
				case "ps": return "PlayStation";
				case "xbox": return "Xbox";
				case "switch": return "Switch";
				case "keyboard": return "Keyboard";
				default: return "Auto";
			}
		}

		public static string PadStyleNote(string style)
		{
			switch (NormalisePadStyle(style))
			{
				case "ps": return "Cross, Circle, Square, Triangle, whatever pad is connected";
				case "xbox": return "A, B, X, Y in Xbox colours, whatever pad is connected";
				case "switch": return "A, B, X, Y as a Switch pad lays them out (A is the right button), + for menu";
				case "keyboard": return "keys (Enter, Esc, C, V, Q, E) even with a pad connected";
				default: return "chosen by the pad's name: PlayStation, Switch or Xbox; keys with no pad";
			}
		}

		public enum PadFamily { PlayStation, Xbox, Switch, Keyboard }

		/// <summary>The icons in force: the player's pick (settings.json's "padStyle", or --padstyle= for a run), else the connected pad's name; with no pad, the keyboard's keys.</summary>
		public static PadFamily Family
		{
			get
			{
				switch (NormalisePadStyle(Options.Get("padstyle") ?? DisplaySettings.Current.PadStyle))
				{
					case "ps": return PadFamily.PlayStation;
					case "xbox": return PadFamily.Xbox;
					case "switch": return PadFamily.Switch;
					case "keyboard": return PadFamily.Keyboard;
				}
				for (int i = 0; i < 4; i++)
				{
					try
					{
						if (!GamePad.GetState((PlayerIndex)i).IsConnected) continue;
						string name = GamePad.GetCapabilities((PlayerIndex)i).DisplayName ?? "";
						if (name.IndexOf("Nintendo", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Switch", StringComparison.OrdinalIgnoreCase) >= 0
							|| name.IndexOf("Pro Controller", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Joy-Con", StringComparison.OrdinalIgnoreCase) >= 0) return PadFamily.Switch;
						bool ps = name.IndexOf("PS", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("DualS", StringComparison.OrdinalIgnoreCase) >= 0
							|| name.IndexOf("Sony", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Wireless Controller", StringComparison.OrdinalIgnoreCase) >= 0
							|| name.IndexOf("PlayStation", StringComparison.OrdinalIgnoreCase) >= 0;
						return ps ? PadFamily.PlayStation : PadFamily.Xbox;
					}
					catch (Exception) { }
				}
				return PadFamily.Xbox;
			}
		}

		/// <summary>Whether the icons are PlayStation's (the supplied pictures, or the drawn Cross / Circle / Square / Triangle).</summary>
		public static bool PlayStationPad => Family == PadFamily.PlayStation;

		private static readonly Color PsDark = new Color(30, 34, 50, 255);
		private static readonly Color PsInk = new Color(232, 236, 248, 255);
		private static readonly Color PsRim = new Color(205, 212, 232, 255);

		/// <summary>The glyph's letter or mark, and its colour, for the pad in hand (the PlayStation colours, or a neutral plate for letters).</summary>
		public static (string Mark, Color Face, Color Ink) Glyph(PadButton button)
		{
			bool ps = PlayStationPad;
			if (Family == PadFamily.Switch)
			{
				// A Switch pad's letters sit where the Xbox's do but are crossed over: the bottom button is B, the right one A.
				Color plate = new Color(150, 160, 190);
				switch (button)
				{
					case PadButton.A: return ("B", plate, Color.White);
					case PadButton.B: return ("A", plate, Color.White);
					case PadButton.X: return ("Y", plate, Color.White);
					case PadButton.Y: return ("X", plate, Color.White);
					case PadButton.Start: return ("+", plate, Color.White);
					case PadButton.L: return ("L", plate, Color.White);
					default: return ("R", plate, Color.White);
				}
			}
			switch (button)
			{
				case PadButton.A: return ps ? ("×", PsDark, new Color(124, 178, 255)) : ("A", new Color(96, 176, 96), Color.White);
				case PadButton.B: return ps ? ("○", PsDark, new Color(255, 102, 102)) : ("B", new Color(214, 84, 84), Color.White);
				case PadButton.X: return ps ? ("□", PsDark, new Color(255, 140, 214)) : ("X", new Color(84, 140, 214), Color.White);
				case PadButton.Y: return ps ? ("△", PsDark, new Color(92, 214, 148)) : ("Y", new Color(220, 190, 70), Color.White);
				case PadButton.Start: return ps ? ("≡", PsDark, PsInk) : ("≡", new Color(150, 160, 190), Color.White);
				case PadButton.L: return ps ? ("L1", PsDark, PsInk) : ("LB", new Color(150, 160, 190), Color.White);
				default: return ps ? ("R1", PsDark, PsInk) : ("RB", new Color(150, 160, 190), Color.White);
			}
		}

		/// <summary>Draws a named pad picture centred on a text-space point, if there is one on a PlayStation pad. False otherwise (the caller falls back to Chip).</summary>
		public static bool PadPictureCentred(SpriteBatch b, string name, float cx, float cy, float size, Viewport v)
		{
			if (!HasPictures) return false;
			Texture2D tex = PadPicture(name);
			if (tex == null) return false;
			(float w, float h) = PadPictureSize(tex, size);
			DrawPadPicture(b, tex, cx - w / 2, cy, size, v);
			return true;
		}

		/// <summary>A pad button as a chip at a point (text space): on a PlayStation pad a dark disc in a pale rim, else a plain grey one. Its label is drawn by the caller in Chip's ink.</summary>
		public static Color Chip(SpriteBatch b, float cx, float cy, float size, Viewport v)
		{
			if (PlayStationPad)
			{
				GlyphDisc(b, cx, cy, size, PsRim, v);
				GlyphDisc(b, cx, cy, size * 0.86f, PsDark, v);
				return PsInk;
			}
			GlyphDisc(b, cx, cy, size, new Color(150, 160, 190, 255), v);
			return Color.White;
		}

		/// <summary>Whether the hints show a pad's buttons. Settings > Button icons on Auto: a pad is connected and it, not the keyboard, was the last thing used. On PlayStation / Xbox / Switch: a pad is connected (always its buttons). On Keyboard, or with no pad: the keyboard's keys.</summary>
		public static bool PadConnected
		{
			get
			{
				if (Family == PadFamily.Keyboard) return false;   // the player picked the keys
				bool any = false;
				for (int i = 0; i < 4; i++)
				{
					try { if (GamePad.GetState((PlayerIndex)i).IsConnected) { any = true; break; } } catch (Exception) { }
				}
				if (!any) { _lastWasPad = true; _padSig = 0; _keySig = 0; return false; }
				if (NormalisePadStyle(Options.Get("padstyle") ?? DisplaySettings.Current.PadStyle) != "auto") return true;   // a pad style the player picked (PlayStation, Xbox, Switch) always shows its buttons while a pad is connected
				SampleLastInput();
				return _lastWasPad;
			}
		}

		// The last input device: a pad plugged in shows its buttons until a key goes down, and the keys until a pad button is pressed or a stick pushed. The mouse changes nothing.
		private static bool _lastWasPad = true;
		private static int _padSig, _keySig;
		private static long _lastSampleTick;

		private static void SampleLastInput()
		{
			long now = System.Diagnostics.Stopwatch.GetTimestamp();
			if (now - _lastSampleTick < System.Diagnostics.Stopwatch.Frequency / 60) return;   // once a frame is plenty: the hints ask many times a frame
			_lastSampleTick = now;
			int keySig = 0, padSig = 0;
			try
			{
				foreach (Keys k in Keyboard.GetState().GetPressedKeys()) keySig = keySig * 31 + (int)k + 1;
				for (int i = 0; i < 4; i++)
				{
					GamePadState pad = GamePad.GetState((PlayerIndex)i);
					if (!pad.IsConnected) continue;
					int s = 0;
					foreach (Buttons b in Enum.GetValues(typeof(Buttons))) if (pad.IsButtonDown(b)) s = s * 31 + (int)b + 7;   // Buttons holds the d-pad and the stick directions at a 0.5 push too, so a drifting stick does not count
					padSig = padSig * 17 + s;
				}
			}
			catch (Exception) { return; }
			if (keySig != _keySig && keySig != 0) _lastWasPad = false;
			else if (padSig != _padSig && padSig != 0) _lastWasPad = true;
			_keySig = keySig; _padSig = padSig;
		}

		/// <summary>The keyboard's key for a pad button, as the client's screens take them: Enter confirms, Esc goes back.</summary>
		public static string KeyName(PadButton button) => KeyBindings.HintName(button);

		private static int CapSize(int size) => Math.Max(6, size - 2);

		/// <summary>A keycap's width for a button's key: its name with room either side, never narrower than a pad's disc. Measured in the game's own face whatever face is on.</summary>
		private static float CapWidth(PadButton button, float disc, int size)
		{
			string key = KeyName(button);
			bool was = TrueTypeText.TitleFace;
			TrueTypeText.TitleFace = false;
			try { return Math.Max(disc, (TrueTypeText.Enabled ? TrueTypeText.Width(key, CapSize(size)) : key.Length * size) + disc * 0.7f); }
			finally { TrueTypeText.TitleFace = was; }
		}

		// ---- the supplied PlayStation button pictures (PNGs in a pad-icons folder beside the game) ----
		//
		// Used when a PlayStation pad is in play and the picture is there; otherwise the drawn glyphs above.

		private static readonly System.Collections.Generic.Dictionary<string, Texture2D> _padPics = new System.Collections.Generic.Dictionary<string, Texture2D>();

		/// <summary>Whether button pictures can be shown for the icons in force (PlayStation, Xbox and Switch have them; the keyboard does not).</summary>
		private static bool HasPictures => Family != PadFamily.Keyboard;

		/// <summary>The file (without .png) in pad-icons for a picture named the PlayStation way: the same name on a PlayStation pad, the Xbox set's or the Switch set's file otherwise.
		/// The Switch's face buttons are crossed over, so by position: cross (bottom) is its B, circle (right) its A, square (left) its Y, triangle (top) its X.</summary>
		private static string PicFile(string name)
		{
			if (Family == PadFamily.Xbox)
			{
				switch (name)
				{
					case "cross": return "xbox-a";
					case "circle": return "xbox-b";
					case "square": return "xbox-x";
					case "triangle": return "xbox-y";
					case "l1": return "xbox-lb";
					case "r1": return "xbox-rb";
					case "l2": return "xbox-lt";
					case "r2": return "xbox-rt";
					case "l3": return "xbox-l3";
					case "r3": return "xbox-r3";
					case "start": return "xbox-start";
					case "select": return "xbox-back";
				}
			}
			else if (Family == PadFamily.Switch)
			{
				switch (name)
				{
					case "cross": return "switch-b";
					case "circle": return "switch-a";
					case "square": return "switch-y";
					case "triangle": return "switch-x";
					case "l1": return "switch-l";
					case "r1": return "switch-r";
					case "l2": return "switch-zl";
					case "r2": return "switch-zr";
					case "l3": return "switch-l3";
					case "r3": return "switch-r3";
					case "start": return "switch-plus";
					case "select": return "switch-minus";
				}
			}
			return name;
		}

		private static string PadPicName(PadButton button)
		{
			switch (button)
			{
				case PadButton.A: return "cross";
				case PadButton.B: return "circle";
				case PadButton.X: return "square";
				case PadButton.Y: return "triangle";
				case PadButton.Start: return "start";
				case PadButton.L: return "l1";
				default: return "r1";
			}
		}

		/// <summary>A picture from the pad-icons folder by name (cross, circle, square, triangle, l1, r1, l2, r2, l3, r3, start, select), or null when it is not there.</summary>
		public static Texture2D PadPicture(string name)
		{
			if (_device == null) return null;
			name = PicFile(name);
			if (_padPics.TryGetValue(name, out Texture2D cached)) return cached;
			Texture2D tex = null;
			try
			{
				string file = System.IO.Path.Combine(AppContext.BaseDirectory, "pad-icons", name + ".png");
				if (System.IO.File.Exists(file))
					using (System.IO.FileStream fs = System.IO.File.OpenRead(file)) tex = Texture2D.FromStream(_device, fs);
			}
			catch (Exception) { tex = null; }
			_padPics[name] = tex;
			return tex;
		}

		/// <summary>The file of a PlayStation pad's picture of the button (pad-icons folder), or null: another pad, or no such picture.</summary>
		internal static string PadIconPath(PadButton button)
		{
			if (!HasPictures) return null;
			string file = System.IO.Path.Combine(AppContext.BaseDirectory, "pad-icons", PicFile(PadPicName(button)) + ".png");
			return System.IO.File.Exists(file) ? file : null;
		}

		private static Texture2D PadPictureFor(PadButton button) => HasPictures ? PadPicture(PadPicName(button)) : null;

		/// <summary>A picture's size in text space for a hint of the given disc size: round ones fill the disc, the wide shoulder and menu pills are a little shorter.</summary>
		private static (float W, float H) PadPictureSize(Texture2D tex, float disc)
		{
			float h = tex.Height >= tex.Width * 0.8f ? disc : disc * 0.8f;
			return (h * tex.Width / tex.Height, h);
		}

		/// <summary>Draws a pad picture with its left edge at x, centred on cy (text space), at the disc size. False when there is none to draw.</summary>
		public static bool PadPictureAt(SpriteBatch b, string name, float x, float cy, float disc, Viewport v)
		{
			Texture2D tex = PadPicture(name);
			if (tex == null) return false;
			DrawPadPicture(b, tex, x, cy, disc, v);
			return true;
		}

		private static void DrawPadPicture(SpriteBatch b, Texture2D tex, float x, float cy, float disc, Viewport v)
		{
			(float w, float h) = PadPictureSize(tex, disc);
			float sx = v.Width / W, sy = v.Height / H;
			b.Draw(tex, new Rectangle((int)Math.Round(x * sx), (int)Math.Round((cy - h / 2) * sy), (int)Math.Round(w * sx), (int)Math.Round(h * sy)), Color.White);
		}

		/// <summary>The width a hint takes in text space: the disc (a keycap, with no pad connected; a picture's own width on a PlayStation pad), a gap, the word.</summary>
		public static float HintWidth(GlobalScope.Graphics g, string word, int size, float disc, PadButton? button = null, bool keys = true)
		{
			float shape = disc;
			if (button.HasValue)
			{
				if (keys && !PadConnected) shape = CapWidth(button.Value, disc, size);
				else
				{
					Texture2D pic = PadPictureFor(button.Value);
					if (pic != null) shape = PadPictureSize(pic, disc).W;
				}
			}
			return shape + 8 + Width(g, word, size);
		}

		/// <summary>Shape pass of a hint: the button's disc at (x, cy), and its icon when it has one (the PlayStation marks, the menu lines); with no pad connected, a keycap for the keyboard's key.</summary>
		public static void HintShape(SpriteBatch b, PadButton button, float x, float cy, float disc, Viewport v, bool keys = true)
		{
			if (keys && !PadConnected)
			{
				float w = CapWidth(button, disc, 9), h = disc * 0.92f;
				Rectangle cap = Scale(new Rectangle((int)Math.Round(x), (int)Math.Round(cy - h / 2), (int)Math.Round(w), (int)Math.Round(h)), v);
				RoundPlate(b, cap, new Color(196, 206, 230, 255), v);
				RoundPlate(b, new Rectangle(cap.X + 1, cap.Y + 1, cap.Width - 2, cap.Height - 3), new Color(38, 52, 92, 255), v);
				return;
			}
			Texture2D pic = PadPictureFor(button);
			if (pic != null) { DrawPadPicture(b, pic, x, cy, disc, v); return; }
			(string _, Color face, Color ink) = Glyph(button);
			Icon? icon = IconFor(button, PlayStationPad);
			if (face == PsDark)
			{
				// A PlayStation face button: a dark disc in a pale rim, its mark in its own colour.
				GlyphDisc(b, x + disc / 2, cy, disc, PsRim, v);
				GlyphDisc(b, x + disc / 2, cy, disc * 0.86f, face, v);
			}
			else GlyphDisc(b, x + disc / 2, cy, disc, face, v);
			if (icon.HasValue) IconAt(b, icon.Value, x + disc / 2, cy, disc * 0.92f, ink, v);
		}

		/// <summary>Text pass of a hint: the letter in the disc when the button has one rather than an icon, the word beside it. Returns where the next hint may start.</summary>
		public static float HintText(GlobalScope.Graphics g, PadButton button, string word, float x, float cy, float disc, int size, bool keys = true)
		{
			if (keys && !PadConnected)
			{
				float w = CapWidth(button, disc, 9);
				bool was = TrueTypeText.TitleFace;
				TrueTypeText.TitleFace = false;
				try { Centred(g, KeyName(button), new Rectangle((int)x, (int)(cy - disc / 2), (int)Math.Round(w), (int)disc), CapSize(9), Color.White); }
				finally { TrueTypeText.TitleFace = was; }
				Left(g, word, x + w + 8, cy - disc / 2, disc, size, Muted);
				return x + w + 8 + Width(g, word, size) + 26;
			}
			Texture2D pic = PadPictureFor(button);
			if (pic != null)
			{
				float pw = PadPictureSize(pic, disc).W;
				Left(g, word, x + pw + 8, cy - disc / 2, disc, size, Muted);
				return x + pw + 8 + Width(g, word, size) + 26;
			}
			(string mark, Color _, Color ink) = Glyph(button);
			if (!IconFor(button, PlayStationPad).HasValue)
			{
				int markSize = mark.Length > 1 ? Math.Max(6, size - 3) : size;
				Centred(g, mark, new Rectangle((int)x, (int)(cy - disc / 2), (int)disc, (int)disc), markSize, ink);
			}
			Left(g, word, x + disc + 8, cy - disc / 2, disc, size, Muted);
			return x + HintWidth(g, word, size, disc) + 26;
		}

		// ---- a bound pad button, for the Controller configuration screen ----
		//
		// The bindings are kept under the PlayStation pad's names (cross, circle, l1, options, share...). Each is drawn as the
		// button of the icons in force: the PlayStation pictures, the Xbox / Switch discs for the face buttons and shoulders,
		// and a plain plate with its name (LT, ZR, View...) for the triggers, the sticks and the select button.

		private static bool BoundKnown(string name, out PadButton? logical, out string picture, out string label)
		{
			logical = null; picture = null; label = null;
			if (Family == PadFamily.Keyboard) return false;
			bool ps = Family == PadFamily.PlayStation, sw = Family == PadFamily.Switch;
			switch ((name ?? "").Trim().ToLowerInvariant())
			{
				case "cross": logical = PadButton.A; return true;
				case "circle": logical = PadButton.B; return true;
				case "square": logical = PadButton.X; return true;
				case "triangle": logical = PadButton.Y; return true;
				case "l1": logical = PadButton.L; return true;
				case "r1": logical = PadButton.R; return true;
				case "options": logical = PadButton.Start; return true;
				case "l2": picture = "l2"; label = ps ? "L2" : sw ? "ZL" : "LT"; return true;
				case "r2": picture = "r2"; label = ps ? "R2" : sw ? "ZR" : "RT"; return true;
				case "l3": picture = "l3"; label = ps ? "L3" : "LS"; return true;
				case "r3": picture = "r3"; label = ps ? "R3" : "RS"; return true;
				case "share": picture = "select"; label = ps ? "Share" : sw ? "-" : "View"; return true;
			}
			return false;
		}

		/// <summary>The width of a bound button's picture in text space, or 0 when it is drawn as its name (none, or the keyboard's icons).</summary>
		public static float BoundWidth(GlobalScope.Graphics g, string name, float disc, int size)
		{
			if (!BoundKnown(name, out PadButton? logical, out string picture, out string label)) return 0f;
			if (logical.HasValue)
			{
				Texture2D pic = PadPictureFor(logical.Value);
				return pic != null ? PadPictureSize(pic, disc).W : disc;
			}
			if (HasPictures)
			{
				Texture2D pic = PadPicture(picture);
				if (pic != null) return PadPictureSize(pic, disc).W;
			}
			return Math.Max(disc, Width(g, label, CapSize(size)) + disc * 0.7f);
		}

		// The pictures have different margins (a shadow below, a pill wider than a disc), so drawn by their own edges they sit at
		// different heights and sideways; each is placed by where its visible body is, on one centre line for the whole column.
		private static readonly System.Collections.Generic.Dictionary<Texture2D, Rectangle> _bodies = new System.Collections.Generic.Dictionary<Texture2D, Rectangle>();

		/// <summary>The box of a picture's solid pixels (alpha over 128), the whole picture when it has none.</summary>
		private static Rectangle Body(Texture2D tex)
		{
			if (_bodies.TryGetValue(tex, out Rectangle known)) return known;
			Rectangle body = new Rectangle(0, 0, tex.Width, tex.Height);
			try
			{
				Color[] px = new Color[tex.Width * tex.Height];
				tex.GetData(px);
				int x0 = tex.Width, y0 = tex.Height, x1 = -1, y1 = -1;
				for (int y = 0; y < tex.Height; y++)
					for (int x = 0; x < tex.Width; x++)
						if (px[y * tex.Width + x].A > 128) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
				if (x1 >= x0 && y1 >= y0) body = new Rectangle(x0, y0, x1 - x0 + 1, y1 - y0 + 1);
			}
			catch (Exception) { }
			_bodies[tex] = body;
			return body;
		}

		/// <summary>Draws a pad picture with the centre of its solid body at (cx, cy) in text space, at the disc size times scale.</summary>
		private static void DrawPadPictureByBody(SpriteBatch b, Texture2D tex, float cx, float cy, float disc, float scale, Viewport v)
		{
			(float w, float h) = PadPictureSize(tex, disc);
			w *= scale; h *= scale;
			Rectangle body = Body(tex);
			float fx = w / tex.Width, fy = h / tex.Height;
			float left = cx - (body.X + body.Width / 2f) * fx, top = cy - (body.Y + body.Height / 2f) * fy;
			float sx = v.Width / W, sy = v.Height / H;
			b.Draw(tex, new Rectangle((int)Math.Round(left * sx), (int)Math.Round(top * sy), (int)Math.Round(w * sx), (int)Math.Round(h * sy)), Color.White);
		}

		/// <summary>Shape pass of a bound button: its picture or disc, or a plate for the name, at x (left edge) and cy.</summary>
		public static void BoundShape(SpriteBatch b, string name, float x, float cy, float disc, float width, Viewport v)
		{
			if (!BoundKnown(name, out PadButton? logical, out string picture, out string label)) return;
			// The column's centre line is that of a face button's disc, at the right of the button's room; a touch below the row's middle, where the eye puts it.
			float cx = x + width - disc / 2, drop = 1f;
			if (logical.HasValue)
			{
				Texture2D pic = PadPictureFor(logical.Value);
				if (pic != null) { DrawPadPictureByBody(b, pic, cx, cy + drop, disc, 1f, v); return; }
				HintShape(b, logical.Value, x, cy, disc, v, keys: false);
				return;
			}
			if (HasPictures)
			{
				Texture2D pic = PadPicture(picture);
				if (pic != null) { DrawPadPictureByBody(b, pic, cx, cy + drop, disc, 1f, v); return; }
			}
			float h = disc * 0.92f;
			Rectangle plate = Scale(new Rectangle((int)Math.Round(x), (int)Math.Round(cy - h / 2), (int)Math.Round(width), (int)Math.Round(h)), v);
			RoundPlate(b, plate, new Color(150, 160, 190, 255), v);
		}

		/// <summary>Text pass of a bound button: the letter in its disc, or the name on its plate (a picture has none).</summary>
		public static void BoundText(GlobalScope.Graphics g, string name, float x, float cy, float disc, float width, int size)
		{
			if (!BoundKnown(name, out PadButton? logical, out string picture, out string label)) return;
			if (logical.HasValue) { HintText(g, logical.Value, "", x, cy, disc, size, keys: false); return; }
			if (HasPictures && PadPicture(picture) != null) return;
			bool was = TrueTypeText.TitleFace;
			TrueTypeText.TitleFace = false;
			try { Centred(g, label, new Rectangle((int)x, (int)(cy - disc / 2), (int)Math.Round(width), (int)disc), CapSize(size), Color.White); }
			finally { TrueTypeText.TitleFace = was; }
		}
	}
}
