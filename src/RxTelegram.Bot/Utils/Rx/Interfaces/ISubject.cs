using System;

namespace RxTelegram.Bot.Utils.Rx.Interfaces;

internal interface ISubject<in Tin, out Tout> : IObserver<Tin>, IObservable<Tout> { }
internal interface ISubject<T> : ISubject<T, T> { }