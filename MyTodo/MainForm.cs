namespace MyTodo;

public partial class MainForm : Form
{
    private readonly List<TodoItem> _items;
    private TodoItem? _selected;

    public MainForm()
    {
        InitializeComponent();
        _items = TodoStore.Load();
        RefreshAll();
    }

    // 绑定数据源
    private void RefreshAll()
    {
        lbPending.DataSource = _items.Where(x => !x.IsCompleted).ToList();
        lbDone.DataSource = _items.Where(x => x.IsCompleted).ToList();
        lbPending.DisplayMember = lbDone.DisplayMember = nameof(TodoItem.Title);
    }

    // 添加
    private void btnAdd_Click(object sender, EventArgs e)
    {
        var title = tbTitle.Text.Trim();
        if (title == "") { MessageBox.Show("标题不能为空"); return; }

        _items.Add(new TodoItem { Title = title, Description = tbDesc.Text.Trim() });
        TodoStore.Save(_items);
        tbTitle.Clear(); tbDesc.Clear();
        RefreshAll();
    }

    // 选中项变化
    private void lbPending_SelectedIndexChanged(object sender, EventArgs e) => _selected = lbPending.SelectedItem as TodoItem;
    private void lbDone_SelectedIndexChanged(object sender, EventArgs e) => _selected = lbDone.SelectedItem as TodoItem;

    // 标记完成/未完成
    private void btnToggle_Click(object sender, EventArgs e)
    {
        if (_selected == null) return;
        _selected.IsCompleted = !_selected.IsCompleted;
        TodoStore.Save(_items);
        RefreshAll();
    }

    // 删除
    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_selected == null) return;
        if (MessageBox.Show($"删除 \"{_selected.Title}\"？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _items.Remove(_selected);
            TodoStore.Save(_items);
            RefreshAll();
        }
    }
}