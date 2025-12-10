using BlazorServerMessageWall.Model;

namespace BlazorServerMessageWall.Pages;

public partial class MessageWall
{
    private MessageModel model = new();
    private List<MessageModel> messages = new();

    private void ValidSubmission()
    {
        messages.Add(model);
        model = new();
    }
}