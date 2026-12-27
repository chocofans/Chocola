// VanillaBar.cs - 菜单创建函数定义
// Copyright (C)2001-2008, W.Dee and contributors  可自由修改和分发
// Copyright (C)2014 NEKO WORKs

/*  [VanillaMenu 作者: cao.lu, Chocofan, LenQin]
 *	[此项的基础代码由 cao.lu 提供]
 *  [更新记录]
 *    Version 0.20.14 : 2026/12/26 : 新增 TCP/IP 输入（评估版）
 *    Version 0.10.05 : 2026/12/24 : 开始制作
 */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Chocola.Vanilla;

public partial class VanillaMenu
{
        internal const string VanillaVersion = "0.20.14"; //VanillaVersion
        //设置所检测版本（globalgamemanagers）的预设
        internal static readonly string[] CE09 =
        {
            "90124_91965" //03.27.2019
        };

        internal static readonly string[] CB02 =
        {
            "260434_265694", //11.05.2019
            "265662_265694"
        };

/*
 *	public const string CB01 = "138541_141484";
 *	public const string CB11 = "204736_205231";
 *	public const string CB02 = "260434_265694";
 *	public static readonly string[] CB2TEST = //290917? 307? 有些版本可以忽略 | Some versions can be ignored.
{
	"300412_300412"
    "310132_310176",
    "316818_316414",
};
 *	public const string // single version
 *  public const readonly string // multi ver (patch, diff) 含补丁的多版本
 */

	public string ActivePreset { get; private set; }
	public event Action<string> PresetChanged;

	public void SetPreset(string preset)
	{
		if (ActivePreset == preset) return;

		ActivePreset = preset;
		PresetChanged?.Invoke(preset);
	}

	public static string VersionLabel => $"(Vanilla v{VanillaVersion})";

	internal static void paintBrand(object sender, PaintEventArgs e)
	{
		var bar   = (MenuStrip)sender;
		int gap   = Math.Max(4, bar.DeviceDpi / 16);
		int left  = gap;
		int right = bar.Width - gap;

		foreach (ToolStripItem item in bar.Items)
		{
			if (!item.Available || item.Placement != ToolStripItemPlacement.Main)
				continue;

			if (item.Alignment == ToolStripItemAlignment.Right)
				right = Math.Min(right, item.Bounds.Left - gap);
			else
				left  = Math.Max(left, item.Bounds.Right + gap);
		}

		var color = SystemColors.GrayText;
		const TextFormatFlags flags = TextFormatFlags.VerticalCenter |
		                              TextFormatFlags.SingleLine |
		                              TextFormatFlags.NoPadding;

		int widthOf(string text)
		{
			return TextRenderer.MeasureText(e.Graphics, text, bar.Font, Size.Empty, flags).Width;
		}

		// 用于 Discord
		void draw(string text, int x, int width)
		{
			TextRenderer.DrawText(e.Graphics, text, bar.Font,
				new Rectangle(x, 0, width, bar.Height), color, flags);
		}

		int width = widthOf(VersionLabel);
		if (right - left < width) return;

		draw(VersionLabel, right - width, width);
		right -= width + gap;

		const string discord = "discord.columbina.pl"; //https://discord.com/invite/ujqC2EwF29
		width = widthOf(discord);

		if (right - left >= width)
			draw(discord, Math.Clamp((bar.Width - width) / 2, left, right - width), width);
	}
}

public partial class VanillaMenu { public void KAGWindow_createMenus()
{
	// 此函数在 MainWindow 类的实例上下文中执行

	string text(string zh, string en) => english ? en : zh;
	string pending = text("尚未实现！！", "Not Implemented !!");

	menu.add(this.fileMenu = new KAGMenuItem(this, text("文件(&F)", "&File"), 0, null, false));

		fileMenu.add(this.exitMenuItem = new KAGMenuItem(this, text("退出(&X)", "E&xit"), 0,
			onExitMenuItemClick, false));

	menu.add(this.displayMenu = new KAGMenuItem(this, text("显示(&V)", "&Display"), 0, null, false));

