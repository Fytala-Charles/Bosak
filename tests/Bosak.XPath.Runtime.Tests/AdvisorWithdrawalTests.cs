// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 17 December 2026
// PURPOSE              : Tests original-node delivery and retries under advisor withdrawal.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 17-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using Bosak.XPath.Core.Schema;
using Bosak.XPath.Core.Xdm;
using Bosak.XPath.Runtime.Vm;
using Xunit;
using Fixture = Bosak.XPath.Runtime.Tests.PublicOriginalNilledTests.Fixture;
using Container = Bosak.XPath.Runtime.Tests.QueryTypedContainerTests.Container;
using Handle = Bosak.XPath.Runtime.Tests.QueryTypedContainerTests.Handle;
using Provenance = Bosak.XPath.Runtime.Tests.QueryTypedContainerTests.Provenance;

namespace Bosak.XPath.Runtime.Tests;

/// <summary>Checks complete delivery and fresh authorization when a public advisor withdraws membership.</summary>
public sealed class AdvisorWithdrawalTests
{
    /// <summary>Enumerates scalar, list, cold, warm and callback interruption schedules.</summary>
    /// <returns>One independently runnable case per schedule and input shape.</returns>
    public static IEnumerable<object[]> Cases()
    {
        foreach (string expression in new[] { "data($node)", "fn:data($node)" })
        foreach (var kind in new[] { XdmNodeKind.Element, XdmNodeKind.Attribute })
        foreach (bool list in new[] { false, true })
        foreach (bool warm in new[] { false, true })
        {
            foreach (string stage in new[] { "control", "before", "atLast", "afterPenultimate",
                "afterLast", "between", "cancel", "origin" })
                yield return [expression, kind, list, warm, stage];
            if (!list) continue;
            foreach (string stage in new[] { "fill1", "fill2", "fill3" })
                yield return [expression, kind, list, warm, stage];
            if (!warm) yield return [expression, kind, list, warm, "current2"];
        }
    }

