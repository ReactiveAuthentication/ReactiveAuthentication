// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Reflection;

namespace ReactiveAuthentication.OAuth.Tests;

[TestClass]
public class AccessTokenResponseTest
{
    [TestMethod]
    [DynamicData(nameof(Data), DynamicDataDisplayName = nameof(Names))]
    public void ConvertsExpiry(int? seconds, TimeSpan? expected, string _) => new AccessTokenResponse(default!, default!, seconds, default, default, default!, default!, default!).ExpiresIn.Should().Be(expected);

    public static IEnumerable<object[]> Data => [
        [1, TimeSpan.FromSeconds(1), "Roundtrips seconds"],
        [default!, default!, "Tolerates nulls"],
    ];

    public static string Names(MethodInfo _, object[] data) => data.Last().ToString()!;
}