		displayMenu.add(this.windowedMenuItem = new KAGMenuItem(this, text("窗口模式(&W)", "&Windowed Mode"), 1,
			onWindowedMenuItemClick, false));
		displayMenu.add(this.fullScreenMenuItem = new KAGMenuItem(this, text("全屏模式(&F)", "&Fullscreen"), 1,
			onFullScreenMenuItemClick, false));

		displayMenu.add(new MenuItem(this, "-"));

		displayMenu.add(this.resetWindowSizeMenuItem = new KAGMenuItem(this, text("恢复默认窗口大小(&D)", "Restore &Default Window Size"), 0,
			/**/           onResetWindowSizeMenuItemClick, false));
		displayMenu.add(this.disableWindowResizeMenuItem = new KAGMenuItem(this, text("禁止调整窗口大小(&Z)", "Disable Window Resi&zing"), 0,
			/**/           onDisableWinwodResizeMenuItemClick, false));

	menu.add(this.languageMenu = new KAGMenuItem(this, text("语言(&L)", "&Language"), 0, null, false));

		languageMenu.add(new MenuItem(this, pending) { enabled = false });

	menu.add(this.gmMenu = new KAGMenuItem(this, text("GM(&G)", "&GM"), 0, null, false));

		gmMenu.add(new MenuItem(this, pending) { enabled = false });

	menu.add(this.sceneMenu = new KAGMenuItem(this, text("场景(&S)", "&Scene"), 0, null, false));

		sceneMenu.add(new MenuItem(this, pending) { enabled = false });

	menu.add(this.helpMenu = new KAGMenuItem(this, text("帮助(&H)", "&Help"), 0, null, false));

		helpMenu.add(this.helpAboutMenuItem = new KAGMenuItem(this, text("关于 Vanilla(&A)", "&About Vanilla"), 0,
			onHelpAboutMenuItemClick, false));

	menu.add(this.featuresMenu = new KAGMenuItem(this, text("功能(&T)", "Fea&tures"), 0, null, false));

		featuresMenu.add(new MenuItem(this, pending) { enabled = false });

	foreach (var item in menu.children.SelectMany(parent => parent.children).OfType<KAGMenuItem>())
		item.enabled = item.command != null;

	MainMenuStrip.Paint += paintBrand;

	/* DEBUG
	menu.add(this.debugMenu = new KAGMenuItem(this, "デバッグ(&D)", 0, null, false));

		debugMenu.add(this.loadScenarioMenuItem = new KAGMenuItem(this, "シナリオの読込み(&R)", 1,
			onExecDialogMenuItemClick, false));
		debugMenu.add(this.reloadScenarioMenuItem = new KAGMenuItem(this, "シナリオの再読込み(&R)", 1,
			onReloadScenarioMenuItemClick, false));
		debugMenu.add(this.showConsoleMenuItem = new KAGMenuItem(this, "コンソール(&C)\tShift+F4", 1,
			onShowConsoleMenuItemClick, false));
		debugMenu.add(this.showControllerMenuItem = new KAGMenuItem(this, "コントローラ(&S)\tShift+F1", 1,
			onShowContollerMenuItemClick, false));

        debugMenu.add(new MenuItem(this, "-"));

		debugMenu.add(this.showControllerMenuItem = new KAGMenuItem(this, "システムリセット", 1,
																	resetAll, false));
        debugMenu.add(new MenuItem(this, "-"));

		debugMenu.add(this.debugLevelNoneMenuItem = new KAGMenuItem(this, "デバッグレベル:なし", 2,
			onDebugLevelNoneMenuItemClick, false));
		debugMenu.add(this.debugLevelSimpleMenuItem = new KAGMenuItem(this, "デバッグレベル:シンプル", 2,
			onDebugLevelSimpleMenuItemClick, false));
		debugMenu.add(this.debugLevelVerboseMenuItem = new KAGMenuItem(this, "デバッグレベル:詳細", 2,
			onDebugLevelVerboseMenuItemClick, false));

        debugMenu.add(new MenuItem(this, "-"));

		debugMenu.add(this.debugWinMenuItem = new KAGMenuItem(this, "デバッグ窓表示", 0,
			onDebugWinMenuItemClick, false));
    
        debugMenu.add(this.backToAutoLabelStoreMenuItem = new KAGMenuItem(this, "直前の通過記録に戻る\tShift+BS", 0,
			onBackToAutoLabelStoreMenuItemClick, false));

        debugMenu.add(new MenuItem(this, "-"));

		debugMenu.add(this.chDebugLogMenuItem = new KAGMenuItem(this, "KAGEXログモード", 0,
			onChDebugLogMenuItemClick, false));

        debugMenu.add(this.outputDebugLogMenuItem = new KAGMenuItem(this, "KAGEXログを出力する", 0,
			onOutputDebugLogMenuItemClick, false));

        debugMenu.add(new MenuItem(this, "-"));
    
		debugMenu.add(this.voiceSpeedMenu = new KAGMenuItem(this, "ボイス速度(&V)", 0, null, false));
			voiceSpeedMenu.add(this.voiceNormalSpeedMenuItem = new KAGMenuItem(this, "通常(&N)", 1,
				onVoiceSpeedMenuItemClick, false));
			voiceNormalSpeedMenuItem.speed = 1.0;
			voiceSpeedMenu.add(this.voiceOneHalfSpeedMenuItem = new KAGMenuItem(this, "1.5倍速(&F)", 1,
				onVoiceSpeedMenuItemClick, false));
			voiceOneHalfSpeedMenuItem.speed = 1.5;
			voiceSpeedMenu.add(this.voiceDoubleSpeedMenuItem = new KAGMenuItem(this, "2倍速(&D)", 1,
				onVoiceSpeedMenuItemClick, false));
			voiceDoubleSpeedMenuItem.speed = 2.0;
			voiceSpeedMenu.add(this.voiceDoubleHalfSpeedMenuItem = new KAGMenuItem(this, "2.5倍速(&E)", 1,
				onVoiceSpeedMenuItemClick, false));
			voiceDoubleHalfSpeedMenuItem.speed = 2.5;
			voiceSpeedMenu.add(this.voiceTripleSpeedMenuItem = new KAGMenuItem(this, "3倍速(&T)", 1,
				onVoiceSpeedMenuItemClick, false));
			voiceTripleSpeedMenuItem.speed = 3.0;
	*/
} }


