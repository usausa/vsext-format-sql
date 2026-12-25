namespace BeaverKnife.FormatSql.Core.Syntax;

internal sealed record KeywordPhrase(PhraseLeader Leader, SqlKeyword[][] Words, PhraseFollower Follower);
