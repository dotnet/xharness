// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.DotNet.XHarness.TestRunners.Xunit;
using Xunit;

namespace Microsoft.DotNet.XHarness.TestRunners.Tests.xUnit;

public class XUnitResultLineTests
{
    // Known Build Error patterns are matched line by line against Helix console logs, so the
    // layout must stay identical to xunit.console: four spaces, display name, then the tag.
    [Theory]
    [InlineData("Ns.Class.Method(x: 1)", "FAIL", "", "    Ns.Class.Method(x: 1) [FAIL]")]
    [InlineData("Ns.Class.Method", "SKIP", "", "    Ns.Class.Method [SKIP]")]
    [InlineData("Ns.Class.Method", "FAIL", "[7]", "    Ns.Class.Method [FAIL][7]")]
    public void ResultLineMatchesXunitConsoleLayout(string displayName, string result, string threadId, string expected)
    {
        Assert.Equal(expected, XunitTestRunnerBase.FormatResultLine(displayName, result, threadId));
    }
}