// 以下为 KAG 菜单项类
public partial class KAGMenuItem : MenuItem
{
	public VanillaMenu owner;
	public Action<KAGMenuItem> command;
	bool _accessible = true;
	bool _enabled = true;
	public bool autoEnable = false;
	public string groupTag;


	public KAGMenuItem(VanillaMenu window, string caption, int group, Action<KAGMenuItem> command, bool autoenable) : base(window, caption)
	{
		base.onClick = onClick;
		this.owner = window;
		this.command = command;
		this.autoEnable = autoenable;
		if(group!=0)
		{
			this.group = group;
			this.radio = true;
		}
	}

	public override void finalize()
	{
		owner = null;
		command = null;
		base.finalize();
	}

	// 根据 groupTag 重新分配组号
	public List<string> resetChildItemGrouping() {
		var list = this.children; var sorted = new MenuItem[list.Count];
		var grpMap = new Dictionary<string,int>(); var grpList = new List<string> { null }; int grp = 0;
		for (var i = 0; i < list.Count; i++) {
			var item = list[i];
			if (item != null) sorted[item.index] = item;
		}
		for (var i = 0; i < sorted.Length; i++) {
			if (sorted[i] is KAGMenuItem item) {
				if (item.radio && !string.IsNullOrEmpty(item.groupTag)) {
					if (!grpMap.ContainsKey(item.groupTag)) {
						grpMap[item.groupTag] = item.group = ++grp;
						grpList.Add(item.groupTag);
					} else
						item.group = grpMap[item.groupTag];
				}
			}
		}
		return grpList;
	}

	public override bool enabled  // 重写基类属性
	{
		get { return _enabled; }
		set { _enabled = value; base.enabled = _accessible && _enabled; }
	}

	public bool accessible
	{
		get { return _accessible; }
		set { _accessible = value; base.enabled = _accessible && _enabled; }
	}

	public void click()
	{
		// 处理点击事件
		if (_accessible && _enabled)
			command?.Invoke(this);
	}

	public new void onClick()
	{
		base.invokeClick();
		click();
	}

