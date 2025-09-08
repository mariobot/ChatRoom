using Spectre.Console;
using ChatRoom;
using Orleans.Runtime;

public class ChatClient : IChatClient
{
    public async Task<ClientContext> JoinChannel(ClientContext context, string channelName)
    {
        if (context.CurrentChannel is not null &&
            !string.Equals(context.CurrentChannel, channelName, StringComparison.OrdinalIgnoreCase))
        {
            AnsiConsole.MarkupLine(
                "[bold olive]Saliendo del canal [/]{0}[bold olive] antes de unirse a [/]{1}",
                context.CurrentChannel, channelName);

            await LeaveChannel(context);
        }

        AnsiConsole.MarkupLine("[bold aqua]Uniéndose al canal [/]{0}", channelName);
        context = context with { CurrentChannel = channelName };
        await AnsiConsole.Status().StartAsync("Uniéndose al canal...", async ctx =>
        {
            var room = context.Client.GetGrain<IChannelGrain>(context.CurrentChannel);
            var streamId = await room.Join(context.UserName!);
            var stream =
                context.Client
                    .GetStreamProvider("chat")
                    .GetStream<ChatMsg>(streamId);

            await stream.SubscribeAsync(new StreamObserver(channelName));
        });
        AnsiConsole.MarkupLine("[bold aqua]Unido al canal [/]{0}", context.CurrentChannel!);
        return context;
    }

    public async Task<ClientContext> LeaveChannel(ClientContext context)
    {
        if (!context.IsConnectedToChannel)
        {
            AnsiConsole.MarkupLine("[bold red]No está conectado a ningún canal[/]");
            return context;
        }

        AnsiConsole.MarkupLine(
            "[bold olive]Saliendo del canal [/]{0}",
            context.CurrentChannel!);

        await AnsiConsole.Status().StartAsync("Saliendo del canal...", async ctx =>
        {
            var room = context.Client.GetGrain<IChannelGrain>(context.CurrentChannel);
            var streamId = await room.Leave(context.UserName!);
            var stream =
                context.Client
                    .GetStreamProvider("chat")
                    .GetStream<ChatMsg>(streamId);

            var subscriptionHandles = await stream.GetAllSubscriptionHandles();
            foreach (var handle in subscriptionHandles)
            {
                await handle.UnsubscribeAsync();
            }
        });

        AnsiConsole.MarkupLine("[bold olive]Salió del canal [/]{0}", context.CurrentChannel!);

        return context with { CurrentChannel = null };
    }

    public async Task ShowChannelMembers(ClientContext context)
    {
        var room = context.Client.GetGrain<IChannelGrain>(context.CurrentChannel);

        if (!context.IsConnectedToChannel)
        {
            AnsiConsole.MarkupLine("[bold red]No está conectado a ningún canal[/]");
            return;
        }

        var members = await room.GetMembers();

        AnsiConsole.Write(new Rule($"Miembros del canal '{context.CurrentChannel}'")
        {
            Justification = Justify.Center,
            Style = Style.Parse("darkgreen")
        });

        foreach (var member in members)
        {
            AnsiConsole.MarkupLine("[bold yellow]{0}[/]", member);
        }

        AnsiConsole.Write(new Rule()
        {
            Justification = Justify.Center,
            Style = Style.Parse("darkgreen")
        });
    }

    public async Task ShowCurrentChannelHistory(ClientContext context)
    {
        var room = context.Client.GetGrain<IChannelGrain>(context.CurrentChannel);

        if (!context.IsConnectedToChannel)
        {
            AnsiConsole.MarkupLine("[bold red]No está conectado a ningún canal[/]");
            return;
        }

        var history = await room.ReadHistory(1_000);

        AnsiConsole.Write(new Rule($"Historial del canal '{context.CurrentChannel}'")
        {
            Justification = Justify.Center,
            Style = Style.Parse("darkgreen")
        });

        foreach (var chatMsg in history)
        {
            AnsiConsole.MarkupLine("[[[dim]{0}[/]]] [bold yellow]{1}:[/] {2}",
                chatMsg.Created.LocalDateTime, chatMsg.Author, chatMsg.Text);
        }

        AnsiConsole.Write(new Rule()
        {
            Justification = Justify.Center,
            Style = Style.Parse("darkgreen")
        });
    }

    public async Task SendMessage(ClientContext context, string messageText)
    {
        var room = context.Client.GetGrain<IChannelGrain>(context.CurrentChannel);
        await room.Message(new ChatMsg(context.UserName, messageText));
    }
}
