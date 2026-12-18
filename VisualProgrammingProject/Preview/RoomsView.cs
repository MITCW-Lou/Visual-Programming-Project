using FontAwesome.Sharp;
using VisualProgrammingProject.Presentation;
using VisualProgrammingProject.Modules.Module4.Forms;
namespace VisualProgrammingProject.Preview;
public sealed class RoomsView : UserControl
{
    private PreviewStore? store;
    private readonly AppTextBox search = new() { Width=240, PlaceholderText="Tìm tên phòng…", AccessibleName="Tìm phòng" };
    private readonly AppComboBox floor = new() { Width=150, AccessibleName="Lọc tầng" };
    private readonly AppComboBox state = new() { Width=175, AccessibleName="Lọc trạng thái phòng" };
    private readonly FlowLayoutPanel cards = new() { Dock=DockStyle.Fill, AutoScroll=true, Padding=new Padding(8) };
    private readonly Panel body = new() { Dock=DockStyle.Fill };
    private readonly Label summary = AppTheme.Label("",10,AppTheme.Muted);
    private readonly AppButton view = new() { Text="Dạng bảng", Width=120 };
    private bool table;
    public RoomsView()
    {
        AutoScaleMode=AutoScaleMode.None; Font=AppTheme.Body; BackColor=AppTheme.Background;
        var bar=new FlowLayoutPanel { Dock=DockStyle.Top,Height=62,Padding=new Padding(12,10,12,8),WrapContents=false,AutoScroll=true };
        bar.Controls.AddRange([search,floor,state,view]);
        summary.Dock=DockStyle.Top; summary.Height=40; summary.Padding=new Padding(16,0,0,0);
        body.Controls.Add(cards); Controls.Add(body); Controls.Add(summary); Controls.Add(bar);
        Resize+=(_,_)=>SizeCards();
    }
    public RoomsView(PreviewStore store) : this()
    {
        this.store=store; store.RequireUser(); floor.Items.Add("Tất cả tầng"); foreach(var f in store.Rooms.Select(r=>r.Floor).Distinct().Order()) floor.Items.Add(f);
        floor.SelectedIndex=0; state.Items.AddRange(["Tất cả trạng thái","Đang thuê","Còn trống","Bảo trì"]); state.SelectedIndex=0;
        search.TextChanged+=(_,_)=>Render(); floor.SelectedIndexChanged+=(_,_)=>Render(); state.SelectedIndexChanged+=(_,_)=>Render();
        view.Click+=(_,_)=> { table=!table; view.Text=table?"Dạng thẻ":"Dạng bảng"; Render(); };
        if(store.IsAdmin)
        {
            var add=new AppButton { Text="Thêm phòng" }; add.ApplyIntent(); add.Click+=async(_,_)=>await Ui.Run(this,()=>Edit(null));
            ((FlowLayoutPanel)search.Parent!).Controls.Add(add);
        }
        Render();
    }
    private bool Occupied(PreviewRoom r) => store!.Contracts.Any(c=>c.RoomId==r.Id && c.Active && c.Start<=DateTime.Today && c.End>=DateTime.Today);
    private void Render()
    {
        if(store==null) return;
        foreach(var f in store.Rooms.Select(r=>r.Floor).Distinct().Order()) if(!floor.Items.Contains(f)) floor.Items.Add(f);
        foreach(Control c in body.Controls.Cast<Control>().Where(c=>c!=cards).ToArray()) c.Dispose();
        cards.Visible=!table;
        if(table)
        {
            body.Controls.Add(new ModuleHostView(new PreviewRoomsForm(store)) { Dock=DockStyle.Fill });
            search.Enabled=floor.Enabled=state.Enabled=false; summary.Text="Dạng bảng • Sử dụng thanh tìm kiếm và thao tác trong bảng"; return;
        }
        search.Enabled=floor.Enabled=state.Enabled=true;
        foreach(Control c in cards.Controls.Cast<Control>().ToArray()) c.Dispose();
        var rooms=store.Rooms.Where(r=>r.Name.Contains(search.Text.Trim(),StringComparison.OrdinalIgnoreCase))
            .Where(r=>floor.SelectedItem is not int f || r.Floor==f)
            .Where(r=>state.SelectedIndex switch {1=>!r.Maintenance && Occupied(r),2=>!r.Maintenance&&!Occupied(r),3=>r.Maintenance,_=>true}).ToArray();
        summary.Text=$"{rooms.Length} phòng   •   Chọn phòng để xem chi tiết hoặc cập nhật";
        foreach(var r in rooms) cards.Controls.Add(RoomCard(r));
        if(rooms.Length==0) cards.Controls.Add(new Label { Text="Không tìm thấy phòng phù hợp.\r\nThử đổi từ khóa hoặc bộ lọc.",Size=new Size(600,100),Font=AppTheme.Body,ForeColor=AppTheme.Muted,Padding=new Padding(20) });
        SizeCards();
    }
    private void SizeCards()
    {
        int available=cards.ClientSize.Width-38; int columns=Math.Max(1,available/300); int width=Math.Max(260,available/columns-16);
        foreach(Control card in cards.Controls) card.Width=width;
    }
    private Control RoomCard(PreviewRoom room)
    {
        var card=AppTheme.Card(); card.Height=276; card.Width=310; card.Padding=new Padding(20);
        bool occupied=Occupied(room); string status=room.Maintenance?"Bảo trì":occupied?"Đang thuê":"Còn trống";
        Color color=room.Maintenance?AppTheme.Warning:occupied?AppTheme.Primary:AppTheme.Success;
        var stack=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=1,RowCount=6 };
        foreach(int h in new[]{40,28,44,32,42,40}) stack.RowStyles.Add(new RowStyle(SizeType.Absolute,h));
        var title=AppTheme.Label(room.Name,21,null,true); title.Dock=DockStyle.Fill; title.Image=AppTheme.Icon(IconChar.DoorOpen); title.ImageAlign=ContentAlignment.MiddleRight; stack.Controls.Add(title);
        var badge=AppTheme.Label("●  "+status,10,color,true); badge.Dock=DockStyle.Fill; stack.Controls.Add(badge);
        var price=AppTheme.Label(AppTheme.Money(room.Price)+" / tháng",16,null,true); price.Dock=DockStyle.Fill; stack.Controls.Add(price);
        var detail=AppTheme.Label($"Tầng {room.Floor}   ·   {room.Area:N0} m²   ·   {room.Capacity} người",10,AppTheme.Muted); detail.Dock=DockStyle.Fill; stack.Controls.Add(detail);
        var tenants=store!.Contracts.Where(c=>c.RoomId==room.Id && c.Active && c.Start<=DateTime.Today && c.End>=DateTime.Today).ToArray();
        // Tenant identity is only shown to administrators or to that tenant themselves.
        var names=store.IsAdmin ? string.Join(", ",tenants.Select(c=>store.TenantName(c.TenantId))) : $"{tenants.Length}/{room.Capacity} chỗ đang sử dụng";
        var people=AppTheme.Label(tenants.Length==0?"Chưa có người thuê":names,10,AppTheme.Muted); people.Dock=DockStyle.Fill; stack.Controls.Add(people);
        var actions=new FlowLayoutPanel { Dock=DockStyle.Fill,WrapContents=false,Margin=Padding.Empty };
        var info=new AppButton { Text="Chi tiết",Width=100 }; info.Click+=(_,_)=>Ui.Detail(this,"Phòng "+room.Name,$"Phòng: {room.Name}\r\nTrạng thái: {status}\r\nGiá: {AppTheme.Money(room.Price)} / tháng\r\nTầng: {room.Floor}\r\nDiện tích: {room.Area} m²\r\nSức chứa: {room.Capacity}\r\nĐang sử dụng: {tenants.Length}\r\n{names}"); actions.Controls.Add(info);
        if(store.IsAdmin) { var edit=new AppButton { Text="Sửa phòng",Width=110 }; edit.Click+=async(_,_)=>await Ui.Run(this,()=>Edit(room.Id)); actions.Controls.Add(edit); }
        stack.Controls.Add(actions); card.Controls.Add(stack);
        card.MouseEnter+=(_,_)=>card.BorderColor=AppTheme.Primary; card.MouseLeave+=(_,_)=>card.BorderColor=AppTheme.Border;
        return card;
    }
    private async Task Edit(int? id)
    {
        if(store==null) return;
        // Reuse the existing room editor and its validation/service calls.
        using var form=new PreviewRoomsForm(store);
        await form.EditRoomAsync(id,this); Render();
    }
}
