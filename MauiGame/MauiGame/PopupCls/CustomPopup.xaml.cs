using CommunityToolkit.Maui.Views;

namespace MauiGame.PopupCls;

public partial class CustomPopup : Popup
{
	public CustomPopup()
	{
		InitializeComponent();
	}

    private void CloseButton_Clicked(object sender, EventArgs e)
    {
        Close();
    }
}