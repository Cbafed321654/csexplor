using System;
using System.Drawing;
using System.IO;
using System.Xml;
using System.Diagnostics;
using System.Windows.Forms;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
[assembly: AssemblyTitle("CSExplorer")]
[assembly: AssemblyDescription("CSExplorer")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Cbafed")]
[assembly: AssemblyProduct("CSExplorer")]
[assembly: AssemblyCopyright("Copyright © Cbafed 2026")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]
[assembly: ComVisible(false)]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
namespace Local
{
    public class Menu : Form
    {
        string[] paths;
        string[] labels;
        ListBox startmenu;
        Panel selection;
        Button start;
        Button exit;
        Button edit;
        Button rld;
        public Menu()
        {
            Font globalf = new Font("Arial",9F,System.Drawing.FontStyle.Regular);
            Font globalfb = new Font("Arial",9F,System.Drawing.FontStyle.Bold);
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Location = new Point(0,(System.Windows.Forms.Screen.PrimaryScreen.WorkingArea.Height)-600);
            this.Size = new Size(350,600);
            startmenu = new ListBox();
            startmenu.Dock = DockStyle.Fill;
            selection = new Panel();
            selection.Size = new Size(30,30);
            selection.Dock = DockStyle.Top;
            start = new Button();
            start.Text = "Run";
            start.Size = new Size(50,30);
            start.Location = new Point(0,0);
            start.Click += new EventHandler(Start_Click);
            start.Font = globalf;
            exit = new Button();
            exit.Text = "X";
            exit.Size = new Size(30,30);
            exit.Location = new Point(320,0);
            exit.Click += new EventHandler(Exit_Click);
            exit.Font = globalfb;
            edit = new Button();
            edit.Text = "Edit...";
            edit.Size = new Size(50,30);
            edit.Location = new Point(50,0);
            edit.Click += new EventHandler(Edit_Click);
            edit.Font = globalf;
            rld = new Button();
            rld.Text = "Reload";
            rld.Size = new Size(60,30);
            rld.Location = new Point(100,0);
            rld.Click += new EventHandler(Rld_Click);
            rld.Font = globalf;
            selection.Controls.Add(start);
            selection.Controls.Add(exit);
            selection.Controls.Add(edit);
            selection.Controls.Add(rld);
            this.Deactivate += new EventHandler(Form2_Deactivate);
            this.FormClosed += new FormClosedEventHandler(Form2_Close);
            this.Controls.Add(startmenu);
            this.Controls.Add(selection);
            LoadArray();
        }
        private void Form2_Deactivate(object sender,EventArgs e)
        {
            this.Close();
        }
        private void Form2_Close(object sender, FormClosedEventArgs e)
        {
            startmenu.Dispose();
            start.Dispose();
            exit.Dispose();
            edit.Dispose();
            rld.Dispose();
            selection.Dispose();
            this.Dispose();
        }
        private void Start_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(paths[startmenu.SelectedIndex]);
                this.Close();
            }
            catch(System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Edit_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(@"C:\Windows\notepad.exe",System.IO.Directory.GetCurrentDirectory()+(char)0x5C+"bar.xml");
            this.Close();
        }
        private void Rld_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(System.IO.Directory.GetCurrentDirectory()+(char)0x5C+"exp.exe");
            System.Windows.Forms.Application.Exit();
        }
        private void LoadArray()
        {
            System.IO.StreamReader txt = new System.IO.StreamReader(System.IO.Directory.GetCurrentDirectory()+(char)0x5C+"bar.xml");
            string text = txt.ReadToEnd();
            text = text.Substring(38,text.Length-38);
            txt.Close();
            System.Xml.XmlDocument xml = new System.Xml.XmlDocument();
            xml.LoadXml(text);
            System.Xml.XmlNode list = xml.FirstChild;
            string listpaths = list["ListPaths"].InnerXml;
            string listlabels = list["ListLabels"].InnerXml;
            paths = listpaths.Split((char)0x7C);
            labels = listlabels.Split((char)0x7C);
            for (int i=0;i<paths.Length;i++)
            {
                startmenu.Items.AddRange(new object[] {labels[i]});
            }
        }
    }
    public class Program : Form
    {
        WebBrowser wb;
        Button listb;
        Label l;
        Timer battery;
        public Program()
        {
            Font taskfont = new Font("Arial",9F,System.Drawing.FontStyle.Regular);
            wb = new WebBrowser();
            wb.Size = new Size(200,48);
            wb.Location = new Point((System.Windows.Forms.Screen.PrimaryScreen.WorkingArea.Width)-200,0);
            string link = System.IO.Directory.GetCurrentDirectory();
            link = link.Replace((char)0x5C,(char)0x2F);
            link = link+"/clock.htm";
            Uri url = new Uri(link);
            wb.ScrollBarsEnabled = false;
            wb.IsWebBrowserContextMenuEnabled = false;
            wb.AllowWebBrowserDrop = false;
            wb.Navigate(url);
            wb.AllowNavigation = false;
            listb = new Button();
            listb.Text = "Start Menu";
            listb.Click += new EventHandler(Listb_Click);
            listb.Size = new Size(48,48);
            LoadIcon();
            l = new Label();
            l.Text = (System.Windows.Forms.SystemInformation.PowerStatus.BatteryLifePercent*100).ToString()+"%";
            l.Location = new Point((System.Windows.Forms.Screen.PrimaryScreen.WorkingArea.Width)-250,18);
            l.Font = taskfont;
            battery = new Timer();
            battery.Interval = 5000;
            battery.Tick += new EventHandler(Battery_Tick);
            battery.Start();
            this.TopMost = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Location = new Point(0,(System.Windows.Forms.Screen.PrimaryScreen.WorkingArea.Height));
            this.Size = new Size((System.Windows.Forms.Screen.PrimaryScreen.WorkingArea.Width),48);
            this.FormClosed += new FormClosedEventHandler(Form1_Close);
            this.Controls.Add(wb);
            this.Controls.Add(listb);
            this.Controls.Add(l);
            LoadShortcuts();
        }
        private void Battery_Tick(object sender, EventArgs e)
        {
            l.Text = (System.Windows.Forms.SystemInformation.PowerStatus.BatteryLifePercent*100).ToString()+"%";
        }
        public void LoadShortcuts()
        {
            System.IO.StreamReader txt = new System.IO.StreamReader(System.IO.Directory.GetCurrentDirectory()+(char)0x5C+"bar.xml");
            string text = txt.ReadToEnd();
            text = text.Substring(38,text.Length-38);
            txt.Close();
            System.Xml.XmlDocument xml = new System.Xml.XmlDocument();
            xml.LoadXml(text);
            System.Xml.XmlNode list = xml.FirstChild;
            string listpaths = list["TaskbarShortcutPaths"].InnerXml;
            string listlabels = list["TaskbarShortcutLabels"].InnerXml;
            string[] paths; paths = listpaths.Split('|');
            string[] labels; labels = listlabels.Split('|');
            int[] odd = new int[labels.Length];
            for(int i=0;i<labels.Length;i++)
            {
                odd[i] = 1+(2*i);
            }
            for(int i=0;i<labels.Length;i++)
            {
                Font taskfont = new Font("Arial",9F,System.Drawing.FontStyle.Regular);
                Button shortcut = new Button();
                shortcut.Font = taskfont;
                shortcut.Location = new Point(odd[i]*48,0);
                shortcut.Size = new Size(96,48);
                shortcut.Text = labels[i];
                shortcut.Tag = paths[i];
                shortcut.Click += new EventHandler(Shortcut_Click);
                this.Controls.Add(shortcut);
            }
        }
        public void Shortcut_Click(object sender, EventArgs e)
        {
            Button sndr = (Button)sender;
            System.Diagnostics.Process.Start(sndr.Tag.ToString());
        }
        public void LoadIcon()
        {
            System.IO.StreamReader txt = new System.IO.StreamReader(System.IO.Directory.GetCurrentDirectory()+(char)0x5C+"bar.xml");
            string text = txt.ReadToEnd();
            text = text.Substring(38,text.Length-38);
            txt.Close();
            System.Xml.XmlDocument xml = new System.Xml.XmlDocument();
            xml.LoadXml(text);
            System.Xml.XmlNode list = xml.FirstChild;
            string icon = list["StartMenuIcon"].InnerXml;
            if(System.IO.File.Exists(icon))
            {
                
                System.Drawing.Image img = System.Drawing.Image.FromFile(icon);
                listb.BackgroundImage = img;
                listb.Text = "";
                listb.FlatStyle = FlatStyle.Flat;
            }
        }
        private void Listb_Click(object sender, EventArgs e)
        {
            Menu m = new Menu();
            m.ShowDialog();
        }
        private void Form1_Close(object sender, FormClosedEventArgs e)
        {
            battery.Dispose();
            wb.Dispose();
            l.Dispose();
            this.Dispose();
        }
        [System.STAThread]
        static void Main(string[] args)
        {
            Application.Run(new Program());
        }
    }
}