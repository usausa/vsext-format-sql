namespace BeaverKnife.FormatSql.Core.Syntax;

using System.Globalization;
using System.Numerics;

public static class SqlKeywords
{
    private static readonly string[] UpperTexts = CreateUpperTexts();

    private static readonly string[] LowerTexts = CreateLowerTexts();

    private static readonly SqlKeyword[] Slots = CreateSlots();

    public static int Count => UpperTexts.Length;

    public static SqlKeyword Find(ReadOnlySpan<char> word) => word.IsEmpty ? SqlKeyword.None : Slots[FindSlot(Slots, word)];

    public static string GetUpperText(SqlKeyword keyword) => UpperTexts[(int)keyword];

    public static string GetLowerText(SqlKeyword keyword) => LowerTexts[(int)keyword];

    private static string[] CreateUpperTexts()
    {
        var texts = Enum.GetNames<SqlKeyword>();
        for (var i = 0; i < texts.Length; i++)
        {
            texts[i] = (SqlKeyword)i switch
            {
                SqlKeyword.AllSparseColumns => "ALL_SPARSE_COLUMNS",
                SqlKeyword.AutoIncrementOption => "AUTO_INCREMENT",
                SqlKeyword.ColumnFormat => "COLUMN_FORMAT",
                SqlKeyword.ColumnSet => "COLUMN_SET",
                SqlKeyword.ConnectByRoot => "CONNECT_BY_ROOT",
                SqlKeyword.FileStreamOn => "FILESTREAM_ON",
                SqlKeyword.ForceAnnOnly => "FORCE_ANN_ONLY",
                SqlKeyword.HighPriority => "HIGH_PRIORITY",
                SqlKeyword.IgnoreConstraints => "IGNORE_CONSTRAINTS",
                SqlKeyword.IgnoreTriggers => "IGNORE_TRIGGERS",
                SqlKeyword.IncludeNullValues => "INCLUDE_NULL_VALUES",
                SqlKeyword.LowPriority => "LOW_PRIORITY",
                SqlKeyword.RowFormat => "ROW_FORMAT",
                SqlKeyword.SequenceNumber => "SEQUENCE_NUMBER",
                SqlKeyword.SpatialWindowMaxCells => "SPATIAL_WINDOW_MAX_CELLS",
                SqlKeyword.SqlBigResult => "SQL_BIG_RESULT",
                SqlKeyword.SqlBufferResult => "SQL_BUFFER_RESULT",
                SqlKeyword.SqlCache => "SQL_CACHE",
                SqlKeyword.SqlCalcFoundRows => "SQL_CALC_FOUND_ROWS",
                SqlKeyword.SqlNoCache => "SQL_NO_CACHE",
                SqlKeyword.SqlSmallResult => "SQL_SMALL_RESULT",
                SqlKeyword.StraightJoin => "STRAIGHT_JOIN",
                SqlKeyword.SystemTime => "SYSTEM_TIME",
                SqlKeyword.TextImageOn => "TEXTIMAGE_ON",
                SqlKeyword.TransactionId => "TRANSACTION_ID",
                SqlKeyword.ViewMetadata => "VIEW_METADATA",
                SqlKeyword.WithoutArrayWrapper => "WITHOUT_ARRAY_WRAPPER",
                _ => texts[i].ToUpperInvariant()
            };
        }

        return texts;
    }

    private static string[] CreateLowerTexts()
    {
        var texts = new string[UpperTexts.Length];
        for (var i = 0; i < texts.Length; i++)
        {
            texts[i] = CultureInfo.InvariantCulture.TextInfo.ToLower(UpperTexts[i]);
        }

        return texts;
    }

    private static SqlKeyword[] CreateSlots()
    {
        var slots = new SqlKeyword[BitOperations.RoundUpToPowerOf2((uint)UpperTexts.Length * 4)];
        for (var i = 1; i < UpperTexts.Length; i++)
        {
            slots[FindSlot(slots, UpperTexts[i])] = (SqlKeyword)i;
        }

        return slots;
    }

    private static int FindSlot(SqlKeyword[] slots, ReadOnlySpan<char> word)
    {
        var mask = slots.Length - 1;
        var slot = GetHash(word) & mask;
        while ((slots[slot] != SqlKeyword.None) && !word.Equals(UpperTexts[(int)slots[slot]], StringComparison.OrdinalIgnoreCase))
        {
            slot = (slot + 1) & mask;
        }

        return slot;
    }

    private static int GetHash(ReadOnlySpan<char> word)
    {
        var hash = (GetLetter(word, 0) * 31) + GetLetter(word, word.Length / 2);
        return (((hash * 31) + GetLetter(word, word.Length - 1)) * 31) + word.Length;
    }

    private static int GetLetter(ReadOnlySpan<char> word, int index) => word[index] | 0x20;
}