    /// <summary>Verifies the public result, retry boundaries, traversal and host resource release.</summary>
    /// <param name="expression">Supported spelling of the data function.</param>
    /// <param name="kind">Original node kind.</param>
    /// <param name="list">Whether the provider returns three ordered members.</param>
    /// <param name="warm">Whether to populate the scalar cache before observing the call.</param>
    /// <param name="stage">Point where the provider changes its answer or interrupts evaluation.</param>
    /// <returns>A task that completes after the session drains.</returns>
    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Evaluation(string expression, XdmNodeKind kind, bool list, bool warm, string stage)
    {
        using var f = new Fixture(expression);
        using var stop = new CancellationTokenSource();
        var provider = f.Provider;
        var value = Bind(f, kind, list);
        if (warm) Verify(f.Evaluate(), list);

        // Calibrate on a different snapshot so observation cannot warm the case under test.
        int last = 0;
        if (stage is not ("control" or "before" or "between" or "current2"))
        {
            using var baseline = new Fixture(expression);
            Bind(baseline, kind, list);
            if (warm) Verify(baseline.Evaluate(), list);
            baseline.Provider.Hook = name => { if (name == "owns-value") last++; };
            Verify(baseline.Evaluate(), list);
            Assert.True(last > 1);
            // Count, commit and delivery schedule is implementation-specific. Fail on drift.
            if (list && warm) Assert.Equal(8 * ChecksPerListValidation, last);
        }

        int checks = 0;
        bool interrupted = false;
        void Withdraw()
        {
            Assert.True(provider.Values.Remove(value));
            interrupted = true;
        }

        if (stage == "before") Withdraw();
        if (stage == "current2")
            value.OnRead = name => { if (name == "current" && value.Currents == 2) Withdraw(); };

        provider.Hook = name =>
        {
            if (name == "owns-value") checks++;
            if (interrupted) return;
            if (name == "owns-value")
            {
                if (stage == "atLast" && checks == last) Withdraw();
                // After slot k, the remaining getters and final check each validate all cells.
                if (stage.StartsWith("fill", StringComparison.Ordinal))
                {
                    int slot = stage[^1] - '0';
                    if (checks == last - (4 - slot) * ChecksPerListValidation + 1) Withdraw();
                }
            }
            if (name != "owns-origin") return;
            if (stage == "afterPenultimate" && checks == last - 1) Withdraw();
            if (checks != last) return;
            switch (stage)
            {
                case "afterLast": Withdraw(); break;
                case "origin": interrupted = true; provider.OriginOwned = false; break;
                case "cancel": interrupted = true; stop.Cancel(); break;
            }
        };

        XdmValue? saved = null;
        void Attempt(Func<XdmValue> evaluate, bool first)
        {
            XdmValue result;
            try { result = evaluate(); }
            catch (ArgumentException error) when (interrupted && stage != "cancel")
            {
                Assert.Equal(stage == "origin" ? "Foreign original assessment." : "Unissued typed container.", error.Message);
                return;
            }
            // Never catch traversal failures as an acceptable refusal.
            Assert.True(stage == "control" || (first && stage is "between" or "afterLast"));
            Verify(result, list);
            saved ??= result;
        }

        var context = new EvaluationContext().WithVariable("node", XdmValue.FromNode(f.Node));
        void Run() => f.Session.Run([f.Snapshot!], op =>
        {
            Attempt(() => op.Evaluate(context), true);
            provider.Hook = null;
            if (stage == "between") Withdraw();
            if (stage is not ("cancel" or "origin")) Attempt(() => op.Evaluate(context), false);
            Assert.Equal(0, f.Input.Releases);
            return 0;
        }, stop.Token);

        if (stage == "cancel")
        {
            Assert.ThrowsAny<OperationCanceledException>(Run);
            Assert.True(stop.IsCancellationRequested);
        }
        else Run();
        Assert.Equal(stage != "control", interrupted);
        if (stage is not ("cancel" or "origin")) Attempt(() => f.Evaluate(), false);
        Assert.Equal(0, f.Input.Releases);
        f.Session.Dispose();
        await f.Session.DrainAsync().WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(1, f.Input.Releases);
        bool enumerated = list && (warm || stage != "before");
        Assert.Equal(enumerated ? 1 : 0, value.Disposals);
        Assert.Equal(stage == "current2" ? 2 : enumerated ? 3 : 0, value.Currents);
        if (saved.HasValue)
        {
            int calls = provider.Calls;
            Verify(saved.Value, list);
            Assert.Equal(calls, provider.Calls);
        }
    }

    // ValidateStored checks the container four times plus five times per cell.
    private const int ChecksPerListValidation = 4 + 5 * 3;

    private static Container Bind(Fixture f, XdmNodeKind kind, bool list)
    {
        f.Node.Kind = kind;
        var actual = new Handle();
        var other = new Handle();
        f.Provider.Authority.Types.UnionWith([actual, other]);
        f.Provider.TypedAllowed = f.Facts.TypedAllowed = true;
        var value = new Container { Governing = f.Type, Fast = !list, List = list };
        SchemaAtomicItem Cell(XdmValue payload, Handle type) =>
            new(payload, new Provenance(value, f.Type, type, f.Origin));
        value.Items = list
            ? [Cell(XdmValue.FromInteger(7), actual), Cell(XdmValue.FromString("member"), other),
                Cell(XdmValue.FromInteger(7), actual)]
            : [Cell(XdmValue.FromInteger(1), actual)];
        f.Facts.Value = value;
        f.Provider.Values.Add(value);
        return value;
    }

    private static void Verify(XdmValue result, bool list)
    {
        if (!list)
        {
            Assert.Equal(XdmValueKind.Integer, result.Kind);
            Assert.Equal(1, result.IntegerValue);
            return;
        }
        Assert.Equal(XdmValueKind.Sequence, result.Kind);
        var cursor = result.SequenceValue!.GetEnumerator();
        for (int i = 0; i < 3; i++)
        {
            Assert.True(cursor.MoveNext());
            var item = cursor.Current;
            if (i == 1)
            {
                Assert.Equal(XdmValueKind.String, item.Kind);
                Assert.Equal("member", item.StringValue);
            }
            else
            {
                Assert.Equal(XdmValueKind.Integer, item.Kind);
                Assert.Equal(7, item.IntegerValue);
            }
        }
        Assert.False(cursor.MoveNext());
    }
}
