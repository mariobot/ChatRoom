public interface IChatClient
{
    Task<ClientContext> JoinChannel(ClientContext context, string channelName);
    Task<ClientContext> LeaveChannel(ClientContext context);
    Task ShowChannelMembers(ClientContext context);
    Task ShowCurrentChannelHistory(ClientContext context);
    Task SendMessage(ClientContext context, string messageText);
}
