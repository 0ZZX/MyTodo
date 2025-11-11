namespace MyTodo;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private TextBox tbTitle;
    private TextBox tbDesc;
    private Button btnAdd;
    private ListBox lbPending;
    private ListBox lbDone;
    private Button btnToggle;
    private Button btnDelete;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.tbTitle = new TextBox();
        this.tbDesc = new TextBox();
        this.btnAdd = new Button();
        this.lbPending = new ListBox();
        this.lbDone = new ListBox();
        this.btnToggle = new Button();
        this.btnDelete = new Button();

        // 
        // tbTitle
        // 
        this.tbTitle.PlaceholderText = "标题（必填）";
        this.tbTitle.Location = new Point(12, 12);
        this.tbTitle.Width = 260;
        // 
        // tbDesc
        // 
        this.tbDesc.PlaceholderText = "描述（可选）";
        this.tbDesc.Location = new Point(12, 40);
        this.tbDesc.Width = 260;
        // 
        // btnAdd
        // 
        this.btnAdd.Text = "添加";
        this.btnAdd.Location = new Point(280, 12);
        this.btnAdd.Height = 23;
        this.btnAdd.Width = 60;
        this.btnAdd.Click += btnAdd_Click;
        // 
        // lbPending
        // 
        this.lbPending.ItemHeight = 16;
        this.lbPending.Location = new Point(12, 80);
        this.lbPending.Size = new Size(160, 180);
        this.lbPending.SelectedIndexChanged += lbPending_SelectedIndexChanged;
        // 
        // lbDone
        // 
        this.lbDone.ItemHeight = 16;
        this.lbDone.Location = new Point(180, 80);
        this.lbDone.Size = new Size(160, 180);
        this.lbDone.SelectedIndexChanged += lbDone_SelectedIndexChanged;
        // 
        // btnToggle
        // 
        this.btnToggle.Text = "完成/撤销";
        this.btnToggle.Location = new Point(12, 270);
        this.btnToggle.Click += btnToggle_Click;
        // 
        // btnDelete
        // 
        this.btnDelete.Text = "删除";
        this.btnDelete.Location = new Point(120, 270);
        this.btnDelete.Click += btnDelete_Click;
        // 
        // MainForm
        // 
        this.ClientSize = new Size(352, 307);
        this.Controls.Add(this.tbTitle);
        this.Controls.Add(this.tbDesc);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.lbPending);
        this.Controls.Add(this.lbDone);
        this.Controls.Add(this.btnToggle);
        this.Controls.Add(this.btnDelete);
        this.Text = "我的待办";
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
    }
}