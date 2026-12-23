using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NSubstitute;
using NUnit.Framework;
using RxTelegram.Bot.Api;
using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.Setup;
using RxTelegram.Bot.Utils.Rx;

namespace RxTelegram.Bot.UnitTests;

[TestFixture]
public class UpdateDistributorTest
{
    private static Update MessageUpdate(int id) => new Update { UpdateId = id, Message = new Message { MessageId = id } };

    private sealed class Observer<T>(Action<T> onNext, Action<Exception> onError = null) : IObserver<T>
    {
        public void OnCompleted()
        {
        }

        public void OnError(Exception error) => onError?.Invoke(error);

        public void OnNext(T value) => onNext(value);
    }

    private static UpdateDistributor Distributor(out ReactiveProperty<Update> source)
    {
        source = new ReactiveProperty<Update>();
        return new UpdateDistributor(source);
    }

    [Test]
    public void UpdatesAreDistributedByType()
    {
        var distributor = Distributor(out var source);
        var messages = new List<int>();
        var polls = 0;
        distributor.Message.Subscribe(new Observer<Message>(x => messages.Add(x.MessageId)));
        distributor.Poll.Subscribe(new Observer<Poll>(_ => polls++));

        source.OnNext(MessageUpdate(1));

        Assert.That(messages, Is.EqualTo(new[] { 1 }));
        Assert.That(polls, Is.Zero);
    }

    [Test]
    public void FailingSubscriberDoesNotAffectOthers()
    {
        var distributor = Distributor(out var source);
        var received = 0;
        distributor.Message.Subscribe(new Observer<Message>(_ => throw new InvalidOperationException()));
        distributor.Message.Subscribe(new Observer<Message>(_ => received++));

        source.OnNext(MessageUpdate(1));
        source.OnNext(MessageUpdate(2));

        Assert.That(received, Is.EqualTo(2));
    }

    [Test]
    public void SwitchingTheTrackerKeepsSubscriptions()
    {
        var distributor = Distributor(out var first);
        var messages = new List<int>();
        distributor.Message.Subscribe(new Observer<Message>(x => messages.Add(x.MessageId)));
        var second = new ReactiveProperty<Update>();

        distributor.Set(second);
        first.OnNext(MessageUpdate(1));
        second.OnNext(MessageUpdate(2));

        Assert.That(messages, Is.EqualTo(new[] { 2 }));
    }

    [Test]
    public async Task SubscribingAnotherTypeKeepsTheOffset()
    {
        var requests = new List<(int? Offset, UpdateType[] Types)>();
        var secondRequest = new TaskCompletionSource<bool>();
        var thirdRequest = new TaskCompletionSource<bool>();
        var bot = Substitute.For<ITelegramBot>();
        bot.GetUpdate(Arg.Any<GetUpdate>(), Arg.Any<CancellationToken>())
           .Returns(async call =>
                    {
                        var request = call.Arg<GetUpdate>();
                        lock (requests)
                        {
                            requests.Add((request.Offset, request.AllowedUpdates?.ToArray()));
                        }

                        if (request.Offset == null)
                        {
                            return new[] { MessageUpdate(5) };
                        }

                        (secondRequest.Task.IsCompleted ? thirdRequest : secondRequest).TrySetResult(true);
                        await Task.Delay(Timeout.Infinite, call.Arg<CancellationToken>());
                        return Array.Empty<Update>();
                    });
        var distributor = new UpdateDistributor(new LongPollingUpdateTracker(bot));

        using var messages = distributor.Message.Subscribe(new Observer<Message>(_ => { }));
        await secondRequest.Task.WaitAsync(TimeSpan.FromSeconds(5));
        using var polls = distributor.Poll.Subscribe(new Observer<Poll>(_ => { }));
        await thirdRequest.Task.WaitAsync(TimeSpan.FromSeconds(5));

        lock (requests)
        {
            Assert.That(requests.Last().Offset, Is.EqualTo(6));
            Assert.That(requests.Last().Types, Is.EquivalentTo(new[] { UpdateType.Message, UpdateType.Poll }));
        }
    }

    [Test]
    public void UnsubscribingWhileBeingNotifiedSkipsNobody()
    {
        var bot = Substitute.For<ITelegramBot>();
        var tracker = new LongPollingUpdateTracker(bot);
        bot.GetUpdate(Arg.Any<GetUpdate>(), Arg.Any<CancellationToken>())
           .Returns(async call =>
                    {
                        await Task.Delay(Timeout.Infinite, call.Arg<CancellationToken>());
                        return Array.Empty<Update>();
                    });
        var received = 0;
        IDisposable first = null;
        first = tracker.Subscribe(new Observer<Update>(_ => first.Dispose()));
        using var second = tracker.Subscribe(new Observer<Update>(_ => received++));

        tracker.NotifyObservers([MessageUpdate(1)]);

        Assert.That(received, Is.EqualTo(1));
    }

    [Test]
    public void BuilderUsesTheCustomTracker()
    {
        var source = new ReactiveProperty<Update>();
        var builder = new TelegramBot.Builder("123456:ABC-DEFG1234ghIkl-zyx57W2v1u123ew11").SetTracker(source);
        var received = 0;
        using var subscription = builder.Build().Updates.Message.Subscribe(new Observer<Message>(_ => received++));

        source.OnNext(MessageUpdate(1));

        Assert.That(received, Is.EqualTo(1));
    }
}