	public void removeSeparator(int index) {
		var list = children; MenuItem item; int found = -1; var removes = new Stack<MenuItem>();
		for (int i = 0, cnt = list.Count; i < cnt; i++) {
			if ((item = list[i]) != null && item.caption == "-") {
				found++;
				if (index < 0 || index == found) {
					removes.Push(item);
					if (index >= 0) break;
				}
			}
		}
		while (removes.TryPop(out item)) remove(item);
	}
}


// 使用 showModal 仅显示窗口的菜单栏
public class PopupMenuWindow : PoolWindow
{
	VanillaMenu owner; bool exev;
	int autoclose; // 自动关闭模式 0：不关闭，-1：鼠标操作，1：键盘操作
	public PopupMenuWindow(VanillaMenu win, int ac, int? x = null, int? y = null, int? w = null, bool show = true) {
		Owner = win;
		owner = win;
		autoclose = ac;

		// 设置窗口样式
		innerSunken = false;
		borderStyle = bsNone;
		showScrollBars = false;

		menu.visible = true;
		if (win.registerExEvent != null) {
			win.registerExEvent();
			{
				win.onNonCapMouseEvent = (rg, ev) => {
					if (IsDisposed) return false;
					if (exev && autoclose < 0 && ev == 0x0200) close();
					return (rg == -2);
				};
				win.enableNCMouseEvent = exev = true;
			}
		} else if (autoclose != 0) {
			var f10 = new MenuItem(this, "");
			menu.add(f10);
			f10.shortcut = "F10";
			f10.onClick = close;
			f10.visible = false;
			this.onKeyDown = (key, shift) => {
				if (key == Keys.Escape && autoclose != 0) close();
				return superKeyDown(key, shift);
			};
		}
		// 从原窗口复制菜单
		copyMenu(menu, win.menu.children);
		if (win.gmMenu != null) MainMenuStrip.Paint += VanillaMenu.paintBrand;

		// 确定窗口位置
		if (!win.IsHandleCreated) {
			x ??= win.Left;
			y  ??= win.Top;
			w ??= win.ClientSize.Width;
		} else {
			var rect = win.getClientRect();
			x ??= rect.X;
			y ??= rect.Y;
			w ??= rect.Width;
		}
		setPos(x.Value, y.Value);
		setInnerSize(w.Value, 1);
//		height--;

		if (autoclose > 0) {
			setMessageHook(true, "SHOWWINDOW");
		}
		if (show) showModal();
	}
	public override void finalize() { base.finalize(); }

	public override void onWindowsMessageHook(int msg, nint wp, nint lp) {
		setMessageHook(false);
		focusMenuByKey();
	}

	bool _closed; Action _closeExec;
	public override void close() {
		if (IsDisposed || _closed) return;
		if (exev) {
			owner.enableNCMouseEvent = exev = false;
			owner.onNonCapMouseEvent = null;
		}
		_closed = true;
		base.close();
	}
	public override bool onCloseQuery() {
		//dm("onCloseQuery", _closeExec);
		if (_closeExec != null) {
			_closeExec();
			_closeExec = null;
		}
		return base.onCloseQuery();
	}

	// 复制菜单
	public void copyMenu(MenuItem dst, List<MenuItem> srclist) {
		var items = new List<(MenuItem item, MenuItem src)>();
		for (var i = 0; i < srclist.Count; i++) {
			var src = srclist[i]; bool hasCh = src.children.Count > 0;
			var caption = src.caption;
			var item = new MenuItem(this, caption);
			{
				item.group    = src.group;
				item.radio    = src.radio;
				item.@checked  = src.@checked;
				item.shortcut = src.shortcut;
				item.enabled  = src.enabled;
				item.visible  = src.visible;
				item.exp      = src.onClick;
				if (!hasCh) item.onClick  = () => {
					//dm("onClick", exp);
					var win = this;
					if (!win.IsDisposed) {
						if (win._closed) item.exp?.Invoke();
						else {
							win._closeExec = item.exp;
							win.close();
						}
					}
				};
			}
			add(item);
			dst.add(item);
			items.Add((item, src));
			// 递归复制子菜单
			if (hasCh) copyMenu(item, src.children);
		}
		// 设置菜单项顺序
		items.Sort((a,b) => a.src.index.CompareTo(b.src.index));
		for (var i = 0; i < items.Count; i++)
			items[i].item.index = items[i].src.index;

		// 设置 rightJustify 和 bmpItem
		for (var i = 0; i < items.Count; i++) {
			var (item, src) = items[i];
			item.bmpItem      = src.bmpItem      != null ? src.bmpItem      : item.bmpItem;
			item.rightJustify = src.rightJustify;
		}
	}
	public override void onMouseLeave() {
		// 鼠标移出窗口时自动关闭
		if (autoclose != 0) close();
		base.onMouseLeave();
	}
	public override void onExitMenuLoop() {
		if (autoclose > 0) close();
	}
	public bool superKeyDown(Keys key, Keys shift) { return base.handleKey(key, shift); }
}

