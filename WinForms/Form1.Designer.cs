namespace TextEditor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip;
        private ToolStripMenuItem fileMenu;
        private ToolStripMenuItem newMenuItem;
        private ToolStripMenuItem openMenuItem;
        private ToolStripMenuItem saveMenuItem;
        private ToolStripMenuItem saveAsMenuItem;
        private ToolStripSeparator toolStripSeparator;
        private ToolStripMenuItem exitMenuItem;
        private TextBox txtEditor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // MenuStrip
            this.menuStrip = new MenuStrip();
            this.fileMenu = new ToolStripMenuItem();
            this.newMenuItem = new ToolStripMenuItem();
            this.openMenuItem = new ToolStripMenuItem();
            this.saveMenuItem = new ToolStripMenuItem();
            this.saveAsMenuItem = new ToolStripMenuItem();
            this.toolStripSeparator = new ToolStripSeparator();
            this.exitMenuItem = new ToolStripMenuItem();

            // File menu
            this.fileMenu.Text = "&File";
            this.fileMenu.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.newMenuItem,
                this.openMenuItem,
                this.toolStripSeparator,
                this.saveMenuItem,
                this.saveAsMenuItem,
                new ToolStripSeparator(),
                this.exitMenuItem
            });

            // New
            this.newMenuItem.Text = "&New";
            this.newMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            this.newMenuItem.Click += new EventHandler(this.NewFile_Click);

            // Open
            this.openMenuItem.Text = "&Open...";
            this.openMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            this.openMenuItem.Click += new EventHandler(this.OpenFile_Click);

            // Save
            this.saveMenuItem.Text = "&Save";
            this.saveMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            this.saveMenuItem.Click += new EventHandler(this.SaveFile_Click);

            // Save As
            this.saveAsMenuItem.Text = "Save &As...";
            this.saveAsMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            this.saveAsMenuItem.Click += new EventHandler(this.SaveFileAs_Click);

            // Exit
            this.exitMenuItem.Text = "E&xit";
            this.exitMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            this.exitMenuItem.Click += new EventHandler(this.Exit_Click);

            // MenuStrip
            this.menuStrip.Items.Add(this.fileMenu);
            this.menuStrip.Location = new System.Drawing.Point(0, 0);

            // TextBox
            this.txtEditor = new TextBox();
            this.txtEditor.Multiline = true;
            this.txtEditor.Dock = DockStyle.Fill;
            this.txtEditor.ScrollBars = ScrollBars.Both;
            this.txtEditor.AcceptsTab = true;
            this.txtEditor.AcceptsReturn = true;
            this.txtEditor.WordWrap = false;
            this.txtEditor.Font = new System.Drawing.Font("Consolas", 11F);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.MainMenuStrip = this.menuStrip;
            this.Controls.Add(this.txtEditor);
            this.Controls.Add(this.menuStrip);
            this.Text = "Text Editor";
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
