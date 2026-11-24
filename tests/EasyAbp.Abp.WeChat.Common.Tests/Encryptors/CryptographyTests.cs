using System;
using EasyAbp.Abp.WeChat.Common.Infrastructure.Encryption;
using Shouldly;
using Xunit;

namespace EasyAbp.Abp.WeChat.Common.Tests.Encryptors;

public class CryptographyTests
{
    [Fact]
    public void Should_Decode_EncodingAesKey_With_Non_Zero_Trailing_Bits()
    {
        // The last character "C" carries non-zero bits that are not part of the key.
        // .NET 11 Convert.FromBase64String rejects it as is; the bytes below are what .NET 10 decoded.
        var key = Cryptography.DecodeEncodingAesKey(AbpWeChatCommonTestsConsts.EncodingAesKey);

        Convert.ToHexString(key).ShouldBe("8D69989BBAABE67328014C194631AD0719B3DCA035B64023DF292447AAB60760");
    }

    [Fact]
    public void Should_Decode_EncodingAesKey_With_Zero_Trailing_Bits()
    {
        var key = Cryptography.DecodeEncodingAesKey(new string('A', 43));

        key.Length.ShouldBe(32);
        key.ShouldAllBe(b => b == 0);
    }
}