/**
 * 添加或移除最小化、最大化、还原和关闭菜单项（原版需要 WindowEx 插件）
 * @param win Window 实例
 * @param min 最小化 -1：禁用 0：隐藏 1：显示
 * @param max 最大化 -1：禁用 0：隐藏 1：显示
 * @param res 还原   -1：禁用 0：隐藏 1：显示
 * @param cls 关闭   -1：禁用 0：隐藏 1：显示
 */
public partial class VanillaMenu { public static void SetWindowControlMenu(VanillaMenu win, int min, int max, int res, int cls) {
	if (win == null) return;
	ControlsMenu btns; string tag = "__windowControlMenus";
	if (!win.buttons.ContainsKey(tag)) {
		var names = (win.windowControlMenusNames != null) ?
			/**/            win.windowControlMenusNames : new ControlNames();
		// 创建菜单项
		btns = new ControlsMenu(
		minimize: new MenuItem(win, names.minimize ?? ""),
		maximize: new MenuItem(win, names.maximize ?? ""),
		restore:  new MenuItem(win, names.restore  != null ? names.restore  : ""),
		close:    new MenuItem(win, names.close    != null ? names.close    : "")
			);
		{
			btns.minimize.icon = btns.minimize.caption != "" ? MenuItem.biPopupMinimize : MenuItem.biMinimize;
			btns.maximize.icon =                  MenuItem.biPopupMaximize;
			btns.restore.icon = btns.restore.caption != "" ? MenuItem.biPopupRestore  : MenuItem.biRestore;
			btns.close   .icon = btns.close.caption != "" ? MenuItem.biPopupClose    : MenuItem.biClose;
			
			// 处理点击事件
			btns.minimize.onClick = win.minimize;
			btns.maximize.onClick = win.maximize;
			btns.close   .onClick = win.close;
			btns.restore .onClick = () => {
				if (win.fullScreened) win.onWindowedMenuItemClick?.Invoke(win.windowedMenuItem);
				else win.showRestore();
			};

			// 将菜单项交给窗口管理
			win.add(btns.minimize);
			win.add(btns.maximize);
			win.add(btns.restore);
			win.add(btns.close);
		}
		/**/win.buttons[tag] = btns;
	}
	btns =  win.buttons[tag];
	{
		// 添加菜单项
		MenuItem first = null; MenuItem add(MenuItem item, MenuItem f) {
			win.menu.add(item);
			return (f == null) ? item : f;
		}
		void reset(MenuItem item) {
			var parent = item.parent;
			if (parent != null) {
				try {
					if (parent.children.Contains(item))
						item.rightJustify = false;
				} catch(Exception e) {
					System.Diagnostics.Debug.WriteLine(e.Message);
				}
				parent.remove(item);
			}
		}
		reset(btns.minimize);
		reset(btns.maximize);
		reset(btns.restore );
		reset(btns.close   );
		if (min != 0) first = add(btns.minimize, first);
		if (max != 0) first = add(btns.maximize, first);
		if (res != 0) first = add(btns.restore,  first);
		if (cls != 0) first = add(btns.close,    first);

		// 设置图标
		if (min != 0) btns.minimize.bmpItem = btns.minimize.icon;
		if (max != 0) btns.maximize.bmpItem = btns.maximize.icon;
		if (res != 0) btns.restore .bmpItem = btns.restore .icon;
		if (cls != 0) btns.close   .bmpItem = btns.close   .icon;

		// 设置菜单项的启用状态
		if (min != 0) btns.minimize.enabled = (min > 0);
		if (max != 0) btns.maximize.enabled = (max > 0);
		if (res != 0) btns.restore .enabled = (res > 0);
		if (cls != 0) btns.close   .enabled = (cls > 0);

		// 右对齐
		if (first != null) first.rightJustify = true;
	}
} }

