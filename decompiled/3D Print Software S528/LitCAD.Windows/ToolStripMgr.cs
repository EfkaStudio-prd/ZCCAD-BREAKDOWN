using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;

namespace LitCAD.Windows;

public class ToolStripMgr
{
	private Dictionary<string, ToolStripMenuItem> ᜀ = new Dictionary<string, ToolStripMenuItem>();

	private Dictionary<string, EventHandler> ᜁ = new Dictionary<string, EventHandler>();

	private List<ToolStripItem> ᜂ = new List<ToolStripItem>();

	private Dictionary<string, ToolStrip> ᜃ = new Dictionary<string, ToolStrip>();

	private Dictionary<string, MenuStrip> ᜄ = new Dictionary<string, MenuStrip>();

	private Dictionary<string, StatusStrip> ᜅ = new Dictionary<string, StatusStrip>();

	private Dictionary<DockStyle, ToolStripPanel> ᜆ = new Dictionary<DockStyle, ToolStripPanel>();

	public ToolStrip GetToolStrip(string name, bool createWhenNotExist = true)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		ToolStrip result = default;
		while (true)
		{
			bool flag = ᜃ.ContainsKey(name);
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						if (true)
						{
						}
						num = 2;
					}
					else
					{
						flag2 = createWhenNotExist;
						num = 6;
					}
					continue;
				case 0:
				{
					ToolStrip toolStrip = new ToolStrip();
					toolStrip.ImageScalingSize = new Size(32, 32);
					ᜃ[name] = toolStrip;
					result = toolStrip;
					num = 5;
					continue;
				}
				case 6:
					if (flag2)
					{
						num = 0;
						continue;
					}
					result = null;
					num = 3;
					continue;
				case 2:
					result = ᜃ[name];
					num = 4;
					continue;
				case 3:
				case 4:
				case 5:
					return result;
				}
				break;
			}
		}
	}

	public MenuStrip GetMenuStrip(string name, bool createWhenNotExist = true)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		MenuStrip result = default;
		while (true)
		{
			bool flag = ᜄ.ContainsKey(name);
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (flag)
					{
						if (true)
						{
						}
						num = 1;
					}
					else
					{
						flag2 = createWhenNotExist;
						num = 3;
					}
					continue;
				case 0:
				{
					MenuStrip menuStrip = new MenuStrip();
					ᜄ[name] = menuStrip;
					result = menuStrip;
					num = 4;
					continue;
				}
				case 3:
					if (flag2)
					{
						num = 0;
						continue;
					}
					result = null;
					num = 2;
					continue;
				case 1:
					result = ᜄ[name];
					num = 5;
					continue;
				case 2:
				case 4:
				case 5:
					return result;
				}
				break;
			}
		}
	}

	public StatusStrip GetStatusStrip(string name, bool createWhenNotExist = true)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		StatusStrip result = default;
		while (true)
		{
			bool flag = ᜅ.ContainsKey(name);
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 1;
						continue;
					}
					flag2 = createWhenNotExist;
					num = 6;
					continue;
				case 3:
				{
					StatusStrip statusStrip = new StatusStrip();
					ᜅ[name] = statusStrip;
					result = statusStrip;
					num = 5;
					continue;
				}
				case 6:
					if (flag2)
					{
						num = 3;
						continue;
					}
					result = null;
					num = 0;
					continue;
				case 1:
					result = ᜅ[name];
					num = 2;
					continue;
				case 2:
					if (1 == 0)
					{
					}
					goto case 0;
				case 0:
				case 5:
					return result;
				}
				break;
			}
		}
	}

	public ToolStripPanel GetToolStripPanle(DockStyle dockStyle, bool createWhenNotExist = true)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		ToolStripPanel result = default;
		while (true)
		{
			bool flag = ᜆ.ContainsKey(dockStyle);
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 0;
						continue;
					}
					flag2 = createWhenNotExist;
					num = 2;
					continue;
				case 1:
				{
					ToolStripPanel toolStripPanel = new ToolStripPanel();
					toolStripPanel.Dock = dockStyle;
					ᜆ[dockStyle] = toolStripPanel;
					result = toolStripPanel;
					num = 4;
					continue;
				}
				case 2:
					if (flag2)
					{
						num = 1;
						continue;
					}
					if (true)
					{
					}
					result = null;
					num = 3;
					continue;
				case 0:
					result = ᜆ[dockStyle];
					num = 6;
					continue;
				case 3:
				case 4:
				case 6:
					return result;
				}
				break;
			}
		}
	}

	public ToolStripMenuItem NewMenuItem(string id, string text, Image image, EventHandler eventHandler)
	{
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
		toolStripMenuItem.Text = text;
		toolStripMenuItem.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
		toolStripMenuItem.TextImageRelation = TextImageRelation.ImageAboveText;
		toolStripMenuItem.Image = image;
		toolStripMenuItem.AutoSize = false;
		toolStripMenuItem.Size = new Size(200, 200);
		toolStripMenuItem.Click += eventHandler;
		ᜀ[id] = toolStripMenuItem;
		ᜁ[id] = eventHandler;
		ToolStripMenuItem result = toolStripMenuItem;
		if (true)
		{
		}
		return result;
	}

	public ToolStripMenuItem GetMenuItem(string menuItemId)
	{
		ToolStripMenuItem result = default;
		while (true)
		{
			bool flag = ᜀ.ContainsKey(menuItemId);
			if (true)
			{
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 1;
						continue;
					}
					result = null;
					num = 0;
					continue;
				case 1:
					result = ᜀ[menuItemId];
					num = 2;
					continue;
				case 0:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public ToolStripButton NewToolStripButton(string id)
	{
		ToolStripButton result = default;
		bool flag = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num = ((!ᜀ.ContainsKey(id)) ? 3 : 2);
					continue;
				case 2:
					if (true)
					{
					}
					num = 6;
					continue;
				case 7:
				{
					ToolStripMenuItem toolStripMenuItem = ᜀ[id];
					result = NewToolStripButton(toolStripMenuItem.Text, toolStripMenuItem.Image, ᜁ[id]);
					num = 5;
					continue;
				}
				case 3:
					num2 = 0;
					goto IL_00c2;
				case 6:
					num2 = (ᜁ.ContainsKey(id) ? 1 : 0);
					goto IL_00c2;
				case 4:
					if (!flag)
					{
						result = null;
						num = 0;
					}
					else
					{
						num = 7;
					}
					continue;
				case 0:
				case 5:
					{
						return result;
					}
					IL_00c2:
					flag = (byte)num2 != 0;
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	public ToolStripButton NewToolStripButton(string text, Image image, EventHandler eventHandler)
	{
		int a_ = 6;
		ToolStripButton toolStripButton = new ToolStripButton();
		toolStripButton.Image = image;
		toolStripButton.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
		toolStripButton.TextImageRelation = TextImageRelation.ImageAboveText;
		toolStripButton.ToolTipText = text;
		toolStripButton.Text = Selections.b("䡧䩩䱫乭偯剱", a_);
		toolStripButton.Click += eventHandler;
		ᜂ.Add(toolStripButton);
		ToolStripButton result = toolStripButton;
		if (true)
		{
		}
		return result;
	}

	public void AddToolStripItem(ToolStripItem tsitem)
	{
		ᜂ.Add(tsitem);
	}

	public void DisableAll()
	{
		switch (0)
		{
		default:
		{
			using (Dictionary<string, ToolStripMenuItem>.Enumerator enumerator = ᜀ.GetEnumerator())
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = 4;
						continue;
					case 4:
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						enumerator.Current.Value.Enabled = false;
						num = 0;
						continue;
					case 1:
						num = 3;
						continue;
					case 3:
						break;
					}
					break;
				}
			}
			using List<ToolStripItem>.Enumerator enumerator2 = ᜂ.GetEnumerator();
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					num = 2;
					break;
				case 2:
				{
					if (!enumerator2.MoveNext())
					{
						num = 0;
						break;
					}
					ToolStripItem current = enumerator2.Current;
					current.Enabled = false;
					num = 3;
					break;
				}
				case 3:
					if (1 == 0)
					{
					}
					goto default;
				case 0:
					num = 1;
					break;
				case 1:
					return;
				}
			}
		}
		}
	}
}
