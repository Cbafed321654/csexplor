using System;
using System.Drawing;
using System.IO;
using System.Xml;
using System.Diagnostics;
using System.Windows.Forms;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
[assembly:AssemblyTitle("CSExplorer")]
[assembly:AssemblyDescription("CSExplorer")]
[assembly:AssemblyConfiguration("")]
[assembly:AssemblyCompany("Cbafed")]
[assembly:AssemblyProduct("CSExplorer")]
[assembly:AssemblyCopyright("Copyright © Cbafed 2026")]
[assembly:AssemblyTrademark("")]
[assembly:AssemblyCulture("")]
[assembly:ComVisible(false)]
[assembly:AssemblyVersion("1.0.0.0")]
[assembly:AssemblyFileVersion("1.0.0.0")]
namespace Local
{
	public class Menu : System.Windows.Forms.Form
	{
		string[] paths;
		string[] labels;
		ListBox startmenu;
		Panel selection;
		Button start;
		Button exit;
		Button edit;
		Button rld;
		private Font globalf;
		private Font globalfb;
		private Color li_de_bg;
		private Color li_de_fg;
		private Color li_se_bg;
		private Color li_se_fg;
		[DllImport("user32.dll")]
		static extern bool ShowWindow(IntPtr hWnd,int nCmdShow);
		[DllImport("user32.dll")]
		static extern int GetSystemMetrics(int nIndex);
		public Menu()
		{
			globalf=new Font("Arial",9F,System.Drawing.FontStyle.Regular);
			globalfb=new Font("Arial",9F,System.Drawing.FontStyle.Bold);
			this.StartPosition=System.Windows.Forms.FormStartPosition.Manual;
			this.FormBorderStyle=System.Windows.Forms.FormBorderStyle.None;
			this.Location=new Point(0,GetSystemMetrics(1)-648);
			this.Size=new Size(350,600);
			this.Text="Menu";
			this.Icon=System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
			startmenu=new ListBox();
			startmenu.Dock=DockStyle.Fill;
			startmenu.DrawItem += new DrawItemEventHandler(Startmenu_Draw);
			startmenu.DrawMode = DrawMode.OwnerDrawVariable;
			selection=new Panel();
			selection.Size=new Size(30,30);
			selection.Dock=DockStyle.Top;
			start=new Button();
			start.BackColor=Color.White;
			start.Text="Run";
			start.Size=new Size(50,30);
			start.Location=new Point(0,0);
			start.Click+=new EventHandler(Start_Click);
			start.Font=globalf;
			exit=new Button();
			exit.BackColor=Color.White;
			exit.Text="X";
			exit.Size=new Size(30,30);
			exit.Location=new Point(320,0);
			exit.Click+=new EventHandler(Exit_Click);
			exit.Font=globalfb;
			edit=new Button();
			edit.BackColor=Color.White;
			edit.Text="Edit...";
			edit.Size=new Size(50,30);
			edit.Location=new Point(50,0);
			edit.Click+=new EventHandler(Edit_Click);
			edit.Font=globalf;
			rld=new Button();
			rld.BackColor=Color.White;
			rld.Text="Reload";
			rld.Size=new Size(60,30);
			rld.Location=new Point(100,0);
			rld.Click+=new EventHandler(Rld_Click);
			rld.Font=globalf;
			selection.Controls.Add(start);
			selection.Controls.Add(exit);
			selection.Controls.Add(edit);
			selection.Controls.Add(rld);
			this.KeyPreview=true;
			this.Deactivate+=new EventHandler(Form2_Deactivate);
			this.KeyDown+=new System.Windows.Forms.KeyEventHandler(Form2_KeyDown);
			this.Controls.Add(startmenu);
			this.Controls.Add(selection);
			LoadArray();
			LoadColors();
		}
		private void LoadColors()
		{
			System.Xml.XmlDocument xml=new System.Xml.XmlDocument();
			xml.Load((System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(),"bar.xml")).Replace((char)0x5C,'/'));
			string[] colors=xml.DocumentElement.ChildNodes[6].InnerXml.Split('|');
			string listcol=colors[0];
			string selcol=colors[1];
			string[] licol=listcol.Split(';');
			string listbgstr=licol[0].Replace("bg%","");
			li_de_bg=ColorTranslator.FromHtml("#"+listbgstr);
			string listfgstr=licol[1].Replace("fg%","");
			li_de_fg=ColorTranslator.FromHtml("#"+listfgstr);
			string[] secol=selcol.Split(';');
			string sebgstr=secol[0].Replace("bg%","");
			li_se_bg=ColorTranslator.FromHtml("#"+sebgstr);
			string sefgstr=secol[1].Replace("fg%","");
			li_se_fg=ColorTranslator.FromHtml("#"+sefgstr);
			startmenu.BackColor=li_de_bg;
		}
		private void Startmenu_Draw(object sender,DrawItemEventArgs e)
		{
			ListBox list=(ListBox)sender;
			string txt=list.GetItemText(list.Items[e.Index]);
			if((e.State & DrawItemState.Selected)==DrawItemState.Selected)
			{
				SolidBrush bru_bg=new SolidBrush(li_se_bg);
				SolidBrush bru_fg=new SolidBrush(li_se_fg);
				e.Graphics.FillRectangle(bru_bg,e.Bounds);
				e.Graphics.DrawString(txt,e.Font,bru_fg,e.Bounds);
				bru_bg.Dispose();
				bru_fg.Dispose();
			}
			else
			{
				SolidBrush bru_bg=new SolidBrush(li_de_bg);
				SolidBrush bru_fg=new SolidBrush(li_de_fg);
				e.Graphics.FillRectangle(bru_bg,e.Bounds);
				e.Graphics.DrawString(txt,e.Font,bru_fg,e.Bounds);
				bru_bg.Dispose();
				bru_fg.Dispose();
			}
		}
		private void Form2_KeyDown(object sender,System.Windows.Forms.KeyEventArgs e)
		{
			if(e.KeyCode==System.Windows.Forms.Keys.Enter)
			{
				try
				{
					System.Diagnostics.Process.Start(paths[startmenu.SelectedIndex]);
					ShowWindow(this.Handle,0);
				}
				catch(System.Exception ex)
				{
					System.Console.WriteLine(ex.Message);
				}
			}
			if(e.KeyCode==System.Windows.Forms.Keys.Escape)
			{
				ShowWindow(this.Handle,0);
			}
		}
		private void Form2_Deactivate(object sender,System.EventArgs e)
		{
			ShowWindow(this.Handle,0);
		}
		private void Start_Click(object sender,System.EventArgs e)
		{
			try
			{
				System.Diagnostics.Process.Start(paths[startmenu.SelectedIndex]);
				ShowWindow(this.Handle,0);
			}
			catch(System.Exception ex)
			{
				System.Console.WriteLine(ex.Message);
			}
		}
		private void Exit_Click(object sender,System.EventArgs e)
		{
			ShowWindow(this.Handle,0);
		}
		private void Edit_Click(object sender,System.EventArgs e)
		{
			if(System.IO.File.Exists(System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(),"bar.xml")))
			{
				System.Diagnostics.Process.Start(@"C:\Windows\notepad.exe",System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(),"bar.xml"));
			}
			else
			{
				string content="<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<Application>\n<ListPaths></ListPaths>\n<ListLabels></ListLabels>\n<StartMenuIcon></StartMenuIcon>\n<TaskbarShortcutLabels></TaskbarShortcutLabels>\n<TaskbarShortcutPaths></TaskbarShortcutPaths>\n<TaskbarShortcutStyle></TaskbarShortcutStyle>\n</Application>";
				System.IO.File.WriteAllText(System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(),"bar.xml"),content);
				System.Diagnostics.Process.Start(@"C:\Windows\notepad.exe",System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(),"bar.xml"));
			}
			ShowWindow(this.Handle,0);
		}
		private void Rld_Click(object sender,System.EventArgs e)
		{
			System.Diagnostics.Process.Start(System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(),"exp.exe"));
			System.Windows.Forms.Application.Exit();
		}
		private void LoadArray()
		{
			
			System.Xml.XmlDocument xml=new System.Xml.XmlDocument();
			xml.Load((System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(),"bar.xml")).Replace((char)0x5C,'/'));
			labels=xml.DocumentElement.ChildNodes[1].InnerXml.Split((char)0x7C);
			string pathmod=xml.DocumentElement.ChildNodes[0].InnerXml;
			if(pathmod.IndexOf("%ORIGIN%")!=-1)
			{
				pathmod=pathmod.Replace("%ORIGIN%",System.IO.Directory.GetCurrentDirectory());
			}
			if(pathmod.IndexOf("%USER%")!=-1)
			{
				pathmod=pathmod.Replace("%USER%",System.Environment.GetEnvironmentVariable("USERPROFILE"));
			}
			paths=pathmod.Split((char)0x7C);
			for (int i=0;i<paths.Length;i++)
			{
				startmenu.Items.AddRange(new object[] {labels[i]});
			}
		}
	}
	public class Program : System.Windows.Forms.Form
	{
		System.Windows.Forms.WebBrowser wb;
		Button listb;
		System.Windows.Forms.Label l;
		System.Windows.Forms.Timer battery;
		Panel batteryCanvas;
		Menu m;
		float percentage=0;
		[DllImport("user32.dll")]
		static extern bool ShowWindow(IntPtr hWnd,int nCmdShow);
		[DllImport("user32.dll")]
		static extern int GetSystemMetrics(int nIndex);
		public Program()
		{
			percentage=System.Windows.Forms.SystemInformation.PowerStatus.BatteryLifePercent;
			batteryCanvas=new Panel();
			batteryCanvas.Location=new Point((System.Windows.Forms.Screen.PrimaryScreen.WorkingArea.Width)-300,0);
			batteryCanvas.Size=new Size(50,48);
			batteryCanvas.Paint+=new PaintEventHandler(BatteryCanvas_Paint);
			Font taskfont=new Font("Arial",9F,System.Drawing.FontStyle.Regular);
			wb=new System.Windows.Forms.WebBrowser();
			wb.Size=new Size(200,48);
			wb.Location=new Point(GetSystemMetrics(0)-200,0);
			string link=System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(),"clock.htm").Replace((char)0x5C,(char)0x2F);
			Uri url=new Uri(link);
			wb.ScrollBarsEnabled=false;
			wb.IsWebBrowserContextMenuEnabled=false;
			wb.AllowWebBrowserDrop=false;
			wb.Navigate(url);
			wb.AllowNavigation=false;
			listb=new Button();
			listb.Text="Start Menu";
			listb.Click+=new EventHandler(Listb_Click);
			listb.Size=new Size(48,48);
			LoadIcon();
			l=new Label();
			l.Text=(System.Windows.Forms.SystemInformation.PowerStatus.BatteryLifePercent*100).ToString()+"%";
			l.Location=new Point(GetSystemMetrics(0)-250,18);
			l.Font=taskfont;
			battery=new Timer();
			battery.Interval=5000;
			battery.Tick+=new System.EventHandler(Battery_Tick);
			battery.Start();
			this.Text="Host";
			this.Icon=System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
			this.TopMost=true;
			this.DoubleBuffered=true;
			this.StartPosition=System.Windows.Forms.FormStartPosition.Manual;
			this.FormBorderStyle=System.Windows.Forms.FormBorderStyle.None;
			this.Location=new Point(0,GetSystemMetrics(1)-48);
			this.Size=new System.Drawing.Size(GetSystemMetrics(0),48);
			this.FormClosed+=new FormClosedEventHandler(Form1_Close);
			this.Controls.Add(wb);
			this.Controls.Add(listb);
			this.Controls.Add(l);
			this.Controls.Add(batteryCanvas);
			LoadShortcuts();
		}
		private void Battery_Tick(object sender,EventArgs e)
		{
			percentage=System.Windows.Forms.SystemInformation.PowerStatus.BatteryLifePercent;
			if(l.Text !=(System.Windows.Forms.SystemInformation.PowerStatus.BatteryLifePercent*100).ToString()+"%")
			{
				l.Text=(System.Windows.Forms.SystemInformation.PowerStatus.BatteryLifePercent*100).ToString()+"%";
			}
			batteryCanvas.Invalidate();
		}
		private void BatteryCanvas_Paint(object sender,PaintEventArgs e)
		{
			Pen blackPen=new Pen(Color.Black,2);
			e.Graphics.DrawRectangle(blackPen,batteryCanvas.ClientRectangle);
			Rectangle avail=new Rectangle(0,(int)((float)batteryCanvas.Size.Height*Math.Abs(percentage-1)),batteryCanvas.Size.Width,(int)((float)batteryCanvas.Size.Height*percentage));
			if((System.Windows.Forms.SystemInformation.PowerStatus.BatteryChargeStatus&System.Windows.Forms.BatteryChargeStatus.Charging)==System.Windows.Forms.BatteryChargeStatus.Charging)
			{
				e.Graphics.FillRectangle(Brushes.LightGreen,avail);
			}
			else
			{
				e.Graphics.FillRectangle(Brushes.Green,avail);
			}
			blackPen.Dispose();
		}
		public void LoadShortcuts()
		{
			System.Xml.XmlDocument xml=new System.Xml.XmlDocument();
			xml.Load((System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(),"bar.xml")).Replace((char)0x5C,'/'));
			string pathmod=xml.DocumentElement.ChildNodes[4].InnerXml;
			if(pathmod.IndexOf("%ORIGIN%")!=-1)
			{
				pathmod=pathmod.Replace("%ORIGIN%",System.IO.Directory.GetCurrentDirectory());
			}
			if(pathmod.IndexOf("%USER%")!=-1)
			{
				pathmod=pathmod.Replace("%USER%",System.Environment.GetEnvironmentVariable("USERPROFILE"));
			}
			string[] paths; paths=pathmod.Split((char)0x7C);
			string[] labels; labels=xml.DocumentElement.ChildNodes[3].InnerXml.Split('|');
			int[] odd=new int[labels.Length];
			for(int i=0;i<labels.Length;i++)
			{
				odd[i]=1+(2*i);
			}
			for(int i=0;i<labels.Length;i++)
			{
				Button shortcut=new Button();
				shortcut.Location=new Point(odd[i]*48,0);
				shortcut.Size=new Size(96,48);
				shortcut.Text=labels[i];
				shortcut.Tag=paths[i];
				shortcut.Click+=new EventHandler(Shortcut_Click);
				string[] ecnfg=xml.DocumentElement.ChildNodes[5].InnerXml.Split('|');
				string[] props=ecnfg[i].Split(';');
				for(int j=0;j<props.Length;j++)
				{
					string[] vals; vals=props[j].Split('%');
					if(vals[0]=="font")
					{
						string[] propsep=vals[1].Split(',');
						int fsprp=0;
						if(propsep[2]=="regular")
						{
							fsprp=0;
						}
						if(propsep[2]=="bold")
						{
							fsprp=1;
						}
						if(propsep[2]=="italic")
						{
							fsprp=2;
						}
						if(propsep[2]=="underline")
						{
							fsprp=4;
						}
						if(propsep[2]=="strikeout")
						{
							fsprp=8;
						}
						Font taskfont=new Font(propsep[0],float.Parse(propsep[1]),(System.Drawing.FontStyle)fsprp);
						shortcut.Font=taskfont;
					}
					if(vals[0]=="bg")
					{
						Color bg=ColorTranslator.FromHtml("#"+vals[1]);
						shortcut.BackColor=bg;
					}
					if(vals[0]=="fg")
					{
						Color fg=ColorTranslator.FromHtml("#"+vals[1]);
						shortcut.ForeColor=fg;
					}
					if(vals[0]=="align")
					{
						if(vals[1]=="tl")
						{
							shortcut.TextAlign=(System.Drawing.ContentAlignment)1;
						}
						if(vals[1]=="tc")
						{
							shortcut.TextAlign=(System.Drawing.ContentAlignment)2;
						}
						if(vals[1]=="tr")
						{
							shortcut.TextAlign=(System.Drawing.ContentAlignment)4;
						}
						if(vals[1]=="ml")
						{
							shortcut.TextAlign=(System.Drawing.ContentAlignment)16;
						}
						if(vals[1]=="mc")
						{
							shortcut.TextAlign=(System.Drawing.ContentAlignment)32;
						}
						if(vals[1]=="mr")
						{
							shortcut.TextAlign=(System.Drawing.ContentAlignment)64;
						}
						if(vals[1]=="bl")
						{
							shortcut.TextAlign=(System.Drawing.ContentAlignment)256;
						}
						if(vals[1]=="bc")
						{
							shortcut.TextAlign=(System.Drawing.ContentAlignment)512;
						}
						if(vals[1]=="br")
						{
							shortcut.TextAlign=(System.Drawing.ContentAlignment)1024;
						}
					}
				}
				this.Controls.Add(shortcut);
			}
		}
		public void Shortcut_Click(object sender,EventArgs e)
		{
			Button sndr=(Button)sender;
			System.Diagnostics.Process.Start(sndr.Tag.ToString());
		}
		public void LoadIcon()
		{
			System.Xml.XmlDocument xml=new System.Xml.XmlDocument();
			xml.Load((System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(),"bar.xml")).Replace((char)0x5C,'/'));
			string pathmod=xml.DocumentElement.ChildNodes[2].InnerXml;
			if(pathmod.IndexOf("%ORIGIN%")!=-1)
			{
				pathmod=pathmod.Replace("%ORIGIN%",System.IO.Directory.GetCurrentDirectory());
			}
			if(pathmod.IndexOf("%USER%")!=-1)
			{
				pathmod=pathmod.Replace("%USER%",System.Environment.GetEnvironmentVariable("USERPROFILE"));
			}
			if(System.IO.File.Exists(pathmod))
			{
				System.Drawing.Image img=System.Drawing.Image.FromFile(pathmod);
				listb.BackgroundImage=img;
				listb.Text="";
				listb.FlatStyle=FlatStyle.Flat;
			}
		}
		private void Listb_Click(object sender,EventArgs e)
		{
			if(m==null||m.IsDisposed)
			{
				m=new Menu();
			}
			if(m.Visible)
			{
				ShowWindow(m.Handle,0);
			}
			else
			{
				ShowWindow(m.Handle,5);
			}
		}
		private void Form1_Close(object sender,FormClosedEventArgs e)
		{
			battery.Tick-=Battery_Tick;
			battery.Dispose();
			batteryCanvas.Paint-=BatteryCanvas_Paint;
			batteryCanvas.Dispose();
			wb.Dispose();
			l.Dispose();
			listb.Click-=Listb_Click;
			listb.Dispose();
			this.Dispose();
		}
		[System.STAThread]
		static void Main(string[] args)
		{
			Application.Run(new Program());
		}
	}
}
