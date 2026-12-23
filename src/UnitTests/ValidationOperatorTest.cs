using NUnit.Framework;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.UnitTests;

/// <summary>
/// Pins down the direction of ErrorIf and ErrorUnless.
/// Getting these the wrong way round silently inverts a validation rule, which is how several
/// request types ended up rejecting valid input, so the semantics are asserted explicitly here.
/// </summary>
[TestFixture]
public class ValidationOperatorTest
{
    private class Sample : BaseValidation
    {
        public string Name { get; set; }

        protected override IValidationResult Validate() => new ValidationResult<Sample>(this);
    }

    private static ValidationResult<Sample> ResultFor(string name) =>
        new ValidationResult<Sample>(new Sample { Name = name });

    [Test]
    public void ErrorIfAddsAnErrorWhenTheConditionIsTrue()
    {
        var result = ResultFor("too long").ErrorIf(x => x.Name.Length > 3, ValidationErrors.TextTooLong);

        Assert.That(result.ValidationErrors, Has.Count.EqualTo(1));
    }

    [Test]
    public void ErrorIfStaysSilentWhenTheConditionIsFalse()
    {
        var result = ResultFor("ok").ErrorIf(x => x.Name.Length > 3, ValidationErrors.TextTooLong);

        Assert.That(result.ValidationErrors, Is.Empty);
    }

    [Test]
    public void ErrorUnlessAddsAnErrorWhenTheConditionIsFalse()
    {
        var result = ResultFor("too long").ErrorUnless(x => x.Name.Length <= 3, ValidationErrors.TextTooLong);

        Assert.That(result.ValidationErrors, Has.Count.EqualTo(1));
    }

    [Test]
    public void ErrorUnlessStaysSilentWhenTheConditionIsTrue()
    {
        var result = ResultFor("ok").ErrorUnless(x => x.Name.Length <= 3, ValidationErrors.TextTooLong);

        Assert.That(result.ValidationErrors, Is.Empty);
    }

    /// <summary>
    /// The renamed methods must behave exactly like the obsolete ones they replace,
    /// so existing call sites keep working while they migrate.
    /// </summary>
    [Test]
    public void ObsoleteAliasesKeepTheirOriginalBehaviour()
    {
#pragma warning disable CS0618
        var isTrue = ResultFor("too long").IsTrue(x => x.Name.Length > 3, ValidationErrors.TextTooLong);
        var isFalse = ResultFor("too long").IsFalse(x => x.Name.Length <= 3, ValidationErrors.TextTooLong);
#pragma warning restore CS0618

        Assert.Multiple(() =>
        {
            Assert.That(isTrue.ValidationErrors, Has.Count.EqualTo(1), "IsTrue must stay equivalent to ErrorIf.");
            Assert.That(isFalse.ValidationErrors, Has.Count.EqualTo(1), "IsFalse must stay equivalent to ErrorUnless.");
        });
    }

    /// <summary>
    /// A rule without an error code throws instead of recording a validation error.
    /// This is what turned five inverted rules into NotImplementedException at runtime.
    /// </summary>
    [Test]
    public void RuleWithoutErrorCodeThrowsWhenItTriggers() =>
        Assert.Throws<System.NotImplementedException>(() => ResultFor("too long").ErrorIf(x => x.Name.Length > 3));
}
