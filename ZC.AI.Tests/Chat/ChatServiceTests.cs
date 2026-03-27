using Microsoft.Extensions.Options;
using NSubstitute;
using ExtOptions = Microsoft.Extensions.Options.Options;
using ZC.AI.Abstractions;
using ZC.AI.Chat;
using ZC.AI.Chat.Models;
using ZC.AI.Options;
using ZC.AI.Tests.Fakes;

namespace ZC.AI.Tests.Chat;

public class ChatServiceTests
{
    private static ChatService CreateSut(
        ILlmClient? llm = null,
        IFootballContextService? footballContext = null,
        IChatHistoryRepository? history = null,
        IIntentClassifier? intentClassifier = null)
    {
        llm ??= new FakeLlmClient("Mbappé leads the tournament with 6 goals.");
        footballContext ??= new FakeFootballContextService();

        if (history == null)
        {
            history = Substitute.For<IChatHistoryRepository>();
            history.GetHistoryAsync(Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
                .Returns(new List<ChatMessage>());
        }

        if (intentClassifier == null)
        {
            intentClassifier = Substitute.For<IIntentClassifier>();
            intentClassifier.ClassifyAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns([ChatIntent.TopScorers]);
        }

        return new ChatService(
            intentClassifier,
            footballContext,
            history,
            llm,
            new PromptBuilder(),
            ExtOptions.Create(new AiOptions()));
    }

    [Fact]
    public async Task HandleAsync_StreamsReply()
    {
        var sut = CreateSut(llm: new FakeLlmClient("Mbappé leads the tournament."));

        var chunks = new List<string>();
        await foreach (var chunk in sut.HandleAsync(Guid.NewGuid(), "who is top scorer?"))
            chunks.Add(chunk);

        Assert.NotEmpty(chunks);
        Assert.Contains("Mbappé", string.Concat(chunks));
    }

    [Fact]
    public async Task HandleAsync_SavesUserAndAssistantMessages()
    {
        var history = Substitute.For<IChatHistoryRepository>();
        history.GetHistoryAsync(Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new List<ChatMessage>());

        var sut = CreateSut(history: history);

        await foreach (var _ in sut.HandleAsync(Guid.NewGuid(), "who is top scorer?")) { }

        await history.Received(2).SaveAsync(
            Arg.Any<Guid>(),
            Arg.Any<ChatMessage>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_FirstSavedMessageHasUserRole()
    {
        var history = Substitute.For<IChatHistoryRepository>();
        history.GetHistoryAsync(Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new List<ChatMessage>());

        var sut = CreateSut(history: history);

        await foreach (var _ in sut.HandleAsync(Guid.NewGuid(), "test question")) { }

        await history.Received(1).SaveAsync(
            Arg.Any<Guid>(),
            Arg.Is<ChatMessage>(m => m.Role == MessageRole.User && m.Content == "test question"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_AssistantMessageIncludesIntentsUsed()
    {
        var history = Substitute.For<IChatHistoryRepository>();
        history.GetHistoryAsync(Arg.Any<Guid>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new List<ChatMessage>());

        var sut = CreateSut(history: history);

        await foreach (var _ in sut.HandleAsync(Guid.NewGuid(), "top scorer?")) { }

        await history.Received(1).SaveAsync(
            Arg.Any<Guid>(),
            Arg.Is<ChatMessage>(m => m.Role == MessageRole.Assistant && m.IntentsUsed != null),
            Arg.Any<CancellationToken>());
    }
}