public partial class VanillaMenu
{
	public bool english;
	public KAGMenuItem fileMenu;
	public KAGMenuItem displayMenu;
	public KAGMenuItem languageMenu;
	public KAGMenuItem gmMenu;
	public KAGMenuItem sceneMenu;
	public KAGMenuItem helpMenu;
	public KAGMenuItem featuresMenu;
    //public KAGMenuItem debugMenu;
    //public KAGMenuItem devLevelMenu;
    //public KAGMenuItem aiMenu;
    //public KAGMenuItem gmTalkMenu;

    public KAGMenuItem exitMenuItem;
	public KAGMenuItem windowedMenuItem;
	public KAGMenuItem fullScreenMenuItem;
	public KAGMenuItem resetWindowSizeMenuItem;
	public KAGMenuItem disableWindowResizeMenuItem;
	public KAGMenuItem helpAboutMenuItem;

	public Action<KAGMenuItem> onExitMenuItemClick;
	public Action<KAGMenuItem> onWindowedMenuItemClick;
	public Action<KAGMenuItem> onFullScreenMenuItemClick;
	public Action<KAGMenuItem> onResetWindowSizeMenuItemClick;
	public Action<KAGMenuItem> onDisableWinwodResizeMenuItemClick;
	public Action<KAGMenuItem> onHelpAboutMenuItemClick;

}


// GPT6.3Astra这一点可以在日后妥善实施后进行更改。| 12/26/2026
public class MenuItem
{
    public readonly List<MenuItem> children = new();
    public MenuItem parent;
    public string caption;
    public int group;
    public bool radio;
    public Action onClick, exp;
    public event Action Click;
    public string icon;
    public const string biPopupMinimize = "−", biMinimize = "−", biPopupMaximize = "□",
        biPopupRestore = "❐", biRestore = "❐", biPopupClose = "×", biClose = "×";
    public readonly ToolStripItem native;
    readonly MenuStrip strip;
    ToolStripItemCollection collection => strip?.Items ?? ((ToolStripMenuItem)native).DropDownItems;

    public MenuItem(PoolWindow window, string caption)
    {
        this.caption = caption;
        native = caption == "-" ? new ToolStripSeparator() : new ToolStripMenuItem(caption);
        native.Click += (_, _) => onClick?.Invoke();
        onClick = invokeClick;
    }

    internal MenuItem(MenuStrip root) { strip = root; }
    public void invokeClick() => Click?.Invoke();
    public virtual void finalize() => native?.Dispose();
    public void add(MenuItem item)
    {
        item.parent?.remove(item);
        item.parent = this;
        children.Add(item);
        collection.Add(item.native);
    }
    public void remove(MenuItem item)
    {
        if (!children.Remove(item)) return;
        collection.Remove(item.native);
        item.parent = null;
    }
    public int index
    {
        get => parent?.children.IndexOf(this) ?? -1;
        set
        {
            if (parent == null || index == value) return;
            parent.children.Remove(this);
            int pos = Math.Clamp(value, 0, parent.children.Count);
            parent.children.Insert(pos, this);
            parent.collection.Remove(native);
            parent.collection.Insert(pos, native);
        }
    }
    public virtual bool enabled { get => native.Enabled; set => native.Enabled = value; }
    public bool visible
    {
        get => strip != null ? strip.Visible : native.Available;
        set { if (strip != null) strip.Visible = value; else native.Available = value; }
    }
    public bool @checked
    {
        get => native is ToolStripMenuItem item && item.Checked;
        set { if (native is ToolStripMenuItem item) item.Checked = value; }
    }
    public string shortcut
    {
        get => native is ToolStripMenuItem item ? item.ShortcutKeyDisplayString : null;
        set
        {
            if (native is not ToolStripMenuItem item) return;
            item.ShortcutKeyDisplayString = value;
            if (!string.IsNullOrEmpty(value) && new KeysConverter().ConvertFromInvariantString(value) is Keys keys)
                item.ShortcutKeys = keys;
        }
    }
    public string bmpItem
    {
        get => icon;
        set { icon = value; if (string.IsNullOrEmpty(caption)) native.Text = value; }
    }
    public bool rightJustify
    {
        get => native.Alignment == ToolStripItemAlignment.Right;
        set => native.Alignment = value ? ToolStripItemAlignment.Right : ToolStripItemAlignment.Left;
    }
}

