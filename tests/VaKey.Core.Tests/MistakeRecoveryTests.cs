using VaKey.Core.Settings;

namespace VaKey.Core.Tests;

public class MistakeRecoveryTests
{
    [Theory]
    [InlineData("toool", "tool")]
    [InlineData("coool", "cool")]
    [InlineData("boook", "book")]
    [InlineData("mooon", "moon")]
    [InlineData("Toool", "Tool")]
    [InlineData("TOOOL", "TOOL")]
    [InlineData("toool ", "tool ")]
    [InlineData("toool,", "tool,")]
    [InlineData("barrce", "barce")]
    [InlineData("caRrpet", "carpet")]
    [InlineData("paRRT.", "paRT.")]
    [InlineData("barrce\be", "barce")]
    public void UndoThenContinuePreservesDisplayedText(string keys, string expected)
    {
        foreach (bool spellCheck in new[] { false, true })
            Assert.Equal(expected, Typist.Type(keys, new EngineOptions { SpellCheck = spellCheck }));
    }

    [Theory]
    [InlineData("aaa", "aa")]
    [InlineData("eee", "ee")]
    [InlineData("ddd", "dd")]
    [InlineData("ass", "as")]
    [InlineData("asss", "ass")]
    [InlineData("tooo", "too")]
    [InlineData("toooo", "tooo")]
    [InlineData("tooo\b\bo", "to")]
    [InlineData("tooo\bo", "tô")]
    [InlineData("Vieetj", "Việt")]
    [InlineData("nguoiwf", "người")]
    [InlineData("dduwowcj", "được")]
    public void UndoAndVietnameseRegression(string keys, string expected)
    {
        foreach (bool spellCheck in new[] { false, true })
            Assert.Equal(expected, Typist.Type(keys, new EngineOptions { SpellCheck = spellCheck }));
    }

    [Theory]
    [InlineData("to66l", "to6l")]
    [InlineData("ba11ce", "ba1ce")]
    [InlineData("ba22ce", "ba2ce")]
    [InlineData("ba33ce", "ba3ce")]
    [InlineData("ba44ce", "ba4ce")]
    [InlineData("ba55ce", "ba5ce")]
    public void VniUndoThenContinueDoesNotRestoreCanceledKey(string keys, string expected)
    {
        foreach (bool spellCheck in new[] { false, true })
            Assert.Equal(expected, Typist.Type(keys, new EngineOptions { Method = InputMethodKind.Vni, SpellCheck = spellCheck }));
    }

    [Fact]
    public void RandomTypingKeepsScreenAndSessionConsistent()
    {
        const string keys = "aeodwsfrxjz123456789\b ";
        var random = new Random(1947);
        foreach (var method in new[] { InputMethodKind.Telex, InputMethodKind.Vni })
        foreach (bool spellCheck in new[] { false, true })
        for (int sequence = 0; sequence < 12500; sequence++)
        {
            var typist = new Typist(new EngineOptions { Method = method, SpellCheck = spellCheck });
            for (int i = 0; i < 30; i++)
            {
                char key = keys[random.Next(keys.Length)];
                if (key == '\b') typist.Backspace(); else typist.Key(key);
            }
        }
    }

    [Theory]
    // Telex: sai phím dấu ở cuối
    [InlineData("vieetk\bj", "việt")]
    [InlineData("nguoiwq\bf", "người")]
    [InlineData("dduwowcjq\b", "được")]
    [InlineData("hoasq\bf", "hòa")]
    [InlineData("quarq\b", "quả")]
    [InlineData("giuwowngfq\b", "giường")]
    // Gõ lặp phím biến đổi (hoàn tác) rồi sửa
    [InlineData("aaa\ba", "â")]
    [InlineData("aww\bw", "ă")]
    [InlineData("ddd\bd", "đ")]
    [InlineData("vieetjj\bj", "việt")]
    // Chữ hoa
    [InlineData("VIEETK\bJ", "VIỆT")]
    [InlineData("NGUOIWQ\bF", "NGƯỜI")]
    // Xóa cả từ rồi gõ lại
    [InlineData("vieetk\b\b\b\b\b\bvieetj", "việt")]
    public void MistakeThenBackspaceThenContinue(string keys, string expected) =>
        Assert.Equal(expected, Typist.Type(keys));

    [Theory]
    // Từ tiếng Anh không được "hồi sinh" thành tiếng Việt sau khi xóa.
    [InlineData("window\bw", "window")]
    [InlineData("process\bs", "process")]
    [InlineData("class\bs", "class")]
    [InlineData("static\bc", "static")]
    [InlineData("where\be", "where")]
    public void EnglishWordsStayLiteralAfterBackspace(string keys, string expected) =>
        Assert.Equal(expected, Typist.Type(keys));

    [Theory]
    [InlineData("vie6t5k\b1", "viết")]
    [InlineData("nguoi7q\b2", "người")]
    [InlineData("d9u7o7c5q\b", "được")]
    public void VniMistakeThenBackspaceThenContinue(string keys, string expected) =>
        Assert.Equal(expected, Typist.Type(keys, new EngineOptions { Method = InputMethodKind.Vni }));
}