public class PoolWindow : Form
{
    public readonly MenuItem menu;
    public bool innerSunken, showScrollBars;
    public const FormBorderStyle bsNone = FormBorderStyle.None;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public FormBorderStyle borderStyle { set => FormBorderStyle = value; }
    public Func<Keys,Keys,bool> onKeyDown;
    bool hook;
    readonly HashSet<MenuItem> registered = new();
    public PoolWindow()
    {
        MainMenuStrip = new MenuStrip();
        Controls.Add(MainMenuStrip);
        menu = new MenuItem(MainMenuStrip);
        MainMenuStrip.MouseLeave += (_, _) => {
            if (!MainMenuStrip.ContainsFocus && !ClientRectangle.Contains(PointToClient(Cursor.Position))
                && !MainMenuStrip.Items.OfType<ToolStripMenuItem>().Any(i => i.DropDown.Visible)) onMouseLeave();
        };
        MainMenuStrip.MenuDeactivate += (_, _) => {
            if (!IsDisposed && IsHandleCreated) BeginInvoke(onExitMenuLoop);
        };
        Shown += (_, _) => { if (hook) onWindowsMessageHook(0x18, 1, 0); };
        FormClosing += (_, e) => e.Cancel = !onCloseQuery();
    }
    public void add(MenuItem item) => registered.Add(item);
    public virtual void finalize() => Dispose();
    protected override void Dispose(bool disposing)
    {
        if (disposing) foreach (var item in registered) item.native.Dispose();
        base.Dispose(disposing);
    }
    public virtual void close() { if (IsHandleCreated || onCloseQuery()) Close(); }
    public virtual bool onCloseQuery() => true;
    public virtual void onMouseLeave() {}
    public virtual void onExitMenuLoop() {}
    public virtual void onWindowsMessageHook(int msg, nint wp, nint lp) {}
    public void setMessageHook(bool state, string message = null) => hook = state;
    public void focusMenuByKey()
    {
        MainMenuStrip.Focus();
        MainMenuStrip.Items.OfType<ToolStripItem>().FirstOrDefault(i => i.Available && i.Enabled)?.Select();
    }
    public void setPos(int x, int y) { StartPosition = FormStartPosition.Manual; Location = new Point(x,y); }
    public void setInnerSize(int w, int h) => ClientSize = new Size(w, MainMenuStrip.PreferredSize.Height + h);
    public void showModal() => ShowDialog(Owner);
    public bool handleKey(Keys key, Keys shift) => false;
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F10 && menu.children.Find(i => i.shortcut == "F10") is MenuItem f10)
        { f10.onClick?.Invoke(); return true; }
        if (onKeyDown?.Invoke(keyData & Keys.KeyCode, keyData & Keys.Modifiers) == true || IsDisposed) return true;
        return base.ProcessCmdKey(ref msg, keyData);
    }
}

public partial class VanillaMenu : PoolWindow
{
    public bool fullScreened, enableNCMouseEvent;
    public Action registerExEvent;
    public Func<int,int,bool> onNonCapMouseEvent;
    public record ControlsMenu(MenuItem minimize, MenuItem maximize, MenuItem restore, MenuItem close);
    public record ControlNames(string minimize = null, string maximize = null, string restore = null, string close = null);
    public ControlNames windowControlMenusNames;
    readonly Dictionary<string,ControlsMenu> buttons = new();
    public Rectangle getClientRect() => RectangleToScreen(ClientRectangle);
    public void minimize() => WindowState = FormWindowState.Minimized;
    public void maximize() => WindowState = FormWindowState.Maximized;
    public void showRestore() => WindowState = FormWindowState.Normal;
    protected override void WndProc(ref Message m)
    {
        if (enableNCMouseEvent && m.Msg == 0xA0 && onNonCapMouseEvent?.Invoke((int)m.WParam, 0x0200) == true) return;
        base.WndProc(ref m);
    }
}
